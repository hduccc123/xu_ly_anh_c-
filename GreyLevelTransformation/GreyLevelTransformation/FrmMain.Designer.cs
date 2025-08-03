namespace Grey_Level_Transformation
{
    partial class FrmMain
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.getImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.getColorImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.getWhiteBlackImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.getGreyColorImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logaritImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.intensityLevelSlicingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.imageAveragingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.histogramToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.negativeImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hamMuImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lọcTrungBìnhMàuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.minMaxFilterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.getImageToolStripMenuItem,
            this.negativeImageToolStripMenuItem,
            this.lọcTrungBìnhMàuToolStripMenuItem,
            this.minMaxFilterToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // getImageToolStripMenuItem
            // 
            this.getImageToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.getColorImageToolStripMenuItem,
            this.getWhiteBlackImageToolStripMenuItem,
            this.getGreyColorImageToolStripMenuItem,
            this.logaritImageToolStripMenuItem,
            this.intensityLevelSlicingToolStripMenuItem,
            this.imageAveragingToolStripMenuItem,
            this.histogramToolStripMenuItem});
            this.getImageToolStripMenuItem.Name = "getImageToolStripMenuItem";
            this.getImageToolStripMenuItem.Size = new System.Drawing.Size(92, 24);
            this.getImageToolStripMenuItem.Text = "Get Image";
            // 
            // getColorImageToolStripMenuItem
            // 
            this.getColorImageToolStripMenuItem.Name = "getColorImageToolStripMenuItem";
            this.getColorImageToolStripMenuItem.Size = new System.Drawing.Size(243, 26);
            this.getColorImageToolStripMenuItem.Text = "Get Color Image";
            // 
            // getWhiteBlackImageToolStripMenuItem
            // 
            this.getWhiteBlackImageToolStripMenuItem.Name = "getWhiteBlackImageToolStripMenuItem";
            this.getWhiteBlackImageToolStripMenuItem.Size = new System.Drawing.Size(243, 26);
            this.getWhiteBlackImageToolStripMenuItem.Text = "Get White Black Image";
            // 
            // getGreyColorImageToolStripMenuItem
            // 
            this.getGreyColorImageToolStripMenuItem.Name = "getGreyColorImageToolStripMenuItem";
            this.getGreyColorImageToolStripMenuItem.Size = new System.Drawing.Size(243, 26);
            this.getGreyColorImageToolStripMenuItem.Text = "Get Grey Color Image";
            this.getGreyColorImageToolStripMenuItem.Click += new System.EventHandler(this.getGreyColorImageToolStripMenuItem_Click);
            // 
            // logaritImageToolStripMenuItem
            // 
            this.logaritImageToolStripMenuItem.Name = "logaritImageToolStripMenuItem";
            this.logaritImageToolStripMenuItem.Size = new System.Drawing.Size(243, 26);
            this.logaritImageToolStripMenuItem.Text = "Logarit Image";
            this.logaritImageToolStripMenuItem.Click += new System.EventHandler(this.logaritImageToolStripMenuItem_Click);
            // 
            // intensityLevelSlicingToolStripMenuItem
            // 
            this.intensityLevelSlicingToolStripMenuItem.Name = "intensityLevelSlicingToolStripMenuItem";
            this.intensityLevelSlicingToolStripMenuItem.Size = new System.Drawing.Size(243, 26);
            this.intensityLevelSlicingToolStripMenuItem.Text = "Intensity Level Slicing";
            this.intensityLevelSlicingToolStripMenuItem.Click += new System.EventHandler(this.intensityLevelSlicingToolStripMenuItem_Click);
            // 
            // imageAveragingToolStripMenuItem
            // 
            this.imageAveragingToolStripMenuItem.Name = "imageAveragingToolStripMenuItem";
            this.imageAveragingToolStripMenuItem.Size = new System.Drawing.Size(243, 26);
            this.imageAveragingToolStripMenuItem.Text = "Image Averaging";
            this.imageAveragingToolStripMenuItem.Click += new System.EventHandler(this.imageAveragingToolStripMenuItem_Click);
            // 
            // histogramToolStripMenuItem
            // 
            this.histogramToolStripMenuItem.Name = "histogramToolStripMenuItem";
            this.histogramToolStripMenuItem.Size = new System.Drawing.Size(243, 26);
            this.histogramToolStripMenuItem.Text = "Histogram";
            this.histogramToolStripMenuItem.Click += new System.EventHandler(this.histogramToolStripMenuItem_Click);
            // 
            // negativeImageToolStripMenuItem
            // 
            this.negativeImageToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hamMuImageToolStripMenuItem});
            this.negativeImageToolStripMenuItem.Name = "negativeImageToolStripMenuItem";
            this.negativeImageToolStripMenuItem.Size = new System.Drawing.Size(129, 24);
            this.negativeImageToolStripMenuItem.Text = "Negative Image";
            // 
            // hamMuImageToolStripMenuItem
            // 
            this.hamMuImageToolStripMenuItem.Name = "hamMuImageToolStripMenuItem";
            this.hamMuImageToolStripMenuItem.Size = new System.Drawing.Size(191, 26);
            this.hamMuImageToolStripMenuItem.Text = "HamMu Image";
            this.hamMuImageToolStripMenuItem.Click += new System.EventHandler(this.hamMuImageToolStripMenuItem_Click);
            // 
            // lọcTrungBìnhMàuToolStripMenuItem
            // 
            this.lọcTrungBìnhMàuToolStripMenuItem.Name = "lọcTrungBìnhMàuToolStripMenuItem";
            this.lọcTrungBìnhMàuToolStripMenuItem.Size = new System.Drawing.Size(151, 24);
            this.lọcTrungBìnhMàuToolStripMenuItem.Text = "Lọc trung bình màu";
            this.lọcTrungBìnhMàuToolStripMenuItem.Click += new System.EventHandler(this.lọcTrungBìnhMàuToolStripMenuItem_Click);
            // 
            // minMaxFilterToolStripMenuItem
            // 
            this.minMaxFilterToolStripMenuItem.Name = "minMaxFilterToolStripMenuItem";
            this.minMaxFilterToolStripMenuItem.Size = new System.Drawing.Size(115, 24);
            this.minMaxFilterToolStripMenuItem.Text = "Min max filter";
            this.minMaxFilterToolStripMenuItem.Click += new System.EventHandler(this.minMaxFilterToolStripMenuItem_Click);
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FrmMain";
            this.Text = "Grey Level Transfomation";
            this.Load += new System.EventHandler(this.FrmMain_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem getImageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem getColorImageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem getWhiteBlackImageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem getGreyColorImageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem negativeImageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logaritImageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem hamMuImageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem intensityLevelSlicingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem imageAveragingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem histogramToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lọcTrungBìnhMàuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem minMaxFilterToolStripMenuItem;
    }
}

