namespace StockBoxs {
    partial class StockBox {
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
            RsMenuStrip1 = new RisControls.RsMenuStrip();
            RsStatusStrip1 = new RisControls.RsStatusStrip();
            RsPanel1 = new RisControls.RsPanel();
            RsButtonDispatch = new RisControls.RsButton();
            RsButtonShortTime = new RisControls.RsButton();
            RsButtonLongTime = new RisControls.RsButton();
            RsButtonPartTime = new RisControls.RsButton();
            RsButtonFullTime = new RisControls.RsButton();
            RsButtonCar = new RisControls.RsButton();
            RsButtonSet = new RisControls.RsButton();
            RsTableLayoutPanelBase.SuspendLayout();
            RsPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // RsTableLayoutPanelBase
            // 
            RsTableLayoutPanelBase.ColumnCount = 1;
            RsTableLayoutPanelBase.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            RsTableLayoutPanelBase.Controls.Add(RsMenuStrip1, 0, 0);
            RsTableLayoutPanelBase.Controls.Add(RsStatusStrip1, 0, 3);
            RsTableLayoutPanelBase.Controls.Add(RsPanel1, 0, 1);
            RsTableLayoutPanelBase.Dock = DockStyle.Fill;
            RsTableLayoutPanelBase.Location = new Point(0, 0);
            RsTableLayoutPanelBase.Name = "RsTableLayoutPanelBase";
            RsTableLayoutPanelBase.RowCount = 4;
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            RsTableLayoutPanelBase.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            RsTableLayoutPanelBase.Size = new Size(700, 561);
            RsTableLayoutPanelBase.TabIndex = 0;
            // 
            // RsMenuStrip1
            // 
            RsMenuStrip1.Location = new Point(0, 0);
            RsMenuStrip1.Name = "RsMenuStrip1";
            RsMenuStrip1.Size = new Size(700, 24);
            RsMenuStrip1.TabIndex = 0;
            RsMenuStrip1.Text = "rsMenuStrip1";
            // 
            // RsStatusStrip1
            // 
            RsStatusStrip1.Location = new Point(0, 539);
            RsStatusStrip1.Name = "RsStatusStrip1";
            RsStatusStrip1.Size = new Size(700, 22);
            RsStatusStrip1.TabIndex = 1;
            RsStatusStrip1.Text = "rsStatusStrip1";
            // 
            // RsPanel1
            // 
            RsPanel1.Controls.Add(RsButtonDispatch);
            RsPanel1.Controls.Add(RsButtonShortTime);
            RsPanel1.Controls.Add(RsButtonLongTime);
            RsPanel1.Controls.Add(RsButtonPartTime);
            RsPanel1.Controls.Add(RsButtonFullTime);
            RsPanel1.Controls.Add(RsButtonCar);
            RsPanel1.Controls.Add(RsButtonSet);
            RsPanel1.Dock = DockStyle.Fill;
            RsPanel1.Location = new Point(3, 27);
            RsPanel1.Name = "RsPanel1";
            RsPanel1.Size = new Size(694, 42);
            RsPanel1.TabIndex = 2;
            // 
            // RsButtonDispatch
            // 
            RsButtonDispatch.Location = new Point(588, 4);
            RsButtonDispatch.Name = "RsButtonDispatch";
            RsButtonDispatch.Size = new Size(92, 32);
            RsButtonDispatch.TabIndex = 6;
            RsButtonDispatch.Text = "派遣";
            RsButtonDispatch.UseVisualStyleBackColor = true;
            RsButtonDispatch.Click += RsButton_Click;
            // 
            // RsButtonShortTime
            // 
            RsButtonShortTime.Location = new Point(492, 4);
            RsButtonShortTime.Name = "RsButtonShortTime";
            RsButtonShortTime.Size = new Size(92, 32);
            RsButtonShortTime.TabIndex = 5;
            RsButtonShortTime.Text = "労供(短期)";
            RsButtonShortTime.UseVisualStyleBackColor = true;
            RsButtonShortTime.Click += RsButton_Click;
            // 
            // RsButtonLongTime
            // 
            RsButtonLongTime.Location = new Point(396, 4);
            RsButtonLongTime.Name = "RsButtonLongTime";
            RsButtonLongTime.Size = new Size(92, 32);
            RsButtonLongTime.TabIndex = 4;
            RsButtonLongTime.Text = "労供(長期)";
            RsButtonLongTime.UseVisualStyleBackColor = true;
            RsButtonLongTime.Click += RsButton_Click;
            // 
            // RsButtonPartTime
            // 
            RsButtonPartTime.Location = new Point(300, 4);
            RsButtonPartTime.Name = "RsButtonPartTime";
            RsButtonPartTime.Size = new Size(92, 32);
            RsButtonPartTime.TabIndex = 3;
            RsButtonPartTime.Text = "アルバイト";
            RsButtonPartTime.UseVisualStyleBackColor = true;
            RsButtonPartTime.Click += RsButton_Click;
            // 
            // RsButtonFullTime
            // 
            RsButtonFullTime.Location = new Point(204, 4);
            RsButtonFullTime.Name = "RsButtonFullTime";
            RsButtonFullTime.Size = new Size(92, 32);
            RsButtonFullTime.TabIndex = 2;
            RsButtonFullTime.Text = "社員等";
            RsButtonFullTime.UseVisualStyleBackColor = true;
            RsButtonFullTime.Click += RsButton_Click;
            // 
            // RsButtonCar
            // 
            RsButtonCar.Location = new Point(108, 4);
            RsButtonCar.Name = "RsButtonCar";
            RsButtonCar.Size = new Size(92, 32);
            RsButtonCar.TabIndex = 1;
            RsButtonCar.Text = "車両";
            RsButtonCar.UseVisualStyleBackColor = true;
            RsButtonCar.Click += RsButton_Click;
            // 
            // RsButtonSet
            // 
            RsButtonSet.Location = new Point(12, 4);
            RsButtonSet.Name = "RsButtonSet";
            RsButtonSet.Size = new Size(92, 32);
            RsButtonSet.TabIndex = 0;
            RsButtonSet.Text = "配車先";
            RsButtonSet.UseVisualStyleBackColor = true;
            RsButtonSet.Click += RsButton_Click;
            // 
            // StockBox
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 561);
            Controls.Add(RsTableLayoutPanelBase);
            MainMenuStrip = RsMenuStrip1;
            MaximizeBox = false;
            MinimumSize = new Size(716, 600);
            Name = "StockBox";
            Text = "StockBoxs";
            FormClosing += StockBox_FormClosing;
            RsTableLayoutPanelBase.ResumeLayout(false);
            RsTableLayoutPanelBase.PerformLayout();
            RsPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private RisControls.RsTableLayoutPanel RsTableLayoutPanelBase;
        private RisControls.RsMenuStrip RsMenuStrip1;
        private RisControls.RsStatusStrip RsStatusStrip1;
        private RisControls.RsPanel RsPanel1;
        private RisControls.RsButton RsButtonDispatch;
        private RisControls.RsButton RsButtonShortTime;
        private RisControls.RsButton RsButtonLongTime;
        private RisControls.RsButton RsButtonPartTime;
        private RisControls.RsButton RsButtonFullTime;
        private RisControls.RsButton RsButtonCar;
        private RisControls.RsButton RsButtonSet;
    }
}
