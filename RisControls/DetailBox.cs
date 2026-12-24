/*
 * 2026-11-29
 */
using System.ComponentModel;

using Common;

namespace RisControls {
    public partial class DetailBox : UserControl {
        //----------------------------------------------------------------------------------
        //
        // delegate
        //
        //----------------------------------------------------------------------------------
        public event EventHandler DetailBox_ContextMenuStripOpened = delegate { };
        public event EventHandler DetailBox_ToolStripMenuItemClick = delegate { };
        public event MouseEventHandler DetailBox_MouseClick = delegate { };
        public event MouseEventHandler DetailBox_MouseDoubleClick = delegate { };
        public event MouseEventHandler DetailBox_MouseDown = delegate { };
        public event EventHandler DetailBox_MouseEnter = delegate { };
        public event EventHandler DetailBox_MouseLeave = delegate { };
        public event MouseEventHandler DetailBox_MouseMove = delegate { };
        public event MouseEventHandler DetailBox_MouseUp = delegate { };
        public event DragEventHandler DetailBox_DragEnter = delegate { };
        public event DragEventHandler DetailBox_DragOver = delegate { };
        public event EventHandler<CustumDragDropEventArgs> DetailBox_DragDrop = delegate { };
        //----------------------------------------------------------------------------------
        //
        // 指定された FlowLayoutPanel 内の全コントロールを安全に削除するメソッド。
        //【重要ポイント】
        // 1. Controls.Clear() ではコントロールのハンドルが破棄されず、メモリリークの原因になる。
        //    → 必ず Dispose() を明示的に呼び出す必要がある。
        // 
        // 2. FlowLayoutPanel はコントロール削除のたびにレイアウト再計算・再描画が走るため、
        //    大量のコントロールを削除すると画面が激しくちらつく。
        //    → SuspendLayout() と WM_SETREDRAW で描画を一時停止し、最後にまとめて再描画する。
        // 
        // 3. コントロールは「後ろから」Dispose することが重要。
        //    → インデックスがずれず、安全に削除できる。
        //----------------------------------------------------------------------------------
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, bool wParam, int lParam);
        private const int WM_SETREDRAW = 0x000B;
        /*
         * アクセサー
         */
        private DetailBoxFlowLayoutPanel _detailBoxFlowLayoutPanel;
        private bool _mouseEnterFlag = false;           // マウスがSetControl上にあるかどうかのフラグ
        private string _detailBoxName;

        /// <summary>
        /// コンストラクター
        /// </summary>
        /// <param name="code"></param>
        /// <param name="labelName"></param>
        public DetailBox(int code, string labelName) {
            /* 
             * ダブルバッファリングを有効にする
             */
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            /*
             * InitializeControl
             */
            InitializeComponent();
            /*
             * DetailBoxBaseのプロパティをセットする
             */
            AllowDrop = true;
            Dock = DockStyle.None;
            Margin = new Padding(0);
            Name = "DetailBox";
            Padding = new Padding(0);
            /*
             * イベントハンドラを登録する
             */
            MouseEnter += OnMouseEnter!;
            MouseLeave += OnMouseLeave!;
            /*
             * DetailBoxFlowLayoutPanelを新規で配置する
             */
            _detailBoxFlowLayoutPanel = new();
            _detailBoxFlowLayoutPanel.DetailBoxFlowLayoutPanel_ContextMenuStripOpened += ContextMenuStripOpened;
            _detailBoxFlowLayoutPanel.DetailBoxFlowLayoutPanel_ToolStripMenuItemClick += ToolStripMenuItemClick;
            _detailBoxFlowLayoutPanel.DetailBoxFlowLayoutPanel_MouseDown += OnMouseDown;
            _detailBoxFlowLayoutPanel.DetailBoxFlowLayoutPanel_MouseClick += OnMouseClick;
            _detailBoxFlowLayoutPanel.DetailBoxFlowLayoutPanel_MouseDoubleClick += OnMouseDoubleClick;
            _detailBoxFlowLayoutPanel.DetailBoxFlowLayoutPanel_MouseEnter += OnMouseEnter;
            _detailBoxFlowLayoutPanel.DetailBoxFlowLayoutPanel_MouseLeave += OnMouseLeave;
            _detailBoxFlowLayoutPanel.DetailBoxFlowLayoutPanel_MouseMove += OnMouseMove;
            _detailBoxFlowLayoutPanel.DetailBoxFlowLayoutPanel_MouseUp += OnMouseUp;
            _detailBoxFlowLayoutPanel.DetailBoxFlowLayoutPanel_DragEnter += OnDragEnter;
            _detailBoxFlowLayoutPanel.DetailBoxFlowLayoutPanel_DragOver += OnDragOver;
            _detailBoxFlowLayoutPanel.DetailBoxFlowLayoutPanel_DragDrop += OnDragDrop;

            _detailBoxFlowLayoutPanel.BackColor = Color.White;
            _detailBoxFlowLayoutPanel.BorderStyle = BorderStyle.Fixed3D;
            _detailBoxFlowLayoutPanel.Dock = DockStyle.Fill;
            /*
             * TableLayoutPanelの行の高さを設定する
             * 0行目：ヘッダー（固定30px）
             * 1行目：Label配置領域（UpdateHeightで変更）
             */
            TableLayoutPanelBase.RowStyles[0] = new RowStyle(SizeType.Absolute, 30F);
            TableLayoutPanelBase.RowStyles[1] = new RowStyle(SizeType.Absolute, 30F);

            TableLayoutPanelBase.Controls.Add(_detailBoxFlowLayoutPanel, 0, 1);
            /*
             * アクセサー
             */
            ClassificationCode = code;
            DetailBoxName = labelName;
        }

