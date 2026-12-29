namespace VehicleDispatch {
    partial class Memo {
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
            RsTextBoxMemo = new RisControls.RsTextBox();
            RsPanelButtom = new RisControls.RsPanel();
            RsButtonClear = new RisControls.RsButton();
            RsButtonTimeStamp = new RisControls.RsButton();
            RsPanelTop = new RisControls.RsPanel();
            RsButtonUpdate = new RisControls.RsButton();
            RsTableLayoutPanelBase.SuspendLayout();
            RsPanelButtom.SuspendLayout();
            RsPanelTop.SuspendLayout();
            SuspendLayout();
            // 
            // RsTableLayoutPanelBase
            // 
            RsTableLayoutPanelBase.ColumnCount = 1;
            RsTableLayoutPanelBase.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            RsTableLayoutPanelBase.Controls.Add(RsTextBoxMemo, 0, 1);
            RsTableLayoutPanelBase.Controls.Add(RsPanelButtom, 0, 2);
            RsTableLayoutPanelBase.Controls.Add(RsPanelTop, 0, 0);
            RsTableLayoutPanelBase.Dock = DockStyle.Fill;
            RsTableLayoutPanelBase.Location = new Point(0, 0);
            RsTableLayoutPanelBase.Name = "RsTableLayoutPanelBase";
            RsTableLayoutPanelBase.RowCount = 3;
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            RsTableLayoutPanelBase.Size = new Size(498, 182);
            RsTableLayoutPanelBase.TabIndex = 0;
            // 
            // RsTextBoxMemo
            // 
            RsTextBoxMemo.BorderStyle = BorderStyle.FixedSingle;
            RsTextBoxMemo.Dock = DockStyle.Fill;
            RsTextBoxMemo.Font = new Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            RsTextBoxMemo.ImeMode = ImeMode.Hiragana;
            RsTextBoxMemo.Location = new Point(3, 37);
            RsTextBoxMemo.Multiline = true;
            RsTextBoxMemo.Name = "RsTextBoxMemo";
            RsTextBoxMemo.Size = new Size(492, 104);
            RsTextBoxMemo.TabIndex = 1;
            RsTextBoxMemo.Text = "東京都足立区西伊興１－６－２８";
            // 
            // RsPanelButtom
            // 
            RsPanelButtom.Controls.Add(RsButtonClear);
            RsPanelButtom.Controls.Add(RsButtonTimeStamp);
            RsPanelButtom.Dock = DockStyle.Fill;
            RsPanelButtom.Location = new Point(3, 147);
            RsPanelButtom.Name = "RsPanelButtom";
            RsPanelButtom.Size = new Size(492, 32);
            RsPanelButtom.TabIndex = 2;
            // 
            // RsButtonClear
            // 
            RsButtonClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            RsButtonClear.Font = new Font("Yu Gothic UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 128);
            RsButtonClear.Location = new Point(392, 4);
            RsButtonClear.Name = "RsButtonClear";
            RsButtonClear.Size = new Size(76, 24);
            RsButtonClear.TabIndex = 1;
            RsButtonClear.Text = "Clear";
            RsButtonClear.UseVisualStyleBackColor = true;
            RsButtonClear.Click += Button_Click;
            // 
            // RsButtonTimeStamp
            // 
            RsButtonTimeStamp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            RsButtonTimeStamp.Font = new Font("Yu Gothic UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 128);
            RsButtonTimeStamp.Location = new Point(20, 4);
            RsButtonTimeStamp.Name = "RsButtonTimeStamp";
            RsButtonTimeStamp.Size = new Size(108, 24);
            RsButtonTimeStamp.TabIndex = 0;
            RsButtonTimeStamp.Text = "タイムスタンプ";
            RsButtonTimeStamp.UseVisualStyleBackColor = true;
            RsButtonTimeStamp.Click += Button_Click;
            // 
            // RsPanelTop
            // 
            RsPanelTop.Controls.Add(RsButtonUpdate);
            RsPanelTop.Dock = DockStyle.Fill;
            RsPanelTop.Location = new Point(3, 3);
            RsPanelTop.Name = "RsPanelTop";
            RsPanelTop.Size = new Size(492, 28);
            RsPanelTop.TabIndex = 0;
            // 
            // RsButtonUpdate
            // 
            RsButtonUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            RsButtonUpdate.Font = new Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            RsButtonUpdate.Location = new Point(316, 0);
            RsButtonUpdate.Name = "RsButtonUpdate";
            RsButtonUpdate.Size = new Size(152, 28);
            RsButtonUpdate.TabIndex = 0;
            RsButtonUpdate.Text = "更　新";
            RsButtonUpdate.UseVisualStyleBackColor = true;
            RsButtonUpdate.Click += Button_Click;
            // 
            // Memo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(498, 182);
            Controls.Add(RsTableLayoutPanelBase);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Memo";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Memo";
            FormClosing += Memo_FormClosing;
            Shown += Memo_Shown;
            RsTableLayoutPanelBase.ResumeLayout(false);
            RsTableLayoutPanelBase.PerformLayout();
            RsPanelButtom.ResumeLayout(false);
            RsPanelTop.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private RisControls.RsTableLayoutPanel RsTableLayoutPanelBase;
        private RisControls.RsTextBox RsTextBoxMemo;
        private RisControls.RsPanel RsPanelTop;
        private RisControls.RsButton RsButtonUpdate;
        private RisControls.RsPanel RsPanelButtom;
        private RisControls.RsButton RsButtonTimeStamp;
        private RisControls.RsButton RsButtonClear;
    }
}