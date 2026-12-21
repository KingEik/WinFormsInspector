using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;

namespace King_Eik.WinFormsInspector;

internal sealed class InspectionResult
{
    public required Control OriginalSelection { get; init; }
    public required IReadOnlyList<Control> OriginalAncestors { get; init; }
    public required Control Selection { get; set; }

    public void InspectInDebugger()
    {
        Debugger.Break();

        // make sure this stays alive
        // prevents IDE hints that the method could be static
        GC.KeepAlive(this);
    }
}
