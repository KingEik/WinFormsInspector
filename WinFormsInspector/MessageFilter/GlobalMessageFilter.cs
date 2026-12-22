using System;
using System.Drawing;
using System.Windows.Forms;

namespace King_Eik.WinFormsInspector.MessageFilter;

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
                    operationType: OperationType.Toggle
                );

                // filter this message out
                return true;

            case WM_MOUSEMOVE:
                if (!this.isSelectionActive) break;

                this.FireEvent(
                    hWnd: m.HWnd,
                    position: GetPosition(m.LParam),
                    operationType: OperationType.Update
                );

                break;

            case WM_LBUTTONDOWN:
                if (!this.isSelectionActive) break;

                this.FireEvent(
                    hWnd: m.HWnd,
                    position: GetPosition(m.LParam),
                    operationType: (Control.ModifierKeys & Keys.Control) == Keys.Control
                        ? OperationType.Break
                        : OperationType.Select
                );

                // filter this message out
                return true;

            case WM_MOUSELEAVE:
                if (!this.isSelectionActive) break;

                // no state change just hide the overlay if we leave
                this.FireEvent(
                    hWnd: m.HWnd,
                    position: null,
                    operationType: OperationType.Hide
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

    private void FireEvent(IntPtr hWnd, Point? position, OperationType operationType)
    {
        InspectorEvent inspectorEvent = new()
        {
            HWnd = hWnd,
            Position = position,
            OperationType = operationType
        };

        if (operationType == OperationType.Toggle)
            this.isSelectionActive = !this.isSelectionActive;

        if (inspectorEvent.EndSelection)
            this.isSelectionActive = false;

        this.handler(inspectorEvent);
    }
}
