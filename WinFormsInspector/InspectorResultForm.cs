using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace King_Eik.WinFormsInspector;

internal sealed partial class InspectorResultForm : Form
{
    /// <summary> Disables the close button </summary>
    private const int CP_NOCLOSE_BUTTON = 0x200;

    private InspectionResult? inspectionResult;

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams createParams = base.CreateParams;
            createParams.ClassStyle |= CP_NOCLOSE_BUTTON;
            return createParams;
        }
    }

    public InspectorResultForm()
    {
        this.InitializeComponent();
    }

    public void SetInspectionResult(InspectionResult? result)
    {
        this.inspectionResult = result;

        this.cb_resultTree.Items.Clear();

        if (this.inspectionResult != null)
        {
            this.inspectionResult.Selection = this.inspectionResult.OriginalAncestors[this.inspectionResult.OriginalAncestors.Count - 1];

            this.cb_resultTree.Items.AddRange([.. GetAncestorsAsStrings(this.inspectionResult.OriginalAncestors)]);
            this.cb_resultTree.SelectedIndex = this.inspectionResult.OriginalAncestors.Count - 1;
        }

        this.RenderSelection();

        bool gotData = this.inspectionResult != null;
        this.cb_resultTree.Enabled = gotData;
        this.btn_inspect.Enabled = gotData;
    }

    public void Reset()
    {
        this.SetInspectionResult(null);
    }

    private static IEnumerable<string> GetAncestorsAsStrings(IReadOnlyList<Control> ancestors)
    {
        return ancestors.Select(c => $"{c.Name}: {c.GetType().Name}");
    }

    private void RenderSelection()
    {
        if (this.inspectionResult == null)
        {
            this.tb_results.Text = "";
            return;
        }

        Control selection = this.inspectionResult.Selection;

        this.tb_results.Text =
            $"""
             {selection.GetType().FullName}
             Name: {selection.Name}
             """;
    }

    private void InspectorResultForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        // never let the user close this window
        e.Cancel = true;
    }

    private void cb_resultTree_SelectedIndexChanged(object sender, System.EventArgs e)
    {
        int index = this.cb_resultTree.SelectedIndex;
        if (
            this.inspectionResult == null ||
            index < 0 ||
            index >= this.inspectionResult.OriginalAncestors.Count
        )
            return;

        this.inspectionResult.Selection = this.inspectionResult.OriginalAncestors[index];
        this.RenderSelection();
    }

    private void btn_inspect_Click(object sender, System.EventArgs e)
    {
        this.inspectionResult?.InspectInDebugger();
    }
}