        /// <summary>
        /// オーバーロード
        /// Controlを追加する
        /// </summary>
        /// <param name="control"></param>
        public void AddControl(Control control) {
            DetailBoxFlowLayoutPanel.Controls.Add(control);
        }

        /// <summary>
        /// オーバーロード
        /// Controlを追加する
        /// </summary>
        /// <param name="listControl"></param>
        public void AddControl(List<Control> listControl) {
            foreach(Control control in listControl) {
                DetailBoxFlowLayoutPanel.Controls.Add(control);
            }
        }

        /// <summary>
        /// DragされているLabelControlを取得する
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        private Control? GetDragControl(DragEventArgs e) {
            return e.Data?.GetData(typeof(SetLabel)) as Control
                ?? e.Data?.GetData(typeof(CarLabel)) as Control
                ?? e.Data?.GetData(typeof(StaffLabel)) as Control;
        }

        /*
 * 高さ変更処理の再帰呼び出しを防止する
 */
        private bool _updateHeightFlag = false;

        /// <summary>
        /// Labelの折り返し後の配置位置からDetailBoxの高さを再計算する
        /// </summary>
        public void UpdateHeight() {
            /*
             * 高さ変更処理が再帰的に呼び出されることを防止する
             */
            if(_updateHeightFlag)
                return;

            _updateHeightFlag = true;

            try {
                /*
                 * Labelの配置を確定させる
                 */
                DetailBoxFlowLayoutPanel.PerformLayout();

                /*
                 * Drop用の最低高さ
                 */
                const int minimumDropHeight = 30;

                /*
                 * Labelの下余白
                 */
                const int bottomMargin = 5;

                /*
                 * 折り返し後のLabelの最下部を取得する
                 */
                int maxBottom = 0;

                foreach(Control control in DetailBoxFlowLayoutPanel.Controls) {
                    if(control.Visible) {
                        maxBottom = Math.Max(maxBottom, control.Bottom);
                    }
                }

                /*
                 * Label配置領域に必要な高さを計算する
                 */
                int contentHeight = Math.Max(
                    minimumDropHeight,
                    maxBottom + bottomMargin
                );

                /*
                 * ヘッダー行の高さ
                 */
                const int headerHeight = 30;

                /*
                 * TableLayoutPanelのレイアウトを一時停止する
                 */
                TableLayoutPanelBase.SuspendLayout();

                try {
                    /*
                     * Label配置行の高さを更新する
                     */
                    RowStyle contentRow = TableLayoutPanelBase.RowStyles[1];

                    if(contentRow.SizeType != SizeType.Absolute ||
                       contentRow.Height != contentHeight) {
                        contentRow.SizeType = SizeType.Absolute;
                        contentRow.Height = contentHeight;
                    }

                    /*
                     * DetailBox全体の高さを更新する
                     */
                    int newHeight = headerHeight
                                  + contentHeight
                                  + Padding.Vertical;

                    if(Height != newHeight) {
                        Height = newHeight;
                    }
                } finally {
                    /*
                     * TableLayoutPanelのレイアウトを再開する
                     */
                    TableLayoutPanelBase.ResumeLayout(true);
                }

                /*
                 * DetailBox全体のレイアウトを更新する
                 */
                PerformLayout();

            } finally {
                _updateHeightFlag = false;
            }
        }

        /// <summary>
        /// DetailBoxFlowLayoutPanelに配置されているControlを取得する
        /// </summary>
        /// <returns>SetLabel/CarLabel/StaffLabel</returns>
        public List<Control> GetControls() {
            List<Control> listControl = new();
            foreach(Control control in DetailBoxFlowLayoutPanel.Controls) {
                listControl.Add(control);
            }
            return listControl;
        }

        /// <summary>
        /// DetailBoxFlowLayoutPanelに配置されているControlを全て解放する
        /// </summary>
        public void RemoveAllLabels() {
            // 描画停止
            SendMessage(Handle, WM_SETREDRAW, false, 0);

            try {
                for(int i = DetailBoxFlowLayoutPanel.Controls.Count - 1; 0 <= i; i--) {
                    DetailBoxFlowLayoutPanel.Controls[i].Dispose();
                }
            } finally {
                // 描画再開
                SendMessage(Handle, WM_SETREDRAW, true, 0);
                //Invalidate();
                //Update();
                Refresh();
            }
        }

