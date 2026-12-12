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
            DetailBoxFlowLayoutPanel1 = new DetailBoxFlowLayoutPanel();
            SuspendLayout();
            // 
            // LabelName
            // 
            LabelName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            LabelName.BackColor = SystemColors.Control;
            LabelName.Font = new Font("Yu Gothic UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            LabelName.Location = new Point(2, 2);
            LabelName.Margin = new Padding(0);
            LabelName.Name = "LabelName";
            LabelName.Size = new Size(530, 20);
            LabelName.TabIndex = 0;
            LabelName.Text = "label1";
            LabelName.TextAlign = ContentAlignment.MiddleLeft;
            LabelName.MouseEnter += OnMouseEnter;
            LabelName.MouseLeave += OnMouseLeave;
            // 
            // DetailBoxFlowLayoutPanel1
            // 
            DetailBoxFlowLayoutPanel1.AllowDrop = true;
            DetailBoxFlowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            DetailBoxFlowLayoutPanel1.BackColor = Color.White;
            DetailBoxFlowLayoutPanel1.BorderStyle = BorderStyle.Fixed3D;
            DetailBoxFlowLayoutPanel1.Location = new Point(2, 28);
            DetailBoxFlowLayoutPanel1.Name = "DetailBoxFlowLayoutPanel1";
            DetailBoxFlowLayoutPanel1.Padding = new Padding(5);
            DetailBoxFlowLayoutPanel1.Size = new Size(528, 124);
            DetailBoxFlowLayoutPanel1.TabIndex = 1;
            DetailBoxFlowLayoutPanel1.DetailBoxFlowLayoutPanel_MouseClick += OnMouseClick;
            DetailBoxFlowLayoutPanel1.DetailBoxFlowLayoutPanel_MouseDoubleClick += OnMouseDoubleClick;
            DetailBoxFlowLayoutPanel1.DetailBoxFlowLayoutPanel_MouseDown += OnMouseDown;
            DetailBoxFlowLayoutPanel1.DetailBoxFlowLayoutPanel_MouseEnter += OnMouseEnter;
            DetailBoxFlowLayoutPanel1.DetailBoxFlowLayoutPanel_MouseLeave += OnMouseLeave;
            DetailBoxFlowLayoutPanel1.DetailBoxFlowLayoutPanel_MouseMove += OnMouseMove;
            DetailBoxFlowLayoutPanel1.DetailBoxFlowLayoutPanel_MouseUp += OnMouseUp;
            DetailBoxFlowLayoutPanel1.DetailBoxFlowLayoutPanel_DragEnter += OnDragEnter;
            DetailBoxFlowLayoutPanel1.DetailBoxFlowLayoutPanel_DragOver += OnDragOver;
            DetailBoxFlowLayoutPanel1.DetailBoxFlowLayoutPanel_DragDrop += OnDragDrop;
            // 
            // DetailBox
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(DetailBoxFlowLayoutPanel1);
            Controls.Add(LabelName);
            Margin = new Padding(0);
            Name = "DetailBox";
            Size = new Size(536, 156);
            MouseEnter += OnMouseEnter;
            MouseLeave += OnMouseLeave;
            ResumeLayout(false);
        }

        #endregion

        private Label LabelName;
        private DetailBoxFlowLayoutPanel DetailBoxFlowLayoutPanel1;
    }
}
