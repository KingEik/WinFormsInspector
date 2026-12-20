using System.Windows.Forms;

namespace WinFormsInspector;

public static class WinFormsInspector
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
    }

    /// <summary>
    /// Removes the inspector.
    /// </summary>
    public static void Detach()
    {
        Application.RemoveMessageFilter(messageFilter);
        messageFilter.Reset();
        resultForm.Reset();
        overlayForm.Hide();
        resultForm.Hide();
    }

    private static void InspectorEventHandler(GlobalMessageFilter.InspectorEvent inspectorEvent)
    {
        if (inspectorEvent.EndSelection)
        {
            overlayForm.Hide();
            return;
        }

        // TODO:
        // Implement ControlWalker
        // Obtain BoundingBoxes and/or InspectionResult from ControlWalker
        // Update Forms
    }
}
