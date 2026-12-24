namespace RisControls {
    partial class DetailBox {
        /// <summary> 
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing) {
            if(disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region コンポーネント デザイナーで生成されたコード

        /// <summary> 
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を 
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent() {
            LabelName = new Label();
            TableLayoutPanelBase = new TableLayoutPanel();
            TableLayoutPanelBase.SuspendLayout();
            SuspendLayout();
            // 
            // LabelName
            // 
            LabelName.AutoSize = true;
            LabelName.BackColor = SystemColors.Control;
            LabelName.Dock = DockStyle.Fill;
            LabelName.Font = new Font("Yu Gothic UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            LabelName.Location = new Point(3, 0);
            LabelName.Name = "LabelName";
            LabelName.Size = new Size(342, 30);
            LabelName.TabIndex = 0;
            LabelName.Text = "label1";
            LabelName.TextAlign = ContentAlignment.MiddleLeft;
            LabelName.MouseEnter += OnMouseEnter;
            LabelName.MouseLeave += OnMouseLeave;
            // 
            // TableLayoutPanelBase
            // 
            TableLayoutPanelBase.ColumnCount = 1;
            TableLayoutPanelBase.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            TableLayoutPanelBase.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            TableLayoutPanelBase.Controls.Add(LabelName, 0, 0);
            TableLayoutPanelBase.Dock = DockStyle.Fill;
            TableLayoutPanelBase.Location = new Point(0, 0);
            TableLayoutPanelBase.Name = "TableLayoutPanelBase";
            TableLayoutPanelBase.RowCount = 2;
            TableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            TableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            TableLayoutPanelBase.Size = new Size(348, 262);
            TableLayoutPanelBase.TabIndex = 2;
            // 
            // DetailBox
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(TableLayoutPanelBase);
            Margin = new Padding(0);
            Name = "DetailBox";
            Size = new Size(348, 262);
            MouseEnter += OnMouseEnter;
            MouseLeave += OnMouseLeave;
            TableLayoutPanelBase.ResumeLayout(false);
            TableLayoutPanelBase.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label LabelName;
        private DetailBoxFlowLayoutPanel DetailBoxFlowLayoutPanel1;
        private TableLayoutPanel TableLayoutPanelBase;
    }
}
