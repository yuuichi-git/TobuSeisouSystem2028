namespace Car {
    partial class CarView {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            RsTableLayoutPanelBase = new RisControls.RsTableLayoutPanel();
            RsMenuStrip1 = new RisControls.RsMenuStrip();
            RsStatusStrip1 = new RisControls.RsStatusStrip();
            RsTabControl1 = new RisControls.RsTabControl();
            TabPage1 = new TabPage();
            TabPage2 = new TabPage();
            TabPage3 = new TabPage();
            TabPage4 = new TabPage();
            RsTableLayoutPanelBase.SuspendLayout();
            RsTabControl1.SuspendLayout();
            SuspendLayout();
            // 
            // RsTableLayoutPanelBase
            // 
            RsTableLayoutPanelBase.ColumnCount = 1;
            RsTableLayoutPanelBase.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            RsTableLayoutPanelBase.Controls.Add(RsMenuStrip1, 0, 0);
            RsTableLayoutPanelBase.Controls.Add(RsStatusStrip1, 0, 2);
            RsTableLayoutPanelBase.Controls.Add(RsTabControl1, 0, 1);
            RsTableLayoutPanelBase.Dock = DockStyle.Fill;
            RsTableLayoutPanelBase.Location = new Point(0, 0);
            RsTableLayoutPanelBase.Name = "RsTableLayoutPanelBase";
            RsTableLayoutPanelBase.RowCount = 3;
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            RsTableLayoutPanelBase.Size = new Size(1092, 698);
            RsTableLayoutPanelBase.TabIndex = 0;
            // 
            // RsMenuStrip1
            // 
            RsMenuStrip1.Location = new Point(0, 0);
            RsMenuStrip1.Name = "RsMenuStrip1";
            RsMenuStrip1.Size = new Size(1092, 24);
            RsMenuStrip1.TabIndex = 1;
            RsMenuStrip1.Text = "rsMenuStrip1";
            // 
            // RsStatusStrip1
            // 
            RsStatusStrip1.Location = new Point(0, 676);
            RsStatusStrip1.Name = "RsStatusStrip1";
            RsStatusStrip1.Size = new Size(1092, 22);
            RsStatusStrip1.TabIndex = 2;
            RsStatusStrip1.Text = "rsStatusStrip1";
            // 
            // RsTabControl1
            // 
            RsTabControl1.Controls.Add(TabPage1);
            RsTabControl1.Controls.Add(TabPage2);
            RsTabControl1.Controls.Add(TabPage3);
            RsTabControl1.Controls.Add(TabPage4);
            RsTabControl1.Dock = DockStyle.Fill;
            RsTabControl1.ItemSize = new Size(150, 20);
            RsTabControl1.Location = new Point(3, 27);
            RsTabControl1.Name = "RsTabControl1";
            RsTabControl1.SelectedIndex = 0;
            RsTabControl1.Size = new Size(1086, 644);
            RsTabControl1.SizeMode = TabSizeMode.Fixed;
            RsTabControl1.TabIndex = 3;
            // 
            // TabPage1
            // 
            TabPage1.Location = new Point(4, 24);
            TabPage1.Name = "TabPage1";
            TabPage1.Padding = new Padding(3);
            TabPage1.Size = new Size(1078, 616);
            TabPage1.TabIndex = 0;
            TabPage1.Text = "車検証";
            TabPage1.UseVisualStyleBackColor = true;
            // 
            // TabPage2
            // 
            TabPage2.Location = new Point(4, 24);
            TabPage2.Name = "TabPage2";
            TabPage2.Padding = new Padding(3);
            TabPage2.Size = new Size(1078, 616);
            TabPage2.TabIndex = 1;
            TabPage2.Text = "自動車検査証記録事項";
            TabPage2.UseVisualStyleBackColor = true;
            // 
            // TabPage3
            // 
            TabPage3.Location = new Point(4, 24);
            TabPage3.Name = "TabPage3";
            TabPage3.Padding = new Padding(3);
            TabPage3.Size = new Size(1078, 616);
            TabPage3.TabIndex = 2;
            TabPage3.Text = "自賠責保険(旧)";
            TabPage3.UseVisualStyleBackColor = true;
            // 
            // TabPage4
            // 
            TabPage4.Location = new Point(4, 24);
            TabPage4.Name = "TabPage4";
            TabPage4.Padding = new Padding(3);
            TabPage4.Size = new Size(1078, 616);
            TabPage4.TabIndex = 3;
            TabPage4.Text = "自賠責保険(新)";
            TabPage4.UseVisualStyleBackColor = true;
            // 
            // CarView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1092, 698);
            Controls.Add(RsTableLayoutPanelBase);
            MainMenuStrip = RsMenuStrip1;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CarView";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CarView";
            Load += CarView_Load;
            RsTableLayoutPanelBase.ResumeLayout(false);
            RsTableLayoutPanelBase.PerformLayout();
            RsTabControl1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private RisControls.RsTableLayoutPanel RsTableLayoutPanelBase;
        private RisControls.RsMenuStrip RsMenuStrip1;
        private RisControls.RsStatusStrip RsStatusStrip1;
        private RisControls.RsTabControl RsTabControl1;
        private TabPage TabPage2;
        private TabPage TabPage1;
        private TabPage TabPage3;
        private TabPage TabPage4;
    }
}