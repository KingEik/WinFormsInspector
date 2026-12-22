using System;
using System.Drawing;
using System.Linq;

namespace King_Eik.WinFormsInspector.MessageFilter;

internal sealed record InspectorEvent
{
    private static readonly OperationType[] EndSelectionOperations = [OperationType.Select, OperationType.Break];

    /// <summary>
    /// The window handle for the targeted control.
    /// </summary>
    public required IntPtr HWnd { get; init; }

    /// <summary>
    /// The position if the original message contained it.<br/>
    /// Position is always relative to the client-area (the window).
    /// </summary>
    public required Point? Position { get; init; }

    /// <summary>
    /// The requested type of operation.
    /// </summary>
    public required OperationType OperationType { get; init; }

    /// <summary>
    /// The operation ended this selection.
    /// </summary>
    public bool EndSelection => EndSelectionOperations.Contains(this.OperationType);
}
