namespace King_Eik.WinFormsInspector.Forms;

partial class BoundingBoxOverlay
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.SuspendLayout();
        // 
        // BoundingBoxOverlay
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.Magenta;
        this.ClientSize = new System.Drawing.Size(800, 450);
        this.ControlBox = false;
        this.DoubleBuffered = true;
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "BoundingBoxOverlay";
        this.ShowIcon = false;
        this.ShowInTaskbar = false;
        this.Text = "BoundingBoxOverlay";
        this.TopMost = true;
        this.TransparencyKey = System.Drawing.Color.Magenta;
        this.ResumeLayout(false);
    }

    #endregion
}