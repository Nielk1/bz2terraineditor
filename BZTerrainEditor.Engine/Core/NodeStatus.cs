namespace BZTerrainEditor.Engine.Core;

/// <summary>
/// The outcome of a node's most recent run, for display only (green / blue / red in the editor).
/// It is never serialized into workflow files — it simply describes the last execution, and is
/// cleared before a new run or whenever the node (or its upstream wiring) is modified.
/// </summary>
public enum NodeStatus
{
    /// <summary>No information: the node has not run, its state was cleared, or it is a passive node (e.g. a text note).</summary>
    None = 0,

    /// <summary>Green: the node ran and produced a usable result.</summary>
    Success,

    /// <summary>Blue (soft failure): the node ran but produced nothing usable — e.g. it passed null on because its input was null or missing.</summary>
    Nulled,

    /// <summary>Red: the node failed (it threw, or an outer layer forced it red via <see cref="Node.SetError"/>).</summary>
    Failed,
}
