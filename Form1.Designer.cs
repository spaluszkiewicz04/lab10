namespace lab10
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Button btnExportJson;
        private System.Windows.Forms.ListBox lstSequences;
        private System.Windows.Forms.TextBox txtDetails;
        private OxyPlot.WindowsForms.PlotView plotViewLengths;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.btnExportJson = new System.Windows.Forms.Button();
            this.lstSequences = new System.Windows.Forms.ListBox();
            this.txtDetails = new System.Windows.Forms.TextBox();
            this.plotViewLengths = new OxyPlot.WindowsForms.PlotView();
            this.SuspendLayout();
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(12, 12);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(120, 40);
            this.btnLoad.Text = "Wczytaj FASTA";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnExportCsv
            // 
            this.btnExportCsv.Location = new System.Drawing.Point(138, 12);
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.Size = new System.Drawing.Size(120, 40);
            this.btnExportCsv.Text = "Eksportuj CSV";
            this.btnExportCsv.UseVisualStyleBackColor = true;
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);
            // 
            // btnExportJson
            // 
            this.btnExportJson.Location = new System.Drawing.Point(264, 12);
            this.btnExportJson.Name = "btnExportJson";
            this.btnExportJson.Size = new System.Drawing.Size(120, 40);
            this.btnExportJson.Text = "Eksportuj JSON";
            this.btnExportJson.UseVisualStyleBackColor = true;
            this.btnExportJson.Click += new System.EventHandler(this.btnExportJson_Click);
            // 
            // lstSequences
            // 
            this.lstSequences.FormattingEnabled = true;
            this.lstSequences.ItemHeight = 15;
            this.lstSequences.Location = new System.Drawing.Point(12, 58);
            this.lstSequences.Name = "lstSequences";
            this.lstSequences.Size = new System.Drawing.Size(372, 394);
            this.lstSequences.SelectedIndexChanged += new System.EventHandler(this.lstSequences_SelectedIndexChanged);
            // 
            // txtDetails
            // 
            this.txtDetails.Location = new System.Drawing.Point(390, 12);
            this.txtDetails.Multiline = true;
            this.txtDetails.Name = "txtDetails";
            this.txtDetails.ReadOnly = true;
            this.txtDetails.Size = new System.Drawing.Size(400, 150);
            this.txtDetails.Font = new System.Drawing.Font("Consolas", 10F);
            // 
            // plotViewLengths
            // 
            this.plotViewLengths.Location = new System.Drawing.Point(390, 168);
            this.plotViewLengths.Name = "plotViewLengths";
            this.plotViewLengths.PanCursor = System.Windows.Forms.Cursors.Hand;
            this.plotViewLengths.Size = new System.Drawing.Size(400, 284);
            this.plotViewLengths.ZoomHorizontalCursor = System.Windows.Forms.Cursors.SizeWE;
            this.plotViewLengths.ZoomRectangleCursor = System.Windows.Forms.Cursors.SizeNWSE;
            this.plotViewLengths.ZoomVerticalCursor = System.Windows.Forms.Cursors.SizeNS;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(802, 464);
            this.Controls.Add(this.plotViewLengths);
            this.Controls.Add(this.txtDetails);
            this.Controls.Add(this.lstSequences);
            this.Controls.Add(this.btnExportJson);
            this.Controls.Add(this.btnExportCsv);
            this.Controls.Add(this.btnLoad);
            this.Name = "Form1";
            this.Text = "Analizator FASTA";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}