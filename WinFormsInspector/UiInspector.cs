using King_Eik.WinFormsInspector.Forms;
using King_Eik.WinFormsInspector.MessageFilter;
using System.Windows.Forms;

namespace King_Eik.WinFormsInspector;

/// <summary>
/// Main entry point for the WinFormsInspector.
/// </summary>
public static class UiInspector
{
    private static readonly BoundingBoxOverlay overlayForm = new();
    private static readonly InspectorResultForm resultForm = new();

    private static readonly GlobalMessageFilter messageFilter = new(InspectorEventHandler);

    /// <summary>
    /// Initializes the inspector for the application.<br/>
    /// Access at runtime using Ctrl+Shift+Alt+F12.
    /// </summary>
    public static void Attach()
    {
        Application.AddMessageFilter(messageFilter);
        resultForm.Show();
        overlayForm.Show();
        overlayForm.Reset();
    }

    /// <summary>
    /// Removes the inspector.
    /// </summary>
    public static void Detach()
    {
        Application.RemoveMessageFilter(messageFilter);
        messageFilter.Reset();
        overlayForm.Reset();
        overlayForm.Hide();
        resultForm.Reset();
        resultForm.Hide();
    }

    private static void InspectorEventHandler(InspectorEvent inspectorEvent)
    {
        if (inspectorEvent.OperationType == OperationType.Hide)
        {
            overlayForm.Reset();
            return;
        }

        InspectionResult? result = ControlWalker.GetInspectionResult(inspectorEvent.HWnd, inspectorEvent.Position);

        if (result == null)
        {
            overlayForm.Reset();
            return;
        }

        if (inspectorEvent.EndSelection)
        {
            resultForm.SetInspectionResult(result, inspectorEvent.OperationType);
            overlayForm.Reset();
            return;
        }

        overlayForm.SetBoundingBoxes(
            result.OriginalAncestors[0].RectangleToScreen(result.OriginalAncestors[0].ClientRectangle),
            [
                new BoundingBoxOverlay.BoundingBox
                {
                    Bounds = result.OriginalSelection.RectangleToScreen(result.OriginalSelection.ClientRectangle),
                    Label = result.OriginalSelection.Name,
                }
            ]
        );
    }
}
