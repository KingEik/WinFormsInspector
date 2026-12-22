using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace King_Eik.WinFormsInspector.Forms;

internal sealed partial class BoundingBoxOverlay : Form
{
    /// <summary>
    /// Bounding box to be drawn.<br/>
    /// Coordinates have to be relative to the screen.<br/>
    /// <see cref="Color.Magenta"/> means Transparent.
    /// </summary>
    internal sealed record BoundingBox
    {
        public required Rectangle Bounds { get; init; }
        public required string Label { get; init; }
        public Color Color { get; init; } = Color.Red;
        public Color TextForeground { get; init; } = Color.Black;
        public Color TextBackground { get; init; } = Color.White;
    }

    private IReadOnlyList<BoundingBox> boxes = [];

    /// <summary> Marks the window as layered (transparent) </summary>
    private const int WS_EX_LAYERED = 0x00080000;

    /// <summary> Makes the window not catch the focus when clicked </summary>
    private const int WS_EX_NOACTIVATE = 0x08000000;

    /// <summary> Makes the window transparent </summary>
    private const int WS_EX_TRANSPARENT = 0x00000020;

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams createParams = base.CreateParams;
            createParams.ExStyle |= WS_EX_LAYERED | WS_EX_NOACTIVATE | WS_EX_TRANSPARENT;
            return createParams;
        }
    }

    protected override bool ShowWithoutActivation => true;

    public BoundingBoxOverlay()
    {
        this.InitializeComponent();
    }

    /// <summary>
    /// Sets the overlay's position and size in screen coordinates and replaces all bounding boxes.
    /// Coordinates must be in screen coordinates.
    /// </summary>
    public void SetBoundingBoxes(Rectangle bounds, IEnumerable<BoundingBox> boxes)
    {
        bounds.Inflate(2, 2);
        this.Bounds = bounds;
        this.boxes = [.. boxes];
        this.Invalidate();
    }

    public void Reset()
    {
        this.SetBoundingBoxes(Rectangle.Empty, []);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        foreach (BoundingBox box in this.boxes)
        {
            // Convert screen coordinates to overlay coordinates.
            Rectangle bounds = box.Bounds;
            bounds.Offset(-this.Left, -this.Top);

            using Pen pen = new(box.Color, 2);

            g.DrawRectangle(pen, bounds);

            if (!string.IsNullOrEmpty(box.Label))
            {
                using SolidBrush brush = new(box.TextBackground);
                using SolidBrush textBrush = new(box.TextForeground);

                SizeF textSize = g.MeasureString(box.Label, this.Font);

                RectangleF labelBounds = new(
                    bounds.Left,
                    bounds.Top,
                    textSize.Width + 6,
                    textSize.Height + 4);

                g.FillRectangle(brush, labelBounds);
                g.DrawRectangle(pen, labelBounds);

                g.DrawString(
                    box.Label,
                    this.Font,
                    textBrush,
                    bounds.Left + 3,
                    bounds.Top + 2
                );
            }
        }
    }
}
