namespace License {
    partial class LicenseCardView {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if(disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            RsTableLayoutPanelBase = new RisControls.RsTableLayoutPanel();
            RsStatusStrip1 = new RisControls.RsStatusStrip();
            RsMenuStrip1 = new RisControls.RsMenuStrip();
            RsTableLayoutPanelBase.SuspendLayout();
            SuspendLayout();
            // 
            // RsTableLayoutPanelBase
            // 
            RsTableLayoutPanelBase.ColumnCount = 1;
            RsTableLayoutPanelBase.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            RsTableLayoutPanelBase.Controls.Add(RsStatusStrip1, 0, 3);
            RsTableLayoutPanelBase.Controls.Add(RsMenuStrip1, 0, 0);
            RsTableLayoutPanelBase.Dock = DockStyle.Fill;
            RsTableLayoutPanelBase.Location = new Point(0, 0);
            RsTableLayoutPanelBase.Name = "RsTableLayoutPanelBase";
            RsTableLayoutPanelBase.RowCount = 4;
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            RsTableLayoutPanelBase.Size = new Size(498, 692);
            RsTableLayoutPanelBase.TabIndex = 1;
            // 
            // RsStatusStrip1
            // 
            RsStatusStrip1.Location = new Point(0, 670);
            RsStatusStrip1.Name = "RsStatusStrip1";
            RsStatusStrip1.Size = new Size(498, 22);
            RsStatusStrip1.TabIndex = 3;
            RsStatusStrip1.Text = "rsStatusStrip1";
            // 
            // RsMenuStrip1
            // 
            RsMenuStrip1.Location = new Point(0, 0);
            RsMenuStrip1.Name = "RsMenuStrip1";
            RsMenuStrip1.Size = new Size(498, 24);
            RsMenuStrip1.TabIndex = 2;
            RsMenuStrip1.Text = "rsMenuStrip1";
            // 
            // LicenseCardView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(498, 692);
            Controls.Add(RsTableLayoutPanelBase);
            MainMenuStrip = RsMenuStrip1;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LicenseCardView";
            StartPosition = FormStartPosition.CenterParent;
            Text = "LicenseCardView";
            Load += LicenseCardView_Load;
            RsTableLayoutPanelBase.ResumeLayout(false);
            RsTableLayoutPanelBase.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private RisControls.RsTableLayoutPanel RsTableLayoutPanelBase;
        private RisControls.RsStatusStrip RsStatusStrip1;
        private RisControls.RsMenuStrip RsMenuStrip1;
    }
}
