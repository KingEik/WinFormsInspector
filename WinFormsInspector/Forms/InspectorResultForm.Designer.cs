namespace King_Eik.WinFormsInspector.Forms;

partial class InspectorResultForm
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InspectorResultForm));
        this.lbl_tutorial = new System.Windows.Forms.Label();
        this.lbl_resultCaption = new System.Windows.Forms.Label();
        this.cb_resultTree = new System.Windows.Forms.ComboBox();
        this.tb_results = new System.Windows.Forms.TextBox();
        this.btn_inspect = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // lbl_tutorial
        // 
        this.lbl_tutorial.AutoSize = true;
        this.lbl_tutorial.Location = new System.Drawing.Point(12, 9);
        this.lbl_tutorial.Name = "lbl_tutorial";
        this.lbl_tutorial.Size = new System.Drawing.Size(470, 60);
        this.lbl_tutorial.TabIndex = 0;
        this.lbl_tutorial.Text = resources.GetString("lbl_tutorial.Text");
        // 
        // lbl_resultCaption
        // 
        this.lbl_resultCaption.AutoSize = true;
        this.lbl_resultCaption.Location = new System.Drawing.Point(12, 75);
        this.lbl_resultCaption.Name = "lbl_resultCaption";
        this.lbl_resultCaption.Size = new System.Drawing.Size(42, 15);
        this.lbl_resultCaption.TabIndex = 1;
        this.lbl_resultCaption.Text = "Result:";
        // 
        // cb_resultTree
        // 
        this.cb_resultTree.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.cb_resultTree.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cb_resultTree.Enabled = false;
        this.cb_resultTree.FormattingEnabled = true;
        this.cb_resultTree.Location = new System.Drawing.Point(60, 72);
        this.cb_resultTree.Name = "cb_resultTree";
        this.cb_resultTree.Size = new System.Drawing.Size(462, 23);
        this.cb_resultTree.TabIndex = 2;
        this.cb_resultTree.SelectedIndexChanged += this.cb_resultTree_SelectedIndexChanged;
        // 
        // tb_results
        // 
        this.tb_results.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.tb_results.Location = new System.Drawing.Point(12, 101);
        this.tb_results.Multiline = true;
        this.tb_results.Name = "tb_results";
        this.tb_results.PlaceholderText = "Nothing selected";
        this.tb_results.ReadOnly = true;
        this.tb_results.ScrollBars = System.Windows.Forms.ScrollBars.Both;
        this.tb_results.Size = new System.Drawing.Size(510, 435);
        this.tb_results.TabIndex = 3;
        // 
        // btn_inspect
        // 
        this.btn_inspect.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this.btn_inspect.Enabled = false;
        this.btn_inspect.Location = new System.Drawing.Point(12, 542);
        this.btn_inspect.Name = "btn_inspect";
        this.btn_inspect.Size = new System.Drawing.Size(165, 23);
        this.btn_inspect.TabIndex = 4;
        this.btn_inspect.Text = "Inspect in debugger";
        this.btn_inspect.UseVisualStyleBackColor = true;
        this.btn_inspect.Click += this.btn_inspect_Click;
        // 
        // InspectorResultForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(534, 577);
        this.Controls.Add(this.btn_inspect);
        this.Controls.Add(this.tb_results);
        this.Controls.Add(this.cb_resultTree);
        this.Controls.Add(this.lbl_resultCaption);
        this.Controls.Add(this.lbl_tutorial);
        this.Name = "InspectorResultForm";
        this.ShowIcon = false;
        this.Text = "WinFormsInspector";
        this.FormClosing += this.InspectorResultForm_FormClosing;
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lbl_tutorial;
    private System.Windows.Forms.Label lbl_resultCaption;
    private System.Windows.Forms.ComboBox cb_resultTree;
    private System.Windows.Forms.TextBox tb_results;
    private System.Windows.Forms.Button btn_inspect;
}