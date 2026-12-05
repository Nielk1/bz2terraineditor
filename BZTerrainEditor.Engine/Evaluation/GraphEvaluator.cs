using System.Collections.Concurrent;
using System.Diagnostics;
using BZTerrainEditor.Engine.Core;

namespace BZTerrainEditor.Engine.Evaluation;

/// <summary>
/// Evaluates a <see cref="Graph"/> on demand ("pull" semantics): pulling an output
/// computes the upstream cone of that node, concurrently where the DAG allows, and
/// caches results so that a node whose inputs and parameters did not change is never
/// recomputed. A single failure or cancellation aborts the whole run.
/// </summary>
public sealed class GraphEvaluator
{
    private readonly ConcurrentDictionary<Node, CacheEntry> _cache = new();

    public GraphEvaluator(Graph graph)
    {
        Graph = graph ?? throw new ArgumentNullException(nameof(graph));
    }

    public Graph Graph { get; }

    /// <summary>Raised when a node starts computing (not when it is served from cache).</summary>
    public event EventHandler<NodeEventArgs>? NodeStarted;

    /// <summary>Raised when a node finishes; <see cref="NodeFinishedEventArgs.FromCache"/> indicates a cache hit.</summary>
    public event EventHandler<NodeFinishedEventArgs>? NodeFinished;

    /// <summary>Raised once for the node that caused the run to fail.</summary>
    public event EventHandler<NodeFailedEventArgs>? NodeFailed;

    /// <summary>Pulls the value an output port provides, computing whatever is needed (and not yet cached).</summary>
    public async ValueTask<T?> PullAsync<T>(OutputPort<T> port, CancellationToken cancellationToken = default)
    {
        if (port is null) throw new ArgumentNullException(nameof(port));
        using var session = new EvaluationSession(cancellationToken);
        await EnsureNodeAsync(port.Owner, session).ConfigureAwait(false);
        var value = GetCachedValue(port.Owner, port.Name);
        return value is T t ? t : default;
    }

    /// <summary>Runs a node (and its upstream cone) to completion, without pulling a specific output.</summary>
    public async ValueTask PullNodeAsync(Node node, CancellationToken cancellationToken = default)
    {
        if (node is null) throw new ArgumentNullException(nameof(node));
        using var session = new EvaluationSession(cancellationToken);
        await EnsureNodeAsync(node, session).ConfigureAwait(false);
    }

    /// <summary>Clears all cached node results (e.g. after externally changed content the stamps cannot see).</summary>
    public void ClearCache() => _cache.Clear();

    internal object? GetCachedValue(Node node, string portName)
        => _cache.TryGetValue(node, out var entry) ? entry.Get(portName) : null;

    /// <summary>
    /// Reads a node's last computed output without triggering any work (null when the node has not
    /// been computed yet, or the output is empty). Lets a UI show live values without forcing a run.
    /// </summary>
    public object? TryGetOutput(Node node, string outputName)
    {
        if (node is null) throw new ArgumentNullException(nameof(node));
        if (outputName is null) throw new ArgumentNullException(nameof(outputName));
        return _cache.TryGetValue(node, out var entry) ? entry.Get(outputName) : null;
    }

    private async Task EnsureNodeAsync(Node node, EvaluationSession session)
    {
        if (session.Running.TryGetValue(node, out var existing))
        {
            await existing.ConfigureAwait(false);
            return;
        }

        var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        if (!session.Running.TryAdd(node, tcs.Task))
        {
            await session.Running[node].ConfigureAwait(false);
            return;
        }

        // Launch on a thread-pool thread (fire and forget): completion/fault is observed
        // through tcs.Task below, and concurrent branches truly overlap.
        var launch = Task.Run(async () => await LaunchNodeAsync(node, tcs, session).ConfigureAwait(false));
        _ = launch.ContinueWith(
            t => { _ = t.Exception; },
            CancellationToken.None,
            TaskContinuationOptions.ExecuteSynchronously,
            TaskScheduler.Default);
        await tcs.Task.ConfigureAwait(false);
    }

    private async ValueTask LaunchNodeAsync(Node node, TaskCompletionSource tcs, EvaluationSession session)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            // 1. Make sure every upstream node has completed (independent branches run concurrently).
            var upstreams = new List<Node>();
            foreach (var port in node.Inputs)
            {
                if (port is InputPort { Upstream: not null } input)
                    upstreams.Add(input.Upstream!.Owner);
            }
            if (upstreams.Count > 0)
            {
                await Task.WhenAll(
                    upstreams.Distinct().Select(upstream => EnsureNodeAsync(upstream, session))).ConfigureAwait(false);
            }
            session.Token.ThrowIfCancellationRequested();

            // 2. Cache check: skip the compute entirely when nothing changed upstream.
            var stamp = ComputeStamp(node);
            if (_cache.TryGetValue(node, out var hit) && hit.Stamp == stamp)
            {
                // Replay the run outcome recorded when this result was computed (it may have been an
                // explicit node mark, not just the default heuristic).
                node.SetStatus(hit.Status, hit.StatusMessage);
                NodeFinished?.Invoke(this, new NodeFinishedEventArgs(node, fromCache: true, stopwatch.Elapsed));
                tcs.TrySetResult();
                return;
            }

