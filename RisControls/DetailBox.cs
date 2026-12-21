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
         * プロパティ
         */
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
             * プロパティの設定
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
            DetailBoxFlowLayoutPanel1.Controls.Add(control);
        }

        /// <summary>
        /// オーバーロード
        /// Controlを追加する
        /// </summary>
        /// <param name="listControl"></param>
        public void AddControl(List<Control> listControl) {
            foreach(Control control in listControl) {
                DetailBoxFlowLayoutPanel1.Controls.Add(control);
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

        /// <summary>
        /// Label数によってHeightを変更する
        /// </summary>
        public void UpdateHeight() {
            // DetailBoxFlowLayoutPanel1の再描画を行う
            DetailBoxFlowLayoutPanel1.PerformLayout();

            int maxBottom = 0;
            foreach(Control control in DetailBoxFlowLayoutPanel1.Controls) {
                maxBottom = Math.Max(maxBottom, control.Bottom);
            }
            int newHeight = DetailBoxFlowLayoutPanel1.Top + maxBottom + 20;
            if(Height != newHeight) {
                Height = newHeight;
            }
        }

        /// <summary>
        /// DetailBoxFlowLayoutPanelに配置されているControlを取得する
        /// </summary>
        /// <returns>SetLabel/CarLabel/StaffLabel</returns>
        public List<Control> GetControls() {
            List<Control> listControl = new();
            foreach(Control control in DetailBoxFlowLayoutPanel1.Controls) {
                listControl.Add(control);
            }
            return listControl;
        }

        /// <summary>
        /// DetailBoxFlowLayoutPanel1に配置されているControlを全て解放する
        /// </summary>
        public void RemoveAllLabels() {
            // 描画停止
            SendMessage(Handle, WM_SETREDRAW, false, 0);

            try {
                for(int i = DetailBoxFlowLayoutPanel1.Controls.Count - 1; 0 <= i; i--) {
                    DetailBoxFlowLayoutPanel1.Controls[i].Dispose();
                }
            } finally {
                // 描画再開
                SendMessage(Handle, WM_SETREDRAW, true, 0);
                Invalidate();
                Update();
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
                case SetControl dragSetControl:
                    dragSetControl.Controls.Remove(dragControl);
                    dragSetControl.MouseEnterFlag = false;

                    AddControl(dragControl);
                    DetailBoxFlowLayoutPanel1.AttachLabelEvents(dragControl);                       // Eventを作成
                    /*
                     * Dropされた情報を親Controlに渡す
                     */
                    DetailBox_DragDrop.Invoke(this, new CustumDragDropEventArgs(dragSetControl, (DetailBoxFlowLayoutPanel)sender, dragControl, null));
                    break;
                /*
                 * StockBoxからの移動
                 */
                case StockBoxFlowLayoutPanel dragStockBoxFlowLayoutPanel:
                    dragStockBoxFlowLayoutPanel.Controls.Remove(dragControl);
                    dragStockBoxFlowLayoutPanel.Invalidate();

                    AddControl(dragControl);
                    DetailBoxFlowLayoutPanel1.AttachLabelEvents(dragControl);                       // Eventを作成
                    /*
                     * Dropされた情報を親Controlに渡す
                     */
                    DetailBox_DragDrop.Invoke(this, new CustumDragDropEventArgs(dragStockBoxFlowLayoutPanel, (DetailBoxFlowLayoutPanel)sender, dragControl, null));
                    break;
                /*
                 * DetailBoxFlowLayoutPanelからの移動
                 */
                case DetailBoxFlowLayoutPanel dragDetailBoxFlowLayoutPanel:
                    dragDetailBoxFlowLayoutPanel.Controls.Remove(dragControl);
                    dragDetailBoxFlowLayoutPanel.Invalidate();

                    AddControl(dragControl);
                    DetailBoxFlowLayoutPanel1.AttachLabelEvents(dragControl);                       // Eventを作成
                    /*
                     * Dropされた情報を親Controlに渡す
                     */
                    DetailBox_DragDrop.Invoke(this, new CustumDragDropEventArgs(dragDetailBoxFlowLayoutPanel, (DetailBoxFlowLayoutPanel)sender, dragControl, null));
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
                return DetailBoxFlowLayoutPanel1.ClassificationCode;
            }
            set {
                DetailBoxFlowLayoutPanel1.ClassificationCode = value;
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
