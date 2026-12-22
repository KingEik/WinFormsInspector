using System.Windows.Forms;

namespace WinFormsInspectorTestApp;

public partial class MainForm : Form
{
    public MainForm()
    {
        this.InitializeComponent();

        this.Controls.Add(
            new Label()
            {
                Text = "This label was not made with the designer and thus can have no name.",
                Bounds = new System.Drawing.Rectangle(20, 250, 400, 20)
            }
        );
    }
}
