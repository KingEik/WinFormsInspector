using System;
using System.Drawing;
using System.Windows.Forms;

namespace King_Eik.WinFormsInspector;

internal sealed class GlobalMessageFilter : IMessageFilter
{
    private const Keys requiredModifiers = Keys.Shift | Keys.Control | Keys.Alt;

    private readonly Action<InspectorEvent> handler;

    private bool isSelectionActive = false;

    public GlobalMessageFilter(Action<InspectorEvent> handler)
    {
        this.handler = handler;
    }

    public void Reset()
    {
        if (!this.isSelectionActive) return;

        this.isSelectionActive = false;
    }

    public bool PreFilterMessage(ref Message m)
    {
        const int WM_KEYUP = 0x0101;
        const int WM_MOUSEMOVE = 0x0200;
        const int WM_LBUTTONDOWN = 0x0201;
        const int WM_MOUSELEAVE = 0x02A3;

        switch (m.Msg)
        {
            case WM_KEYUP:
                Keys key = (Keys)m.WParam.ToInt32() & Keys.KeyCode;

                if (key != Keys.F12 || (Control.ModifierKeys & requiredModifiers) != requiredModifiers)
                    break;

                // we should switch the selection mode
                this.FireEvent(
                    hWnd: m.HWnd,
                    position: null,
                    doSelection: false,
                    toggleSelection: true
                );

                // filter this message out
                return true;

            case WM_MOUSEMOVE:
                if (!this.isSelectionActive) break;

                this.FireEvent(
                    hWnd: m.HWnd,
                    position: GetPosition(m.LParam),
                    doSelection: false,
                    toggleSelection: false
                );

                break;

            case WM_LBUTTONDOWN:
                if (!this.isSelectionActive) break;

                this.FireEvent(
                    hWnd: m.HWnd,
                    position: GetPosition(m.LParam),
                    doSelection: true,
                    toggleSelection: true
                );

                // filter this message out
                return true;

            case WM_MOUSELEAVE:
                if (!this.isSelectionActive) break;

                // no state change just hide the overlay if we leave
                this.handler(
                    new InspectorEvent
                    {
                        HWnd = m.HWnd,
                        Position = null,
                        DoSelection = false,
                        EndSelection = true,
                    }
                );

                break;
        }

        // don't consume the message
        return false;
    }

    private static Point GetPosition(nint lParam)
    {
        // unchecked means we accept overflows
        int x = unchecked((short)(long)lParam);
        int y = unchecked((short)((long)lParam >> 16));

        return new(x, y);
    }

    private void FireEvent(IntPtr hWnd, Point? position, bool doSelection, bool toggleSelection)
    {
        InspectorEvent inspectorEvent = new()
        {
            HWnd = hWnd,
            Position = position,
            DoSelection = doSelection,
            EndSelection = this.isSelectionActive && toggleSelection
        };

        if (toggleSelection)
            this.isSelectionActive = !this.isSelectionActive;

        this.handler(inspectorEvent);
    }

    public sealed record InspectorEvent
    {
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
        /// Flag if anything was selected.
        /// </summary>
        public required bool DoSelection { get; init; }

        /// <summary>
        /// Flag for ending the selection.
        /// </summary>
        public required bool EndSelection { get; init; }
    }
}
