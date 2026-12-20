using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsInspector;

internal static class ControlWalker
{
    public static InspectionResult? GetInspectionResult(IntPtr hWnd, Point? clientPosition)
    {
        Control? control = Control.FromHandle(hWnd);

        if (control == null) Trace.TraceWarning("Could not resolve a control for the given handle.");

        return null;
    }

    private static Control? GetDeepestTargetedControl(Control parent, Point clientPosition)
    {
        return null;
    }
}
