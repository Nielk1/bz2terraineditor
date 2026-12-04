using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;
using BZTerrainEditor.Engine.Nodes;
using BZTerrainEditor.Engine.Presentation;
using BZTerrainEditor.Engine.Workflow;
using Microsoft.Win32;

namespace BZTerrainEditor.ViewModels;

/// <summary>
/// Main-window view model: owns the engine <see cref="Graph"/>, its observable view, the node
/// registry (palette), the evaluator (Run), and workflow file I/O (New/Open/Save). All structural
/// edits go through the <see cref="ObservableGraph"/> so the canvas stays in sync; the engine graph
/// is the single source of truth for content.
/// </summary>
public class EditorViewModel : INotifyPropertyChanged
{
    private readonly NodeRegistry _registry = StandardNodes.Create();
    private Graph _graph;
    private ObservableGraph _observable;
    private GraphEvaluator _evaluator;
    private string? _filePath;
    private string _status = "Ready. Add nodes from the palette, wire them together, then press Run.";
    private string _selectionTitle = "";
    private string _selection = "No selection.";
    private List<ParameterEditor> _parameterEditors = new();
    private int _addCounter;
    private string _deleteLabel = "Remove node";
    private readonly ObservableCollection<GlobalEntry> _globals = new();

    public EditorViewModel()
    {
        _graph = new Graph();
        _observable = new ObservableGraph(_graph);
        _evaluator = new GraphEvaluator(_graph);
        _observable.PropertyChanged += OnObservablePropertyChanged;

        NewCommand = new RelayCommand(_ => New());
        OpenCommand = new RelayCommand(_ => Open());
        SaveCommand = new RelayCommand(_ => Save(), _ => _graph.Nodes.Count > 0);
        SaveAsCommand = new RelayCommand(_ => SaveAs(), _ => _graph.Nodes.Count > 0);
        RunCommand = new RelayCommand(_ => { _ = RunAsync(); }, _ => _graph.Nodes.Count > 0);
        AddNodeCommand = new RelayCommand(p => AddNode(p as NodeType), p => p is NodeType);
        DeleteSelectedCommand = new RelayCommand(_ => DeleteSelected(), _ => CanDelete);
        ApplyParametersCommand = new RelayCommand(_ => ApplyParameters(),
                                               _ => _observable.SelectedNode is not null && _parameterEditors.Count > 0);
        AddGlobalCommand = new RelayCommand(_ => AddGlobal());
        RemoveGlobalCommand = new RelayCommand(p => RemoveGlobal(p as GlobalEntry), p => p is GlobalEntry);
        MoveGlobalUpCommand = new RelayCommand(p => MoveGlobal(p as GlobalEntry, -1), p => p is GlobalEntry);
        MoveGlobalDownCommand = new RelayCommand(p => MoveGlobal(p as GlobalEntry, +1), p => p is GlobalEntry);
        TogglePinCommand = new RelayCommand(p => TogglePinParameter(p as ParameterEditor), p => p is ParameterEditor);
        BrowsePathCommand = new RelayCommand(p => BrowsePath(p as ParameterEditor), p => p is ParameterEditor);
        ApplyOneCommand = new RelayCommand(p => ApplyOne(p as ParameterEditor), p => p is ParameterEditor);

        NodeGroups = _registry.All
                         .GroupBy(t => IdPrefix(t.Id))
                        .Select(g => new NodeGroup(GroupName(g.Key),
                            g.OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase)
                             .Select(t => new NodeGroupEntry(t))
                             .ToList()))
                        .OrderBy(g => g.Name, StringComparer.OrdinalIgnoreCase)
                         .ToList();
    }

    /// <summary>The node family of a node type: the id segment before the first dot ("extents.int16" -> "extents").</summary>
    private static string IdPrefix(string id)
    {
        var dot = id.IndexOf('.');
        return dot > 0 ? id[..dot] : "other";
    }

    /// <summary>The palette header shown for a node family.</summary>
    private static string GroupName(string prefix) => prefix switch
    {
        "value" => "Values",
        "extents" => "Extents",
        "rasterize" => "Rasterize",
        "image" => "Image",
        "null" => "Null Handling",
        "convert" => "Converters",
        "ter" => "Battlezone Combat Commander",
        "other" => "Other",
        _ => char.ToUpperInvariant(prefix[0]) + prefix[1..],
    };

    // ── Commands ───────────────────────────────────────────────────────────
    public ICommand NewCommand { get; }
    public ICommand OpenCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand SaveAsCommand { get; }
    public ICommand RunCommand { get; }
    public ICommand AddNodeCommand { get; }
    public ICommand DeleteSelectedCommand { get; }
    public ICommand ApplyParametersCommand { get; }
    public ICommand AddGlobalCommand { get; }
    public ICommand RemoveGlobalCommand { get; }
    public ICommand MoveGlobalUpCommand { get; }
    public ICommand MoveGlobalDownCommand { get; }
    public ICommand TogglePinCommand { get; }
    public ICommand BrowsePathCommand { get; }
    public ICommand ApplyOneCommand { get; }

    // ── Live image previews ────────────────────────────────────────────────
    /// <summary>Raised after a run has finished (whether fully or partially), on the UI thread. Lets live views (image thumbnails, an open preview window) refresh.</summary>
    public event EventHandler? RunCompleted;

    /// <summary>The last computed value of an output port on a node (null when the node has not been computed yet).</summary>
    public object? GetNodeOutput(BZTerrainEditor.Engine.Presentation.ObservableNode node, string outputName)
        => _evaluator.TryGetOutput(node.Node, outputName);

    // ── Bindable state ─────────────────────────────────────────────────────
    /// <summary>The node palette grouped by family (the "Nodes" tab): one header per node type family.</summary>
    public IReadOnlyList<NodeGroup> NodeGroups { get; }
    public ObservableGraph Observable => _observable;
    public string Status { get => _status; private set { _status = value; OnPropertyChanged(); } }
    public string SelectionTitle { get => _selectionTitle; private set { _selectionTitle = value; OnPropertyChanged(); } }
    public string Selection { get => _selection; private set { _selection = value; OnPropertyChanged(); } }
    public IReadOnlyList<ParameterEditor> ParameterEditors
    {
        get => _parameterEditors;
        private set { _parameterEditors = value.ToList(); OnPropertyChanged(); }
    }
    public string? FilePath { get => _filePath; private set { _filePath = value; OnPropertyChanged(); } }
    public bool CanDelete => _observable.SelectedNode is not null || _observable.SelectedConnection is not null;
    public ObservableCollection<GlobalEntry> Globals => _globals;
    public string DeleteLabel { get => _deleteLabel; private set { _deleteLabel = value; OnPropertyChanged(); } }

    // ── Workflow lifecycle ─────────────────────────────────────────────────
    public void New()
    {
        SetGraph(new Graph { Name = "Untitled" });
        _filePath = null;
        OnPropertyChanged(nameof(FilePath));
        Status = "New workflow. Add nodes from the palette.";
    }

    private void SetGraph(Graph graph)
    {
        _observable.PropertyChanged -= OnObservablePropertyChanged;
        _graph = graph;
        _observable = new ObservableGraph(graph);
        _observable.PropertyChanged += OnObservablePropertyChanged;
        _evaluator = new GraphEvaluator(graph);
        _addCounter = 0;
        ReloadGlobals();
        OnPropertyChanged(nameof(Observable));
        UpdateSelection();
        CommandManager.InvalidateRequerySuggested();
    }

    public void Open()
    {
        var dlg = new OpenFileDialog
        {
            Title = "Open workflow",
            Filter = "Workflow (*.bzwf, *.json)|*.bzwf;*.json|All files (*.*)|*.*",
        };
        if (dlg.ShowDialog() != true) return;
        try
        {
            var graph = WorkflowSerializer.Load(dlg.FileName, _registry);
            SetGraph(graph);
            _filePath = dlg.FileName;
            OnPropertyChanged(nameof(FilePath));
            Status = $"Opened {Path.GetFileName(dlg.FileName)} ({graph.Nodes.Count} node(s)).";
        }
        catch (Exception ex)
        {
            Status = "Open failed: " + ex.GetBaseException().Message;
        }
    }

    public void Save()
    {
        if (string.IsNullOrEmpty(_filePath)) { SaveAs(); return; }
        DoSave(_filePath);
    }

    public void SaveAs()
    {
        var dlg = new SaveFileDialog
        {
            Title = "Save workflow",
            Filter = "Workflow (*.bzwf)|*.bzwf|JSON (*.json)|*.json|All files (*.*)|*.*",
            DefaultExt = "bzwf",
            FileName = string.IsNullOrEmpty(_filePath) ? "workflow.bzwf" : Path.GetFileName(_filePath),
        };
        if (dlg.ShowDialog() != true) return;
        DoSave(dlg.FileName);
    }

    private void DoSave(string path)
    {
        try
        {
            WorkflowSerializer.Save(_graph, path);
            _filePath = path;
            OnPropertyChanged(nameof(FilePath));
            Status = $"Saved {Path.GetFileName(path)}.";
        }
        catch (Exception ex)
        {
            Status = "Save failed: " + ex.GetBaseException().Message;
        }
    }

    // ── Editing ────────────────────────────────────────────────────────────
    public void AddNode(NodeType? type)
    {
        if (type is null) return;
        double x = 60 + (_addCounter * 44) % 300;
        double y = 60 + (_addCounter * 44) % 300;
        _addCounter++;
        _observable.AddNode(type, x, y);
        Status = $"Added '{type.Name}'.";
        CommandManager.InvalidateRequerySuggested();
    }

    public void DeleteSelected()
    {
        if (_observable.SelectedNode is { } node)
        {
            _observable.RemoveNode(node);
            Status = $"Deleted '{node.Title}'.";
        }
        else if (_observable.SelectedConnection is { } conn)
        {
            _observable.Disconnect(conn.Target);
            Status = "Disconnected.";
        }
        CommandManager.InvalidateRequerySuggested();
    }

    public void ApplyParameters()
    {
        if (_observable.SelectedNode is not { } node) return;
        int applied = 0;
        foreach (var pe in _parameterEditors)
        {
            if (pe.IsPinned) continue; // already bound to a global; leave it
            try
            {
                if (pe.IsEnum)
                {
                    var value = BuildEnumValue(node.Node, pe);
                    if (value is null) continue; // nothing selected (e.g. an empty [Flags] choice)
                    node.Node.SetValue(pe.ParamName, value);
                }
                else
                {
                    string text = pe.Text ?? "";
                    if (text.StartsWith('$'))
                        PinParameterTo(node.Node, pe.ParamName, text.Substring(1));
                    else
                        node.Node.SetValue(pe.ParamName, text);
                }
                applied++;
            }
            catch (Exception ex)
            {
                Status = $"Could not set '{pe.ParamName}': {ex.GetBaseException().Message}";
                return;
            }
        }
        Status = $"Applied {applied} parameter(s) to '{node.Title}'.";
        UpdateSelection();
    }

    /// <summary>Applies a single slot's edited text to the node (pressing Enter in a field).</summary>
    private void ApplyOne(ParameterEditor? pe)
    {
        if (pe is null || pe.Node is not Node node) return;
        if (pe.IsPinned)
        {
            Status = $"'{pe.ParamName}' is pinned to '{pe.PinnedTo}'; unpin it to edit the value.";
            return;
        }

        if (pe.IsEnum)
        {
            var value = BuildEnumValue(node, pe);
            if (value is null)
            {
                Status = $"'{pe.ParamName}': no value selected.";
                return;
            }
            if (Equals(node.GetRawValue(pe.ParamName), value))
                return; // unchanged (e.g. the initial selection bind) - skip a needless rebuild
            try
            {
                node.SetValue(pe.ParamName, value);
                Status = $"'{pe.ParamName}' applied.";
            }
            catch (Exception ex)
            {
                Status = $"'{pe.ParamName}': {ex.GetBaseException().Message}";
                return;
            }
            UpdateSelection();
            CommandManager.InvalidateRequerySuggested();
            return;
        }

        if (!pe.IsValid)
        {
            Status = $"'{pe.ParamName}': {pe.ErrorMessage}";
            return;
        }

        var text = (pe.Text ?? string.Empty).Trim();
        try
        {
            if (text.StartsWith('$'))
            {
                PinParameterTo(node, pe.ParamName, text.Substring(1));
            }
            else if (text.Length > 0)
            {
                node.SetValue(pe.ParamName, text);
            }
            else
            {
                var spec = node.Type.Inputs.FirstOrDefault(p => p.Name == pe.ParamName);
                if (spec is { DefaultValue: not null })
                {
                    node.SetValue(pe.ParamName, spec.DefaultValue);
                }
                else
                {
                    Status = $"'{pe.ParamName}' is empty.";
                    return;
                }
            }
            Status = $"'{pe.ParamName}' applied.";
        }
        catch (Exception ex)
        {
            Status = $"'{pe.ParamName}': {ex.GetBaseException().Message}";
            return;
        }
        UpdateSelection();
        CommandManager.InvalidateRequerySuggested();
    }

    // ── Run ────────────────────────────────────────────────────────────────
    public async Task RunAsync()
    {
        Status = "Running…";
        var sw = Stopwatch.StartNew();
        var nodes = _graph.Nodes.ToList();
        if (nodes.Count == 0)
        {
            Status = "Nothing to run (no nodes).";
            return;
        }

        // Pull every node (its upstream cone is computed once and cached). A node that cannot
        // run right now (e.g. a required input is not yet connected) is reported, not fatal, so a
        // partially-wired workflow still evaluates the parts that are ready.
        int ok = 0;
        string? firstProblem = null;
        foreach (var node in nodes)
        {
            try
            {
                await _evaluator.PullNodeAsync(node);
                ok++;
            }
            catch (Exception ex)
            {
                if (firstProblem is null)
                    firstProblem = ex.GetBaseException().Message;
            }
        }

        if (firstProblem is null)
            Status = $"Ran {ok}/{nodes.Count} node(s) in {sw.ElapsedMilliseconds} ms.";
        else
            Status = $"Ran {ok}/{nodes.Count} node(s); first problem: {firstProblem}";
        RunCompleted?.Invoke(this, EventArgs.Empty);
    }

    // ── Selection ──────────────────────────────────────────────────────────
    private void OnObservablePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ObservableGraph.SelectedNode) ||
            e.PropertyName == nameof(ObservableGraph.SelectedConnection))
        {
            UpdateSelection();
        }
        CommandManager.InvalidateRequerySuggested();
    }

    private void UpdateSelection()
    {
        if (_observable.SelectedNode is { } node)
        {
            SelectionTitle = node.Title;
            Selection = $"Node '{node.Id}' — {node.Node.Type.Id}";
            _parameterEditors = node.Node.Type.Inputs
                .Where(spec => spec.IsSettable)
                .Select(spec => BuildParameterEditor(node.Node, spec))
                .ToList();
            DeleteLabel = "Remove node";
        }
        else if (_observable.SelectedConnection is { } conn)
        {
            SelectionTitle = "Connection";
            Selection = $"{conn.SourceNode.Title} · {conn.Source.Name}  →  {conn.TargetNode.Title} · {conn.Target.Name}";
            _parameterEditors = new List<ParameterEditor>();
            DeleteLabel = "Disconnect";
        }
        else
        {
            SelectionTitle = "";
            Selection = "No selection.";
            _parameterEditors = new List<ParameterEditor>();
            DeleteLabel = "Remove node";
        }
        OnPropertyChanged(nameof(ParameterEditors));
        CommandManager.InvalidateRequerySuggested();
    }

    private static ParameterEditor BuildParameterEditor(Node node, PortSpec spec)
    {
        var raw = node.GetRawValue(spec.Name);
        var reference = raw as GlobalReference;
        bool pinned = reference is not null;
        string text = pinned ? "$" + reference.Name : DisplayValue(raw, spec);
        var filePath = spec.Editor as FilePathEditor;
        var pe = new ParameterEditor
        {
            Name = spec.Name,
            ParamName = spec.Name,
            TypeName = TypeDisplay.Name(spec.DataType),
            Description = spec.Description ?? string.Empty,
            Editor = spec.Editor,
            Node = node,
            Text = text,
            IsPinned = pinned,
            PinnedTo = pinned ? reference.Name : string.Empty,
            CanBrowse = filePath is not null,
            IsSave = filePath?.IsSave ?? false,
            IsDirectory = filePath?.IsDirectory ?? false,
        };

        // Enum slots render as a combo (single-select) or a checkbox multi-select ([Flags]); the
        // options are discovered generically from the slot's enum type at edit time.
        if (spec.Editor is EnumEditor && spec.DataType.IsEnum)
        {
            pe.IsEnum = true;
            (pe.EnumOptions, pe.SelectedEnumOption, pe.IsFlags) =
                BuildEnumOptions(spec.DataType, ResolveEnumCurrent(node, spec, raw, pinned));
            if (pe.IsFlags)
            {
                pe.FlagsSummary = ComputeFlagsSummary(pe.EnumOptions);
                foreach (var opt in pe.EnumOptions)
                    opt.PropertyChanged += (_, e) =>
                    {
                        if (e.PropertyName == nameof(EnumOption.IsChecked))
                            pe.FlagsSummary = ComputeFlagsSummary(pe.EnumOptions);
                    };
            }
        }
        return pe;
    }

    /// <summary>
    /// Builds the selectable options for an enum slot: every defined value (plain enums), or the
    /// single-bit flags with their checked state ([Flags] enums). Generic over the enum type - no
    /// per-type special-casing. Returns the options, the selected option (plain enums) and whether
    /// the enum is a flags enum.
    /// </summary>
    private static (IReadOnlyList<EnumOption> Options, EnumOption? Selected, bool IsFlags) BuildEnumOptions(Type enumType, object? current)
    {
        bool isFlags = enumType.GetCustomAttributes(typeof(FlagsAttribute), inherit: false).Length > 0;
        // Enum.GetValues returns the typed array (e.g. PreviewColorMode[]), which cannot be cast to
        // object[] (value-type arrays aren't arrays of object). Box the elements ourselves so the
        // rest of the method can treat each as object.
        var defined = new List<object>();
        foreach (var item in Enum.GetValues(enumType))
            defined.Add(item!);

        if (!isFlags)
        {
            var options = new List<EnumOption>();
            EnumOption? selected = null;
            foreach (var v in defined)
            {
                var option = new EnumOption { Display = Enum.GetName(enumType, v) ?? v.ToString()!, Value = v };
                options.Add(option);
                if (current is not null && v.Equals(current))
                    selected = option;
            }
            return (options.AsReadOnly(), selected, false);
        }

        long currentBits = 0;
        if (current is not null)
        {
            try { currentBits = Convert.ToInt64(current, CultureInfo.InvariantCulture); } catch { currentBits = 0; }
        }

        var flags = new List<EnumOption>();
        foreach (var v in defined)
        {
            long bit;
            try { bit = Convert.ToInt64(v, CultureInfo.InvariantCulture); } catch { continue; }
            if (bit == 0) continue;                    // skip "None"
            if ((bit & (bit - 1)) != 0) continue;     // skip combined values (not a single flag)
            flags.Add(new EnumOption { Display = Enum.GetName(enumType, v) ?? v.ToString()!, Value = v, IsChecked = (currentBits & bit) == bit });
        }
        return (flags.AsReadOnly(), null, true);
    }

    /// <summary>Resolves the slot's current value to the enum type (a pin reads through to its global; best effort).</summary>
    private static object? ResolveEnumCurrent(Node node, PortSpec spec, object? raw, bool pinned)
    {
        try
        {
            object? value = pinned ? node.GetValue(spec.Name) : raw;
            if (value is not null && value.GetType() != spec.DataType)
                value = Convert.ChangeType(value, spec.DataType, CultureInfo.InvariantCulture);
            return value;
        }
        catch { return null; }
    }

    /// <summary>The "Read, Write" (or "(none)") label shown on a closed [Flags] combo.</summary>
    private static string ComputeFlagsSummary(IReadOnlyList<EnumOption> options)
    {
        var names = options.Where(o => o.IsChecked).Select(o => o.Display).ToList();
        return names.Count == 0 ? "(none)" : string.Join(", ", names);
    }

    /// <summary>Combines a <see cref="ParameterEditor"/> enum selection (one value, or the checked flags) into the slot's enum value.</summary>
    private static object? BuildEnumValue(Node node, ParameterEditor pe)
    {
        var spec = node.Type.Inputs.FirstOrDefault(p => p.Name == pe.ParamName);
        if (spec is null || !spec.DataType.IsEnum) return null;

        if (pe.IsFlags)
        {
            long bits = 0;
            foreach (var opt in pe.EnumOptions)
                if (opt.IsChecked)
                {
                    try { bits |= Convert.ToInt64(opt.Value, CultureInfo.InvariantCulture); } catch { }
                }
            return Enum.ToObject(spec.DataType, bits);
        }
        return pe.SelectedEnumOption?.Value;
    }

    /// <summary>Public entry point for committing one parameter (Enter, combo selection, [Flags] toggle-close).</summary>
    public void ApplyParameter(ParameterEditor? pe) => ApplyOne(pe);

    private static string DisplayValue(object? raw, PortSpec spec)
    {
        if (raw is not null)
        {
            try { return raw.ToString() ?? string.Empty; } catch { return string.Empty; }
        }
        return spec.DefaultValue?.ToString() ?? string.Empty;
    }


    // ── INotifyPropertyChanged ─────────────────────────────────────────────
    // ── Globals (work panel) ───────────────────────────────────────────────
    private void ReloadGlobals()
    {
        _globals.Clear();
        foreach (var g in _graph.Globals)
            _globals.Add(new GlobalEntry(g));
        CommandManager.InvalidateRequerySuggested();
    }

    private void AddGlobal()
    {
        var variable = new GlobalVariable
        {
            Name = $"global_{_globals.Count + 1}",
            DataType = typeof(string),
            Value = string.Empty,
        };
        _graph.Globals.Add(variable);
        _globals.Add(new GlobalEntry(variable));
        Status = $"Added global '{variable.Name}' — pin a node input to it from the Selected tab.";
        CommandManager.InvalidateRequerySuggested();
    }

    private void RemoveGlobal(GlobalEntry? entry)
    {
        if (entry is null) return;
        var name = entry.Name;
        // Unpin any node inputs bound to this global so we don't leave dangling references
        // (a pinned input whose global is missing would otherwise fail at run time).
        foreach (var node in _graph.Nodes)
        {
            foreach (var spec in node.Type.Inputs)
            {
                if (node.GetRawValue(spec.Name) is GlobalReference { Name: var rn }
                    && string.Equals(rn, name, StringComparison.OrdinalIgnoreCase))
                {
                    node.SetValue(spec.Name, spec.DefaultValue ?? "");
                }
            }
        }
        _graph.Globals.Remove(entry.Variable);
        _globals.Remove(entry);
        if (_observable.SelectedNode is not null) UpdateSelection();
        Status = $"Removed global '{name}' (unpinned any inputs that used it).";
        CommandManager.InvalidateRequerySuggested();
    }

    private void MoveGlobal(GlobalEntry? entry, int delta)
    {
        if (entry is null) return;
        int i = _globals.IndexOf(entry);
        int j = i + delta;
        if (i < 0 || j < 0 || j >= _globals.Count) return;
        _globals.Move(i, j);
        SyncGlobalsOrder();
    }

    private void SyncGlobalsOrder()
    {
        var ordered = _globals.Select(g => g.Variable).ToList();
        _graph.Globals.Clear();
        foreach (var g in ordered) _graph.Globals.Add(g);
    }

    // ── Pin / unpin / browse (per node parameter) ──────────────────────────
    private void TogglePinParameter(ParameterEditor? pe)
    {
        if (pe is null) return;
        try
        {
            if (pe.IsPinned) UnpinParameter(pe);
            else PinParameter(pe);
        }
        catch (Exception ex)
        {
            Status = $"Pin/unpin failed: {ex.Message}";
            UpdateSelection();
        }
        finally
        {
            CommandManager.InvalidateRequerySuggested();
        }
    }

    private void PinParameter(ParameterEditor? pe)
    {
        if (pe?.Node is not Node node) return;
        if (pe.IsPinned) { Status = $"'{pe.ParamName}' is already pinned."; return; }

        var spec = node.Type.Inputs.FirstOrDefault(p => p.Name == pe.ParamName);
        string globalName = $"global_{pe.ParamName}";
        GlobalVariable g = _graph.Globals.FirstOrDefault(x => string.Equals(x.Name, globalName, StringComparison.OrdinalIgnoreCase))
            ?? new GlobalVariable { Name = globalName, DataType = spec?.DataType ?? typeof(string), Value = spec?.DefaultValue };
        if (_graph.Globals.All(x => !string.Equals(x.Name, g.Name, StringComparison.OrdinalIgnoreCase)))
        {
            _graph.Globals.Add(g);
            _globals.Add(new GlobalEntry(g));
        }
        node.SetValue(pe.ParamName, new GlobalReference(g.Name));
        Status = $"'{pe.ParamName}' pinned to global '{g.Name}'.";
        UpdateSelection();
    }


    private void PinParameterTo(Node node, string paramName, string globalName)
    {
        var trimmed = (globalName ?? "").Trim();
        if (trimmed.Length == 0) { Status = "Global name cannot be empty."; return; }

        var spec = node.Type.Inputs.FirstOrDefault(p => p.Name == paramName);
        var type = spec?.DataType ?? typeof(string);
        object? initial;
        try { initial = node.GetValue(paramName); } catch { initial = null; }

        var existing = _graph.Globals.FirstOrDefault(g => string.Equals(g.Name, trimmed, StringComparison.OrdinalIgnoreCase));
        if (existing is null)
        {
            existing = new GlobalVariable { Name = trimmed, DataType = type, Value = initial };
            _graph.Globals.Add(existing);
            _globals.Add(new GlobalEntry(existing));
        }
        node.SetValue(paramName, new GlobalReference(existing.Name));
        Status = $"'{paramName}' pinned to global '{existing.Name}'.";
        UpdateSelection();
        CommandManager.InvalidateRequerySuggested();
    }

    private void UnpinParameter(ParameterEditor? pe)
    {
        if (pe?.Node is not Node node) return;
        if (!pe.IsPinned) { Status = $"'{pe.ParamName}' is not pinned."; return; }

        var spec = node.Type.Inputs.FirstOrDefault(p => p.Name == pe.ParamName);
        object? literal = node.GetRawValue(pe.ParamName) is GlobalReference { } gr
            ? _graph.Globals.FirstOrDefault(g => string.Equals(g.Name, gr.Name, StringComparison.OrdinalIgnoreCase))?.Value
            : null;
        if (literal is null) literal = spec?.DefaultValue;
        if (literal is null) literal = SafeDefault(spec?.DataType ?? typeof(string));

        node.SetValue(pe.ParamName, literal);
        Status = $"'{pe.ParamName}' unpinned (set to a literal value).";
        UpdateSelection();
    }

    private static object SafeDefault(Type t)
    {
        if (t == typeof(string)) return string.Empty;
        if (t.IsEnum && Enum.GetValues(t) is { Length: > 0 } values) return values.GetValue(0);
        if (t == typeof(double)) return 0.0;
        if (t == typeof(float)) return 0f;
        if (t == typeof(bool)) return false;
        if (t == typeof(int)) return 0;
        if (t == typeof(long)) return 0L;
        if (t.IsValueType) return Activator.CreateInstance(t)!;
        return string.Empty;
    }

    private void BrowsePath(ParameterEditor? pe)
    {
        if (pe is null || _observable.SelectedNode is not { } sel) return;
        var node = sel.Node;
        string? path;
        if (pe.IsSave)
        {
            var dlg = new SaveFileDialog { Title = "Choose output file" };
            if (dlg.ShowDialog() != true) return;
            path = dlg.FileName;
        }
        else
        {
            var dlg = new OpenFileDialog { Title = "Choose file" };
            if (dlg.ShowDialog() != true) return;
            path = dlg.FileName;
        }

        var raw = node.GetRawValue(pe.ParamName);
        if (raw is GlobalReference { } gr)
        {
            var entry = _globals.FirstOrDefault(g => g.Variable.Name == gr.Name);
            if (entry is not null) entry.ValueText = path;
        }
        else
        {
            node.SetValue(pe.ParamName, path);
        }
        Status = $"'{pe.ParamName}' set to {path}.";
        UpdateSelection();
        CommandManager.InvalidateRequerySuggested();
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

/// <summary>A single editable parameter row in the "Selected" tab (value + pin-to-global + file browse).</summary>
public sealed class ParameterEditor : INotifyPropertyChanged
{
    private string _text = "";
    private bool _isValid = true;
    private string _errorMessage = "";

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Name { get; set; } = "";
    public string ParamName { get; set; } = "";
    public string TypeName { get; set; } = "";
    public string Description { get; set; } = "";
    public bool IsPinned { get; set; }
    public string PinnedTo { get; set; } = "";
    public bool CanBrowse { get; set; }
    public bool IsSave { get; set; }
    public bool IsDirectory { get; set; }
    public IValueEditor? Editor { get; set; }
    public Node? Node { get; set; }

    // Enum editing: a single-select combo for plain enums, a checkbox multi-select for [Flags].
    public bool IsEnum { get; set; }
    public bool IsFlags { get; set; }
    public IReadOnlyList<EnumOption> EnumOptions { get; set; } = Array.Empty<EnumOption>();
    public EnumOption? SelectedEnumOption { get; set; }
    private string _flagsSummary = "(none)";

    /// <summary>True for a plain (non-enum) field - drives the text box's visibility.</summary>
    public bool IsNotEnum => !IsEnum;
    /// <summary>True for a plain enum (single-select combo).</summary>
    public bool IsSingleEnum => IsEnum && !IsFlags;
    /// <summary>True for a [Flags] enum (checkbox multi-select combo).</summary>
    public bool IsFlagsEnum => IsFlags;
    /// <summary>Whether the value selector is interactive (disabled while the slot is pinned to a global).</summary>
    public bool IsEditorEnabled => !IsPinned;

    /// <summary>Live "Read, Write" (or "(none)") summary shown on the closed [Flags] combo.</summary>
    public string FlagsSummary
    {
        get => _flagsSummary;
        internal set { if (_flagsSummary == (value ?? "")) return; _flagsSummary = value ?? ""; OnPropertyChanged(nameof(FlagsSummary)); }
    }

    /// <summary>True when this slot expects a number (its editor is a <see cref="NumberEditor"/>).</summary>
    public bool IsNumeric => Editor is NumberEditor;

    /// <summary>
    /// The field text. Validated as it changes (numeric slots must hold a well-formed number); raises
    /// <see cref="IsValid"/> and <see cref="ErrorMessage"/>.
    /// </summary>
    public string Text
    {
        get => _text;
        set
        {
            _text = value ?? "";
            UpdateValidation();
            OnPropertyChanged(nameof(Text));
            OnPropertyChanged(nameof(IsValid));
            OnPropertyChanged(nameof(ErrorMessage));
        }
    }

    public bool IsValid => _isValid;
    public string ErrorMessage => _errorMessage;

    private void UpdateValidation()
    {
        var t = _text.Trim();
        if (t.Length == 0 || t.StartsWith('$'))
        {
            _isValid = true;
            _errorMessage = "";
            return;
        }
        if (IsNumeric && !double.TryParse(t, NumberStyles.Float | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out _))
        {
            _isValid = false;
            _errorMessage = "Enter a valid number.";
            return;
        }
        _isValid = true;
        _errorMessage = "";
    }

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

/// <summary>
/// One selectable entry in an enum editor: a defined value (plain enums) or a single flag ([Flags]
/// enums), with its display name and - for flags - its checked state.
/// </summary>
public sealed class EnumOption : INotifyPropertyChanged
{
    private bool _isChecked;

    /// <summary>The member name shown in the UI (e.g. <c>Hue</c>, or a single flag name for a [Flags] enum).</summary>
    public string Display { get; set; } = string.Empty;

    /// <summary>The boxed enum value this option represents.</summary>
    public object? Value { get; set; }

    /// <summary>For [Flags] editors, whether this flag is part of the current selection.</summary>
    public bool IsChecked
    {
        get => _isChecked;
        set { if (_isChecked == value) return; _isChecked = value; OnPropertyChanged(); }
    }

    /// <summary>Rendered when shown as text (e.g. the closed combo button): the option's display name.</summary>
    public override string ToString() => Display;

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

/// <summary>UI wrapper for an engine <see cref="GlobalVariable"/> in the "Globals" work panel.</summary>
public sealed class GlobalEntry : INotifyPropertyChanged
{
    private string _name;
    private string _valueText;

    public GlobalEntry(GlobalVariable variable)
    {
        Variable = variable ?? throw new ArgumentNullException(nameof(variable));
        _name = variable.Name;
        _valueText = variable.Value?.ToString() ?? "";
    }

    public GlobalVariable Variable { get; }
    public string TypeName => TypeDisplay.Name(Variable.DataType);

    public string Name
    {
        get => _name;
        set { _name = value ?? ""; Variable.Name = _name; OnPropertyChanged(); }
    }

    public string ValueText
    {
        get => _valueText;
        set
        {
            _valueText = value ?? "";
            Variable.Value = Parse(_valueText);
            OnPropertyChanged();
        }
    }

    private object? Parse(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var type = Variable.DataType;
        if (type == typeof(string)) return text;
        try
        {
            if (type.IsEnum) return Enum.Parse(type, text, ignoreCase: true);
            return Convert.ChangeType(text, type, CultureInfo.InvariantCulture);
        }
        catch { return text; } // keep the raw text as a best-effort value
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

/// <summary>Minimal <see cref="ICommand"/> (WPF ships none); requeries via <see cref="CommandManager"/>.</summary>
public sealed class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;
    private readonly Predicate<object?>? _canExecute;

    public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
    public void Execute(object? parameter) => _execute(parameter);

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }
}

/// <summary>A named family of node types shown as one cluster in the node palette (e.g. "Extents").</summary>
public sealed class NodeGroup
{
    public NodeGroup(string name, IReadOnlyList<NodeGroupEntry> nodeTypes)
    {
        Name = name;
        NodeTypes = nodeTypes ?? throw new ArgumentNullException(nameof(nodeTypes));
    }

    public string Name { get; }
    public IReadOnlyList<NodeGroupEntry> NodeTypes { get; }
}

/// <summary>One node type within a palette family.</summary>
public sealed class NodeGroupEntry
{
    public NodeGroupEntry(NodeType type)
    {
        Type = type ?? throw new ArgumentNullException(nameof(type));
        // Under a family header, "Extents (Int16)" reads better as just "Int16".
        var open = type.Name.IndexOf('(', StringComparison.Ordinal);
        var close = open > 0 ? type.Name.IndexOf(')', open) : -1;
        Display = (open > 0 && close > open) ? type.Name[(open + 1)..close] : type.Name;
    }

    /// <summary>The node type this entry adds to the graph when clicked.</summary>
    public NodeType Type { get; }

    /// <summary>The name shown under the family header (the variant qualifier when the node name has one).</summary>
    public string Display { get; }

    public string Description => Type.Description ?? string.Empty;
}