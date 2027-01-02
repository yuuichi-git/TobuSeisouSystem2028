namespace Staff {
    partial class StaffList {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StaffList));
            RsTableLayoutPanelBase = new RisControls.RsTableLayoutPanel();
            RsMenuStrip1 = new RisControls.RsMenuStrip();
            RsStatusStrip1 = new RisControls.RsStatusStrip();
            RsPanelTop = new RisControls.RsPanel();
            RsCheckBoxDelete = new RisControls.RsCheckBox();
            RsButtonUpdate = new RisControls.RsButton();
            FpSpreadList = new FarPoint.Win.Spread.FpSpread(FarPoint.Win.Spread.LegacyBehaviors.None, resources.GetObject("RsTableLayoutPanelBase.Controls"));
            RsTabControl1 = new RisControls.RsTabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            tabPage3 = new TabPage();
            tabPage4 = new TabPage();
            tabPage5 = new TabPage();
            tabPage6 = new TabPage();
            tabPage7 = new TabPage();
            tabPage8 = new TabPage();
            tabPage9 = new TabPage();
            tabPage10 = new TabPage();
            tabPage11 = new TabPage();
            SheetViewList = FpSpreadList.GetSheet(0);
            RsTableLayoutPanelBase.SuspendLayout();
            RsPanelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)FpSpreadList).BeginInit();
            RsTabControl1.SuspendLayout();
            SuspendLayout();
            // 
            // RsTableLayoutPanelBase
            // 
            RsTableLayoutPanelBase.ColumnCount = 1;
            RsTableLayoutPanelBase.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            RsTableLayoutPanelBase.Controls.Add(RsMenuStrip1, 0, 0);
            RsTableLayoutPanelBase.Controls.Add(RsStatusStrip1, 0, 4);
            RsTableLayoutPanelBase.Controls.Add(RsPanelTop, 0, 1);
            RsTableLayoutPanelBase.Controls.Add(FpSpreadList, 0, 3);
            RsTableLayoutPanelBase.Controls.Add(RsTabControl1, 0, 2);
            RsTableLayoutPanelBase.Dock = DockStyle.Fill;
            RsTableLayoutPanelBase.Location = new Point(0, 0);
            RsTableLayoutPanelBase.Name = "RsTableLayoutPanelBase";
            RsTableLayoutPanelBase.RowCount = 5;
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            RsTableLayoutPanelBase.Size = new Size(1904, 1041);
            RsTableLayoutPanelBase.TabIndex = 0;
            // 
            // RsMenuStrip1
            // 
            RsMenuStrip1.Location = new Point(0, 0);
            RsMenuStrip1.Name = "RsMenuStrip1";
            RsMenuStrip1.Size = new Size(1904, 24);
            RsMenuStrip1.TabIndex = 0;
            RsMenuStrip1.Text = "rsMenuStrip1";
            // 
            // RsStatusStrip1
            // 
            RsStatusStrip1.Location = new Point(0, 1019);
            RsStatusStrip1.Name = "RsStatusStrip1";
            RsStatusStrip1.Size = new Size(1904, 22);
            RsStatusStrip1.TabIndex = 1;
            RsStatusStrip1.Text = "rsStatusStrip1";
            // 
            // RsPanelTop
            // 
            RsPanelTop.Controls.Add(RsCheckBoxDelete);
            RsPanelTop.Controls.Add(RsButtonUpdate);
            RsPanelTop.Dock = DockStyle.Fill;
            RsPanelTop.Location = new Point(3, 27);
            RsPanelTop.Name = "RsPanelTop";
            RsPanelTop.Size = new Size(1898, 32);
            RsPanelTop.TabIndex = 2;
            // 
            // RsCheckBoxDelete
            // 
            RsCheckBoxDelete.AutoSize = true;
            RsCheckBoxDelete.Location = new Point(1440, 8);
            RsCheckBoxDelete.Name = "RsCheckBoxDelete";
            RsCheckBoxDelete.Size = new Size(147, 19);
            RsCheckBoxDelete.TabIndex = 5;
            RsCheckBoxDelete.Text = "削除済レコードも表示する";
            RsCheckBoxDelete.UseVisualStyleBackColor = true;
            // 
            // RsButtonUpdate
            // 
            RsButtonUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            RsButtonUpdate.Location = new Point(1600, 0);
            RsButtonUpdate.Name = "RsButtonUpdate";
            RsButtonUpdate.Size = new Size(180, 32);
            RsButtonUpdate.TabIndex = 4;
            RsButtonUpdate.Text = "最　新　化";
            RsButtonUpdate.UseVisualStyleBackColor = true;
            RsButtonUpdate.Click += RsButtonUpdate_Click;
            // 
            // FpSpreadList
            // 
            FpSpreadList.AccessibleDescription = "FpSpreadList, Sheet1, Row 0, Column 0";
            FpSpreadList.Dock = DockStyle.Fill;
            FpSpreadList.Font = new Font("ＭＳ Ｐゴシック", 11F);
            FpSpreadList.Location = new Point(3, 99);
            FpSpreadList.Name = "FpSpreadList";
            FpSpreadList.Size = new Size(1898, 915);
            FpSpreadList.TabIndex = 3;
            FpSpreadList.CellDoubleClick += FpSpreadList_CellDoubleClick;
            // 
            // RsTabControl1
            // 
            RsTabControl1.Controls.Add(tabPage1);
            RsTabControl1.Controls.Add(tabPage2);
            RsTabControl1.Controls.Add(tabPage3);
            RsTabControl1.Controls.Add(tabPage4);
            RsTabControl1.Controls.Add(tabPage5);
            RsTabControl1.Controls.Add(tabPage6);
            RsTabControl1.Controls.Add(tabPage7);
            RsTabControl1.Controls.Add(tabPage8);
            RsTabControl1.Controls.Add(tabPage9);
            RsTabControl1.Controls.Add(tabPage10);
            RsTabControl1.Controls.Add(tabPage11);
            RsTabControl1.Dock = DockStyle.Fill;
            RsTabControl1.Location = new Point(3, 65);
            RsTabControl1.Margin = new Padding(3, 3, 3, 0);
            RsTabControl1.Name = "RsTabControl1";
            RsTabControl1.SelectedIndex = 0;
            RsTabControl1.Size = new Size(1898, 31);
            RsTabControl1.SizeMode = TabSizeMode.FillToRight;
            RsTabControl1.TabIndex = 4;
            // 
            // tabPage1
            // 
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1890, 3);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "あ行";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1890, 3);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "か行";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(1890, 3);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "さ行";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Size = new Size(1890, 3);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "た行";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // tabPage5
            // 
            tabPage5.Location = new Point(4, 24);
            tabPage5.Name = "tabPage5";
            tabPage5.Size = new Size(1890, 3);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "な行";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // tabPage6
            // 
            tabPage6.Location = new Point(4, 24);
            tabPage6.Name = "tabPage6";
            tabPage6.Size = new Size(1890, 3);
            tabPage6.TabIndex = 5;
            tabPage6.Text = "は行";
            tabPage6.UseVisualStyleBackColor = true;
            // 
            // tabPage7
            // 
            tabPage7.Location = new Point(4, 24);
            tabPage7.Name = "tabPage7";
            tabPage7.Size = new Size(1890, 3);
            tabPage7.TabIndex = 6;
            tabPage7.Text = "ま行";
            tabPage7.UseVisualStyleBackColor = true;
            // 
            // tabPage8
            // 
            tabPage8.Location = new Point(4, 24);
            tabPage8.Name = "tabPage8";
            tabPage8.Size = new Size(1890, 3);
            tabPage8.TabIndex = 7;
            tabPage8.Text = "や行";
            tabPage8.UseVisualStyleBackColor = true;
            // 
            // tabPage9
            // 
            tabPage9.Location = new Point(4, 24);
            tabPage9.Name = "tabPage9";
            tabPage9.Size = new Size(1890, 3);
            tabPage9.TabIndex = 8;
            tabPage9.Text = "ら行";
            tabPage9.UseVisualStyleBackColor = true;
            // 
            // tabPage10
            // 
            tabPage10.Location = new Point(4, 24);
            tabPage10.Name = "tabPage10";
            tabPage10.Size = new Size(1890, 3);
            tabPage10.TabIndex = 9;
            tabPage10.Text = "わ行";
            tabPage10.UseVisualStyleBackColor = true;
            // 
            // tabPage11
            // 
            tabPage11.Location = new Point(4, 24);
            tabPage11.Name = "tabPage11";
            tabPage11.Size = new Size(1890, 3);
            tabPage11.TabIndex = 10;
            tabPage11.Text = "全行";
            tabPage11.UseVisualStyleBackColor = true;
            // 
            // StaffList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1904, 1041);
            Controls.Add(RsTableLayoutPanelBase);
            MainMenuStrip = RsMenuStrip1;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "StaffList";
            Text = "StaffList";
            FormClosing += StaffList_FormClosing;
            Load += StaffList_Load;
            RsTableLayoutPanelBase.ResumeLayout(false);
            RsTableLayoutPanelBase.PerformLayout();
            RsPanelTop.ResumeLayout(false);
            RsPanelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)FpSpreadList).EndInit();
            RsTabControl1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private RisControls.RsTableLayoutPanel RsTableLayoutPanelBase;
        private RisControls.RsMenuStrip RsMenuStrip1;
        private RisControls.RsStatusStrip RsStatusStrip1;
        private RisControls.RsPanel RsPanelTop;
        private FarPoint.Win.Spread.FpSpread FpSpreadList;
        private RisControls.RsButton RsButtonUpdate;
        private RisControls.RsCheckBox RsCheckBoxDelete;
        private RisControls.RsTabControl RsTabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private TabPage tabPage5;
        private TabPage tabPage6;
        private TabPage tabPage7;
        private TabPage tabPage8;
        private TabPage tabPage9;
        private TabPage tabPage10;
        private TabPage tabPage11;
        private FarPoint.Win.Spread.SheetView SheetViewList;
    }
}
