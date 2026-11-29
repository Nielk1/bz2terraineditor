using System.Collections.Concurrent;
using BZTerrainEditor.Engine.Core;

namespace BZTerrainEditor.Engine.Evaluation;

/// <summary>State of a single evaluation run (one <c>PullAsync</c>/<c>PullNodeAsync</c> call).</summary>
internal sealed class EvaluationSession : IDisposable
{
    public EvaluationSession(CancellationToken externalToken)
    {
        Cts = CancellationTokenSource.CreateLinkedTokenSource(externalToken);
        Token = Cts.Token;
    }

    public CancellationTokenSource Cts { get; }

    public CancellationToken Token { get; }

    /// <summary>Nodes launched (or launching) in this session, mapped to their completion task.</summary>
    public ConcurrentDictionary<Node, Task> Running { get; } = new();

    public void Dispose() => Cts.Dispose();
}
