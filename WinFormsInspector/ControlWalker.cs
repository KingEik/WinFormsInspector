using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace King_Eik.WinFormsInspector;

internal static partial class ControlWalker
{
    public static InspectionResult? GetInspectionResult(IntPtr hWnd, Point? clientPosition)
    {
        Control? control = Control.FromHandle(hWnd);
        Point? screenPosition = null;

        if (control == null)
        {
            Trace.TraceWarning("Could not resolve a control for the given handle.");
            control = GetFormUnderCursor();
        }
        else if (clientPosition != null)
        {
            screenPosition = control.PointToScreen(clientPosition.Value);
        }

        if (control != null)
        {
            Control outermostControl = GetOutermostControl(control);

            screenPosition ??= Cursor.Position;

            Control target = GetDeepestTargetedControl(outermostControl, screenPosition.Value);

            return new InspectionResult
            {
                OriginalSelection = target,
                Selection = target,
                OriginalAncestors = GetAncestorList(target),
            };
        }

        return null;
    }

    private static Control GetDeepestTargetedControl(Control parent, Point screenPosition)
    {
        // TODO: Check if this is correct or if more position translation is required
        Control? child = parent.GetChildAtPoint(parent.PointToClient(screenPosition), GetChildAtPointSkip.None);
        while (child != null)
        {
            parent = child;
            child = parent.GetChildAtPoint(parent.PointToClient(screenPosition), GetChildAtPointSkip.None);
        }
        return parent;
    }

    private static Control GetOutermostControl(Control child)
    {
        while (child.Parent != null)
            child = child.Parent;

        return child;
    }

    private static List<Control> GetAncestorList(Control target)
    {
        List<Control> list = [];
        for (Control? ancestor = target; ancestor != null; ancestor = ancestor.Parent)
        {
            list.Add(ancestor);
        }
        list.Reverse();
        return list;
    }

    private static Form? GetFormUnderCursor()
    {
        IntPtr hwnd = WindowFromPoint(Cursor.Position);

        foreach (Form form in Application.OpenForms)
        {
            if (
                form.Visible && (
                    hwnd == form.Handle ||
                    IsChild(form.Handle, hwnd)
                )
            )
                return form;
        }

        return null;
    }

    [LibraryImport("user32.dll")]
    private static partial IntPtr WindowFromPoint(Point point);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool IsChild(IntPtr hWndParent, IntPtr hWnd);
}
