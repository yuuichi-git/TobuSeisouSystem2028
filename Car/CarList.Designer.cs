namespace Car {
    partial class CarList {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CarList));
            RsTableLayoutPanelBase = new RisControls.RsTableLayoutPanel();
            RsStatusStrip1 = new RisControls.RsStatusStrip();
            FpSpreadList = new FarPoint.Win.Spread.FpSpread(FarPoint.Win.Spread.LegacyBehaviors.None, resources.GetObject("RsTableLayoutPanelBase.Controls"));
            SheetViewList = FpSpreadList.GetSheet(0);
            RsMenuStrip1 = new RisControls.RsMenuStrip();
            RsPanelTop = new RisControls.RsPanel();
            RsCheckBoxDelete = new RisControls.RsCheckBox();
            RsButtonUpdate = new RisControls.RsButton();
            RsTableLayoutPanelBase.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)FpSpreadList).BeginInit();
            RsPanelTop.SuspendLayout();
            SuspendLayout();
            // 
            // RsTableLayoutPanelBase
            // 
            RsTableLayoutPanelBase.ColumnCount = 1;
            RsTableLayoutPanelBase.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            RsTableLayoutPanelBase.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            RsTableLayoutPanelBase.Controls.Add(RsStatusStrip1, 0, 3);
            RsTableLayoutPanelBase.Controls.Add(FpSpreadList, 0, 2);
            RsTableLayoutPanelBase.Controls.Add(RsMenuStrip1, 0, 0);
            RsTableLayoutPanelBase.Controls.Add(RsPanelTop, 0, 1);
            RsTableLayoutPanelBase.Dock = DockStyle.Fill;
            RsTableLayoutPanelBase.Location = new Point(0, 0);
            RsTableLayoutPanelBase.Name = "RsTableLayoutPanelBase";
            RsTableLayoutPanelBase.RowCount = 4;
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            RsTableLayoutPanelBase.Size = new Size(1904, 1041);
            RsTableLayoutPanelBase.TabIndex = 0;
            // 
            // RsStatusStrip1
            // 
            RsStatusStrip1.Location = new Point(0, 1019);
            RsStatusStrip1.Name = "RsStatusStrip1";
            RsStatusStrip1.Size = new Size(1904, 22);
            RsStatusStrip1.TabIndex = 2;
            RsStatusStrip1.Text = "rsStatusStrip1";
            // 
            // FpSpreadList
            // 
            FpSpreadList.AccessibleDescription = "FpSpreadList, Sheet1, Row 0, Column 0";
            FpSpreadList.Dock = DockStyle.Fill;
            FpSpreadList.Font = new Font("ＭＳ Ｐゴシック", 11F);
            FpSpreadList.Location = new Point(3, 65);
            FpSpreadList.Name = "FpSpreadList";
            FpSpreadList.Size = new Size(1898, 949);
            FpSpreadList.TabIndex = 0;
            FpSpreadList.CellDoubleClick += FpSpreadList_CellDoubleClick;
            // 
            // RsMenuStrip1
            // 
            RsMenuStrip1.Location = new Point(0, 0);
            RsMenuStrip1.Name = "RsMenuStrip1";
            RsMenuStrip1.Size = new Size(1904, 24);
            RsMenuStrip1.TabIndex = 1;
            RsMenuStrip1.Text = "rsMenuStrip1";
            // 
            // RsPanelTop
            // 
            RsPanelTop.Controls.Add(RsCheckBoxDelete);
            RsPanelTop.Controls.Add(RsButtonUpdate);
            RsPanelTop.Dock = DockStyle.Fill;
            RsPanelTop.Location = new Point(3, 27);
            RsPanelTop.Name = "RsPanelTop";
            RsPanelTop.Size = new Size(1898, 32);
            RsPanelTop.TabIndex = 3;
            // 
            // RsCheckBoxDelete
            // 
            RsCheckBoxDelete.AutoSize = true;
            RsCheckBoxDelete.Location = new Point(1440, 8);
            RsCheckBoxDelete.Name = "RsCheckBoxDelete";
            RsCheckBoxDelete.Size = new Size(147, 19);
            RsCheckBoxDelete.TabIndex = 4;
            RsCheckBoxDelete.Text = "削除済レコードも表示する";
            RsCheckBoxDelete.UseVisualStyleBackColor = true;
            // 
            // RsButtonUpdate
            // 
            RsButtonUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            RsButtonUpdate.Location = new Point(1652, 0);
            RsButtonUpdate.Name = "RsButtonUpdate";
            RsButtonUpdate.Size = new Size(180, 32);
            RsButtonUpdate.TabIndex = 3;
            RsButtonUpdate.Text = "最　新　化";
            RsButtonUpdate.UseVisualStyleBackColor = true;
            RsButtonUpdate.Click += RsButton_Click;
            // 
            // CarList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1904, 1041);
            Controls.Add(RsTableLayoutPanelBase);
            MainMenuStrip = RsMenuStrip1;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CarList";
            Text = "CarList";
            FormClosing += CarList_FormClosing;
            Load += CarList_Load;
            RsTableLayoutPanelBase.ResumeLayout(false);
            RsTableLayoutPanelBase.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)FpSpreadList).EndInit();
            RsPanelTop.ResumeLayout(false);
            RsPanelTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private RisControls.RsTableLayoutPanel RsTableLayoutPanelBase;
        private FarPoint.Win.Spread.FpSpread FpSpreadList;
        private RisControls.RsStatusStrip RsStatusStrip1;
        private RisControls.RsMenuStrip RsMenuStrip1;
        private RisControls.RsPanel RsPanelTop;
        private RisControls.RsButton RsButtonUpdate;
        private RisControls.RsCheckBox RsCheckBoxDelete;
        private FarPoint.Win.Spread.SheetView SheetViewList;
    }
}