            // 3. Compute.
            NodeStarted?.Invoke(this, new NodeEventArgs(node));
            var context = new EvaluationContext(node, this, session);
            var result = await node.ComputeAsync(context, session.Token).ConfigureAwait(false);
            var entry = new CacheEntry(stamp, node, result);
            _cache[node] = entry;
            node.SetStatus(entry.Status, entry.StatusMessage);
            NodeFinished?.Invoke(this, new NodeFinishedEventArgs(node, fromCache: false, stopwatch.Elapsed));
            tcs.TrySetResult();
        }
        catch (OperationCanceledException) when (session.Token.IsCancellationRequested)
        {
            // Aborted mid-run: it produced no result, so show none.
            node.ClearState();
            tcs.TrySetCanceled(session.Token);
        }
        catch (Exception ex)
        {
            // Pulse cancellation back into every in-flight node of this run.
            session.Cts.Cancel();

            // The fault belongs to the node that raised it (carried on the exception), not to the
            // downstream victims that merely propagated it. A victim only assigns the status when the
            // responsible node has none yet (its own catch ran first, so this is normally a no-op).
            var responsible = ex switch
            {
                NodeEvaluationException wrapped when wrapped.Node is not null => wrapped.Node,
                NodeConfigurationException configured when configured.Node is not null => configured.Node,
                _ => node,
            };
            if (responsible.Status == NodeStatus.None)
            {
                if (ex is NodeEvaluationException or NodeConfigurationException)
                    responsible.SetStatus(NodeStatus.Nulled, ex.GetBaseException().Message); // soft: unusable input / configuration
                else
                    responsible.SetStatus(NodeStatus.Failed, ex.GetBaseException().Message); // hard: uncaught failure
            }

            var isRootFault = ex is not NodeEvaluationException and not NodeConfigurationException;
            if (isRootFault)
                NodeFailed?.Invoke(this, new NodeFailedEventArgs(node, ex));
            if (ex is NodeEvaluationException or NodeConfigurationException)
                tcs.TrySetException(ex);
            else
                tcs.TrySetException(new NodeEvaluationException(node, ex));
        }
    }

    /// <summary>
    /// The node's cache stamp: a mix of its id, resolved parameter values, the stamps of its
    /// upstream nodes, and any node-specific content fingerprint. Same stamp == same inputs.
    /// </summary>
    private ulong ComputeStamp(Node node)
    {
        var hash = Stamp.New();
        hash = Stamp.Mix(hash, node.Id);
        foreach (var port in node.Inputs)
        {
            if (port is not InputPort input)
                continue;
            hash = Stamp.Mix(hash, port.Name);
            if (input.Upstream is { } upstream)
            {
                var upOwner = upstream.Owner;
                if (!_cache.TryGetValue(upOwner, out var upstreamEntry))
                    throw new InvalidOperationException($"Internal: upstream node '{upOwner.Id}' is not cached.");
                hash = Stamp.Mix(hash, upOwner.Id);
                hash = Stamp.Mix(hash, upstreamEntry.Stamp);
            }
            else
            {
                // Unconnected slot: its configured value (a resolved pin, or the inline value) is part of the stamp.
                hash = Stamp.Mix(hash, Stamp.ValueHash(node.GetValue(port.Name)));
            }
        }
        return Stamp.Mix(hash, Stamp.ValueHash(node.GetContentFingerprint()));
    }

    /// <summary>A node's last computed outputs, keyed by stamp for invalidation, plus its run's display outcome.</summary>
    private sealed class CacheEntry
    {
        private readonly Dictionary<string, object?> _outputs = new(StringComparer.Ordinal);

        public CacheEntry(ulong stamp, Node node, IReadOnlyDictionary<string, object?>? result)
        {
            Stamp = stamp;
            foreach (var port in node.Outputs)
                _outputs[port.Name] = result is not null && result.TryGetValue(port.Name, out var value) ? value : null;

            // Fix the display outcome now — an explicit node mark wins over the default heuristic — so a
            // later cache replay shows exactly the outcome the node reported when it actually ran.
            if (node.Status is not NodeStatus.None)
            {
                Status = node.Status;
                StatusMessage = node.StatusMessage;
            }
            else
            {
                // Default: a node with no outputs (e.g. a text note) is never coloured; otherwise any
                // non-null output means success, and an all-null result means the node passed null on.
                Status = node.Outputs.Count == 0 ? NodeStatus.None
                       : _outputs.Values.Any(v => v is not null) ? NodeStatus.Success
                       : NodeStatus.Nulled;
                StatusMessage = null;
            }
        }

        public ulong Stamp { get; }
        public NodeStatus Status { get; }
        public string? StatusMessage { get; }

        public object? Get(string portName) => _outputs.TryGetValue(portName, out var value) ? value : null;
    }
}
