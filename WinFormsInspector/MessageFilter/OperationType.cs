namespace King_Eik.WinFormsInspector.MessageFilter;

internal enum OperationType
{
    /// <summary> Redraw the bounding box </summary>
    Update,

    /// <summary> Select a control </summary>
    Select,

    /// <summary> Enter/exit select mode </summary>
    Toggle,

    /// <summary> Hide bounding box but keep selecting </summary>
    Hide,

    /// <summary> Select a control and immidiatly break to debugger </summary>
    Break,
}
