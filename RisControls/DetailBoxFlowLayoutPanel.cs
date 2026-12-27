/*
 * 2026-12-01
 */
using System.ComponentModel;
using System.Diagnostics;

namespace RisControls {
    public partial class DetailBoxFlowLayoutPanel : FlowLayoutPanel {
        //----------------------------------------------------------------------------------
        //
        // delegate
        //
        //----------------------------------------------------------------------------------
        public event EventHandler DetailBoxFlowLayoutPanel_ContextMenuStripOpened = delegate { };
        public event EventHandler DetailBoxFlowLayoutPanel_ToolStripMenuItemClick = delegate { };
        public event MouseEventHandler DetailBoxFlowLayoutPanel_MouseClick = delegate { };
        public event MouseEventHandler DetailBoxFlowLayoutPanel_MouseDoubleClick = delegate { };
        public event MouseEventHandler DetailBoxFlowLayoutPanel_MouseDown = delegate { };
        public event EventHandler DetailBoxFlowLayoutPanel_MouseEnter = delegate { };
        public event EventHandler DetailBoxFlowLayoutPanel_MouseLeave = delegate { };
        public event MouseEventHandler DetailBoxFlowLayoutPanel_MouseMove = delegate { };
        public event MouseEventHandler DetailBoxFlowLayoutPanel_MouseUp = delegate { };
        public event DragEventHandler DetailBoxFlowLayoutPanel_DragEnter = delegate { };
        public event DragEventHandler DetailBoxFlowLayoutPanel_DragOver = delegate { };
        public event DragEventHandler DetailBoxFlowLayoutPanel_DragDrop = delegate { };
        /*
         * プロパティ
         */
        private int _classificationCode;

        /// <summary>
        /// コンストラクター
        /// </summary>
        public DetailBoxFlowLayoutPanel() {
            /* 
             * ダブルバッファリングを有効にする
             */
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.ResizeRedraw, true);
            /*
             * InitializeContro
             */
            AllowDrop = true;
            BackColor = SystemColors.Control;
            Name = "DetailBoxFlowLayoutPanel";
            /*
             * イベントハンドラを登録する
             * オーバーライドは使わない。SetControlの配下にある各LabelのEventを受け入れるため
             */
            MouseDown += OnMouseDown!;
            MouseClick += OnMouseClick!;
            MouseDoubleClick += OnMouseDoubleClick!;
            MouseEnter += OnMouseEnter!;
            MouseLeave += OnMouseLeave!;
            MouseMove += OnMouseMove!;
            MouseUp += OnMouseUp!;
        }

        //----------------------------------------------------------------------------------
        //
        // Event
        // LabelからEventを受け取る必要があるのでPrivateで設定
        // DrgaEnter, DragOver, DragDropはFlowLayoutPanelから受け取る必要があるのでProtectedで設定
        //
        //----------------------------------------------------------------------------------
        protected override void OnPaint(PaintEventArgs pe) {
            base.OnPaint(pe);
        }

        private void ContextMenuStripOpened(object sender, EventArgs e) {
            DetailBoxFlowLayoutPanel_ContextMenuStripOpened.Invoke(sender, e);
        }

        private void ToolStripMenuItemClick(object sender, EventArgs e) {
            DetailBoxFlowLayoutPanel_ToolStripMenuItemClick.Invoke(sender, e);
        }

        private void OnMouseDown(object sender, MouseEventArgs e) {
            DetailBoxFlowLayoutPanel_MouseDown.Invoke(sender, e);
        }

        private void OnMouseClick(object sender, MouseEventArgs e) {
            DetailBoxFlowLayoutPanel_MouseClick.Invoke(sender, e);
        }

        private void OnMouseDoubleClick(object sender, MouseEventArgs e) {
            DetailBoxFlowLayoutPanel_MouseDoubleClick.Invoke(sender, e);
        }

        private void OnMouseEnter(object sender, EventArgs e) {
            DetailBoxFlowLayoutPanel_MouseEnter.Invoke(sender, e);
        }

        private void OnMouseLeave(object sender, EventArgs e) {
            DetailBoxFlowLayoutPanel_MouseLeave.Invoke(sender, e);
        }

        private void OnMouseMove(object sender, MouseEventArgs e) {
            DetailBoxFlowLayoutPanel_MouseMove.Invoke(sender, e);
        }

        private void OnMouseUp(object sender, MouseEventArgs e) {
            DetailBoxFlowLayoutPanel_MouseUp.Invoke(sender, e);
        }

        protected override void OnDragEnter(DragEventArgs e) {
            DetailBoxFlowLayoutPanel_DragEnter.Invoke(this, e);
        }

        protected override void OnDragOver(DragEventArgs e) {
            DetailBoxFlowLayoutPanel_DragOver.Invoke(this, e);
        }

        protected override void OnDragDrop(DragEventArgs e) {
            DetailBoxFlowLayoutPanel_DragDrop.Invoke(this, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        protected override void OnControlAdded(ControlEventArgs e) {
            base.OnControlAdded(e);

            if(Parent?.Parent is DetailBox detailBox) {
                detailBox.UpdateHeight();
            }
        }

        protected override void OnControlRemoved(ControlEventArgs e) {
            base.OnControlRemoved(e);

            if(Parent?.Parent is DetailBox detailBox) {
                detailBox.UpdateHeight();
            }
        }

        /// <summary>
        /// 種別コード
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public int ClassificationCode {
            get => _classificationCode;
            set => _classificationCode = value;
        }
    }
}