        //----------------------------------------------------------------------------------
        //
        // Event
        //
        //----------------------------------------------------------------------------------
        protected override void OnPaint(PaintEventArgs pe) {
            base.OnPaint(pe);
            /*
             * H_SetControlの外枠を描画する
             */
            if(MouseEnterFlag) {
                using Pen pen = new(Color.Gray, 2);
                pe.Graphics.DrawRectangle(pen, 1, 1, Width - 2, Height - 2);
            }
        }

        private void ContextMenuStripOpened(object sender, EventArgs e) {
            DetailBox_ContextMenuStripOpened.Invoke(sender, e);
        }

        private void ToolStripMenuItemClick(object sender, EventArgs e) {
            DetailBox_ToolStripMenuItemClick.Invoke(sender, e);
        }

        private void OnMouseDown(object sender, MouseEventArgs e) {
            DetailBox_MouseDown.Invoke(sender, e);
        }

        private void OnMouseClick(object sender, MouseEventArgs e) {
            DetailBox_MouseClick.Invoke(sender, e);
        }

        private void OnMouseDoubleClick(object sender, MouseEventArgs e) {
            DetailBox_MouseDoubleClick.Invoke(sender, e);
        }

        private void OnMouseEnter(object sender, EventArgs e) {
            // LabelNameの文字色を赤に変更する
            LabelName.ForeColor = Color.Red;
            // マウスがSetControl上にあることを示すフラグを立てる
            MouseEnterFlag = true;
            // コントロールの再描画を要求する
            Invalidate();

            DetailBox_MouseEnter.Invoke(sender, e);
        }

        private void OnMouseLeave(object sender, EventArgs e) {
            // LabelNameの文字色を元に戻す
            LabelName.ForeColor = SystemColors.ControlText;
            // マウスがSetControl上から離れたことを示すフラグを下ろす
            MouseEnterFlag = false;
            // コントロールの再描画を要求する
            Invalidate();

            DetailBox_MouseLeave.Invoke(sender, e);
        }

        private void OnMouseMove(object sender, MouseEventArgs e) {
            DetailBox_MouseMove.Invoke(sender, e);
        }

        private void OnMouseUp(object sender, MouseEventArgs e) {
            DetailBox_MouseUp.Invoke(sender, e);
        }

        private void OnDragEnter(object? sender, DragEventArgs e) {
            Control? dragControl = GetDragControl(e);
            if(e.Data?.GetDataPresent(typeof(SetLabel)) == true || e.Data?.GetDataPresent(typeof(CarLabel)) == true || e.Data?.GetDataPresent(typeof(StaffLabel)) == true) {
                e.Effect = DragDropEffects.Move;
            } else {
                e.Effect = DragDropEffects.None;
            }

            DetailBox_DragEnter.Invoke(sender, e);
        }

        private void OnDragOver(object? sender, DragEventArgs e) {
            DetailBox_DragOver.Invoke(sender, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnDragDrop(object sender, DragEventArgs e) {
            Control? dragControl = GetDragControl(e);
            switch(dragControl!.Parent) {
                /*
                 * SetControlからの移動
                 */
                case SetControl setControl:
                    DetailBox_DragDrop.Invoke(this, new CustumDragDropEventArgs(setControl, (DetailBoxFlowLayoutPanel)sender, dragControl, null));
                    break;
                /*
                 * StockBoxからの移動
                 */
                case StockBoxFlowLayoutPanel stockBoxFlowLayoutPanel:
                    DetailBox_DragDrop.Invoke(this, new CustumDragDropEventArgs(stockBoxFlowLayoutPanel, (DetailBoxFlowLayoutPanel)sender, dragControl, null));
                    break;
                /*
                 * DetailBoxFlowLayoutPanelからの移動
                 */
                case DetailBoxFlowLayoutPanel detailBoxFlowLayoutPanel:
                    DetailBox_DragDrop.Invoke(this, new CustumDragDropEventArgs(detailBoxFlowLayoutPanel, (DetailBoxFlowLayoutPanel)sender, dragControl, null));
                    break;

                default:
                    MessageBox.Show("dragControl.Parent が登録されていない。");
                    break;
            }
        }

        /// <summary>
        /// DetailBoxのサイズ変更
        /// </summary>
        /// <param name="e"></param>
        protected override void OnSizeChanged(EventArgs e) {
            base.OnSizeChanged(e);
        }
        //----------------------------------------------------------------------------------
        //
        // アクセサー
        //
        //----------------------------------------------------------------------------------

        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public DetailBoxFlowLayoutPanel DetailBoxFlowLayoutPanel {
            get => _detailBoxFlowLayoutPanel;
            set => _detailBoxFlowLayoutPanel = value;
        }
        /// <summary>
        /// 
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public bool MouseEnterFlag {
            get => _mouseEnterFlag;
            set {
                _mouseEnterFlag = value;
                Invalidate();                                                           // 再描画
            }
        }
        /// <summary>
        /// 種別コード
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public int ClassificationCode {
            get {
                return DetailBoxFlowLayoutPanel.ClassificationCode;
            }
            set {
                DetailBoxFlowLayoutPanel.ClassificationCode = value;
            }
        }
        /// <summary>
        /// 表示名
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public string DetailBoxName {
            get {
                return LabelName.Text;
            }
            set {
                LabelName.Text = value;
            }
        }
    }
}
