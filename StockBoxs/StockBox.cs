/*
 * 2026-11-25
 */
using Common;

using Entity;

using RisControls;

namespace StockBoxs {
    public partial class StockBox : Form {
        //----------------------------------------------------------------------------------
        //
        // delegate
        //
        //----------------------------------------------------------------------------------
        public event EventHandler StockBox_ContextMenuStripOpened = delegate { };
        public event EventHandler StockBox_ToolStripMenuItemClick = delegate { };
        public event EventHandler StockBox_MouseEnter = delegate { };
        public event EventHandler StockBox_MouseLeave = delegate { };
        public event MouseEventHandler StockBox_MouseClick = delegate { };
        public event MouseEventHandler StockBox_MouseDoubleClick = delegate { };
        public event MouseEventHandler StockBox_MouseDown = delegate { };
        public event MouseEventHandler StockBox_MouseMove = delegate { };
        public event MouseEventHandler StockBox_MouseUp = delegate { };
        public event DragEventHandler StockBox_DragEnter = delegate { };
        public event DragEventHandler StockBox_DragOver = delegate { };
        public event EventHandler<CustumDragDropEventArgs> StockBox_DragDrop = delegate { };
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
         * 参照
         */
        private Board _board;
        private DetailBoxBase _detailBoxBase;
        private StockBoxFlowLayoutPanel _stockBoxFlowLayoutPanel;
        private List<SetMaster> _listSetMaster;
        private List<CarMaster> _listCarMaster;
        private List<StaffMaster> _listStaffMaster;
        /*
         * スクロール周りの変数
         */
        private Point _oldMousePoint;
        private Point _oldAutoScrollPosition;

        /// <summary>
        /// コンストラクター
        /// 引数はVehicleDispatchBoardで使用している同一の参照を使う
        /// </summary>
        /// <param name="board"></param>
        /// <param name="detailBoxBase"></param>
        /// <param name="listSetMaster"></param>
        /// <param name="listCarMaster"></param>
        /// <param name="listStaffMaster"></param>
        public StockBox(Board board, DetailBoxBase detailBoxBase, List<SetMaster> listSetMaster, List<CarMaster> listCarMaster, List<StaffMaster> listStaffMaster) {
            /*
             * ここらへんで退職者と廃車を除外するべきかな・・・・
             * StockBoxには廃車済や退職者を表示する必要はない
             */
            _board = board;
            _detailBoxBase = detailBoxBase;
            _listSetMaster = listSetMaster.ToList();
            _listCarMaster = listCarMaster.Where(x => x.DeleteFlag == false).ToList();                  // 削除済を除外する
            _listStaffMaster = listStaffMaster.Where(x => x.RetirementFlag == false).ToList();          // 退職者を除外する
            /*
             * InitializeControls
             */
            InitializeComponent();
            /*
             * Form
             */
            Opacity = 0.9;
            /*
             * MenuStrip
             */
            List<string> listString = new() {"ToolStripMenuItemFile",                                   // ファイル
                                             "ToolStripMenuItemExit",                                   // 修了
                                             "ToolStripMenuItemHelp"};                                  // ヘルプ
            RsMenuStrip1.ChangeEnable(listString);
            RsMenuStrip1.Event_RsMenuStrip_ToolStripMenuItemClick += ToolStripMenuItemClick!;
            /*
             * StockBoxPanelBase
             */
            _stockBoxFlowLayoutPanel = new();
            _stockBoxFlowLayoutPanel.StockBoxPanel_ContextMenuStripOpened += ContextMenuStripOpened!;
            _stockBoxFlowLayoutPanel.StockBoxPanel_ToolStripMenuItemClick += ToolStripMenuItemClick!;
            _stockBoxFlowLayoutPanel.StockBoxPanel_MouseDown += OnMouseDown!;
            _stockBoxFlowLayoutPanel.StockBoxPanel_MouseClick += OnMouseClick!;
            _stockBoxFlowLayoutPanel.StockBoxPanel_MouseDoubleClick += OnMouseDoubleClick!;
            _stockBoxFlowLayoutPanel.StockBoxPanel_MouseEnter += OnMouseEnter!;
            _stockBoxFlowLayoutPanel.StockBoxPanel_MouseLeave += OnMouseLeave!;
            _stockBoxFlowLayoutPanel.StockBoxPanel_MouseMove += OnMouseMove!;
            _stockBoxFlowLayoutPanel.StockBoxPanel_MouseUp += OnMouseUp!;
            _stockBoxFlowLayoutPanel.StockBoxPanel_OnDragEnter += OnDragEnter!;
            _stockBoxFlowLayoutPanel.StockBoxPanel_OnDragOver += OnDragOver!;
            _stockBoxFlowLayoutPanel.StockBoxPanel_OnDragDrop += OnDragDrop!;
            RsTableLayoutPanelBase.Controls.Add(_stockBoxFlowLayoutPanel, 0, 2);

            RsStatusStrip1.SetDetailText("InitializeSuccess");
        }

        /// <summary>
        /// Controlを削除
        /// </summary>
        /// <param name="stockBoxFlowLayoutPanel">StockBoxFlowLayoutPanel</param>
        public void RemoveControls(StockBoxFlowLayoutPanel stockBoxFlowLayoutPanel) {

            SendMessage(stockBoxFlowLayoutPanel.Handle, WM_SETREDRAW, false, 0);                        // 描画停止

            try {
                stockBoxFlowLayoutPanel.SuspendLayout();

                for(int i = stockBoxFlowLayoutPanel.Controls.Count - 1; 0 <= i; i--) {
                    Control control = stockBoxFlowLayoutPanel.Controls[i];
                    stockBoxFlowLayoutPanel.Controls.RemoveAt(i);
                    control.Dispose();
                }
            } finally {
                stockBoxFlowLayoutPanel.ResumeLayout(true);

                SendMessage(stockBoxFlowLayoutPanel.Handle, WM_SETREDRAW, true, 0);                     // 描画再開

                stockBoxFlowLayoutPanel.Invalidate();
                stockBoxFlowLayoutPanel.Update();
            }
        }

        /// <summary>
        /// DragされているLabelControlを取得する
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        private Control? GetDragControl(DragEventArgs e) {
            return e.Data!.GetData(typeof(SetLabel)) as Control
                ?? e.Data!.GetData(typeof(CarLabel)) as Control
                ?? e.Data!.GetData(typeof(StaffLabel)) as Control;
        }

        /// <summary>
        /// SetControlを移動した場合のEventの付け替え処理
        /// </summary>
        /// <param name="control">SetLabel CarLabel StaffLabel</param>
        public void AttachLabelEvents(Control control) {
            switch(control) {
                case SetLabel setLabel:
                    /*
                     * 登録されているEventを削除する
                     * 未登録でも -= はエラーにならない
                     */
                    setLabel.SetLabel_ContextMenuStripOpened -= ContextMenuStripOpened!;
                    setLabel.SetLabel_ToolStripMenuItemClick -= ToolStripMenuItemClick!;
                    setLabel.SetLabel_MouseDown -= OnMouseDown!;
                    setLabel.SetLabel_MouseClick -= OnMouseClick!;
                    setLabel.SetLabel_MouseDoubleClick -= OnMouseDoubleClick!;
                    setLabel.SetLabel_MouseEnter -= OnMouseEnter!;
                    setLabel.SetLabel_MouseLeave -= OnMouseLeave!;
                    setLabel.SetLabel_MouseMove -= OnMouseMove!;
                    setLabel.SetLabel_MouseUp -= OnMouseUp!;
                    /*
                     * 新規でEventを登録する
                     */
                    setLabel.SetLabel_ContextMenuStripOpened += ContextMenuStripOpened!;
                    setLabel.SetLabel_ToolStripMenuItemClick += ToolStripMenuItemClick!;
                    setLabel.SetLabel_MouseDown += OnMouseDown!;
                    setLabel.SetLabel_MouseClick += OnMouseClick!;
                    setLabel.SetLabel_MouseDoubleClick += OnMouseDoubleClick!;
                    setLabel.SetLabel_MouseEnter += OnMouseEnter!;
                    setLabel.SetLabel_MouseLeave += OnMouseLeave!;
                    setLabel.SetLabel_MouseMove += OnMouseMove!;
                    setLabel.SetLabel_MouseUp += OnMouseUp!;
                    break;

                case CarLabel carLabel:
                    /*
                     * 登録されているEventを削除する
                     * 未登録でも -= はエラーにならない
                     */
                    carLabel.CarLabel_ContextMenuStripOpened -= ContextMenuStripOpened!;
                    carLabel.CarLabel_ToolStripMenuItemClick -= ToolStripMenuItemClick!;
                    carLabel.CarLabel_MouseDown -= OnMouseDown!;
                    carLabel.CarLabel_MouseClick -= OnMouseClick!;
                    carLabel.CarLabel_MouseDoubleClick -= OnMouseDoubleClick!;
                    carLabel.CarLabel_MouseEnter -= OnMouseEnter!;
                    carLabel.CarLabel_MouseLeave -= OnMouseLeave!;
                    carLabel.CarLabel_MouseMove -= OnMouseMove!;
                    carLabel.CarLabel_MouseUp -= OnMouseUp!;
                    /*
                     * 新規でEventを登録する
                     */
                    carLabel.CarLabel_ContextMenuStripOpened += ContextMenuStripOpened!;
                    carLabel.CarLabel_ToolStripMenuItemClick += ToolStripMenuItemClick!;
                    carLabel.CarLabel_MouseDown += OnMouseDown!;
                    carLabel.CarLabel_MouseClick += OnMouseClick!;
                    carLabel.CarLabel_MouseDoubleClick += OnMouseDoubleClick!;
                    carLabel.CarLabel_MouseEnter += OnMouseEnter!;
                    carLabel.CarLabel_MouseLeave += OnMouseLeave!;
                    carLabel.CarLabel_MouseMove += OnMouseMove!;
                    carLabel.CarLabel_MouseUp += OnMouseUp!;
                    break;

                case StaffLabel staffLabel:
                    /*
                     * 登録されているEventを削除する
                     * 未登録でも -= はエラーにならない
                     */
                    staffLabel.StaffLabel_ContextMenuStripOpened -= ContextMenuStripOpened!;
                    staffLabel.StaffLabel_ToolStripMenuItemClick -= ToolStripMenuItemClick!;
                    staffLabel.StaffLabel_MouseDown -= OnMouseDown!;
                    staffLabel.StaffLabel_MouseClick -= OnMouseClick!;
                    staffLabel.StaffLabel_MouseDoubleClick -= OnMouseDoubleClick!;
                    staffLabel.StaffLabel_MouseEnter -= OnMouseEnter!;
                    staffLabel.StaffLabel_MouseLeave -= OnMouseLeave!;
                    staffLabel.StaffLabel_MouseMove -= OnMouseMove!;
                    staffLabel.StaffLabel_MouseUp -= OnMouseUp!;
                    /*
                     * 新規でEventを登録する
                     */
                    staffLabel.StaffLabel_ContextMenuStripOpened += ContextMenuStripOpened!;
                    staffLabel.StaffLabel_ToolStripMenuItemClick += ToolStripMenuItemClick!;
                    staffLabel.StaffLabel_MouseDown += OnMouseDown!;
                    staffLabel.StaffLabel_MouseClick += OnMouseClick!;
                    staffLabel.StaffLabel_MouseDoubleClick += OnMouseDoubleClick!;
                    staffLabel.StaffLabel_MouseEnter += OnMouseEnter!;
                    staffLabel.StaffLabel_MouseLeave += OnMouseLeave!;
                    staffLabel.StaffLabel_MouseMove += OnMouseMove!;
                    staffLabel.StaffLabel_MouseUp += OnMouseUp!;
                    break;
            }
        }

        //----------------------------------------------------------------------------------
        //
        // Event
        //
        //----------------------------------------------------------------------------------
        private void ContextMenuStripOpened(object sender, EventArgs e) {
            StockBox_ContextMenuStripOpened.Invoke(sender, e);
        }

        private void ToolStripMenuItemClick(object sender, EventArgs e) {
            switch(((ToolStripMenuItem)sender).Name) {
                /*
                 * ファイル
                 */
                case "ToolStripMenuItemExit":
                    Close();
                    break;
            }

            StockBox_ToolStripMenuItemClick.Invoke(sender, e);
        }

        private void OnMouseDown(object sender, MouseEventArgs e) {
            /*
             * StockBoxFlowLayoutPanelのScrollに使用
             * SetLabel
             * CarLabel
             * StaffLabel
             */
            switch(sender) {
                case StockBoxFlowLayoutPanel:
                    if(e.Button == MouseButtons.Left) {
                        _oldMousePoint = ((Control)sender).PointToScreen(new Point(e.X, e.Y));
                        _oldAutoScrollPosition = _stockBoxFlowLayoutPanel.AutoScrollPosition;           // スクロールバーで移動している場合、AutoScrollPositionの値が変化するので、MouseDown時のAutoScrollPositionを保持しておく
                        Cursor = Cursors.Hand;
                    }
                    break;
                case SetLabel:
                case CarLabel:
                case StaffLabel:

                    break;
            }

            StockBox_MouseDown.Invoke(sender, e);
        }

        private void OnMouseClick(object sender, MouseEventArgs e) {
            StockBox_MouseClick.Invoke(sender, e);
        }

        private void OnMouseDoubleClick(object sender, MouseEventArgs e) {
            StockBox_MouseDoubleClick.Invoke(sender, e);
        }

        private void OnMouseEnter(object sender, EventArgs e) {
            StockBox_MouseEnter.Invoke(sender, e);
        }

        private void OnMouseLeave(object sender, EventArgs e) {
            StockBox_MouseLeave.Invoke(sender, e);
        }

        private void OnMouseMove(object sender, MouseEventArgs e) {
            /*
             * StockBoxFlowLayoutPanelのScrollに使用
             * SetLabel
             * CarLabel
             * StaffLabel
             */
            switch(sender) {
                case StockBoxFlowLayoutPanel:
                    if(e.Button == MouseButtons.Left) {
                        Point _newMousePoint = ((Control)sender).PointToScreen(new Point(e.X, e.Y));
                        int x = _oldAutoScrollPosition.X + (_newMousePoint.X - _oldMousePoint.X);
                        int y = _oldAutoScrollPosition.Y + (_newMousePoint.Y - _oldMousePoint.Y);
                        _stockBoxFlowLayoutPanel.AutoScrollPosition = new Point(-x, -y);
                    }
                    break;
                case SetLabel:
                case CarLabel:
                case StaffLabel:

                    break;
            }

            StockBox_MouseMove.Invoke(sender, e);
        }

        private void OnMouseUp(object sender, MouseEventArgs e) {
            /*
             * StockBoxFlowLayoutPanelのScrollに使用
             */
            this._oldAutoScrollPosition = this.AutoScrollPosition;
            this.Cursor = Cursors.Default;

            StockBox_MouseUp.Invoke(sender, e);
        }

        private void OnDragEnter(object sender, DragEventArgs e) {
            if(e.Data?.GetDataPresent(typeof(SetLabel)) == true || e.Data?.GetDataPresent(typeof(CarLabel)) == true || e.Data?.GetDataPresent(typeof(StaffLabel)) == true) {
                e.Effect = DragDropEffects.Move;
            } else {
                e.Effect = DragDropEffects.None;
            }

            StockBox_DragEnter.Invoke(sender, e);
        }

        private void OnDragOver(object sender, DragEventArgs e) {
            StockBox_DragOver.Invoke(sender, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnDragDrop(object sender, DragEventArgs e) {
            Control? dropControl = GetDragControl(e);

            switch(dropControl!.Parent) {
                /*
                 * SetControlからDropされた場合の処理
                 */
                case SetControl setControl:
                    setControl.Controls.Remove(dropControl);
                    setControl.MouseEnterFlag = false;
                    setControl.Invalidate();

                    _stockBoxFlowLayoutPanel.Controls.Add(dropControl);
                    _stockBoxFlowLayoutPanel.AttachLabelEvents(dropControl);            // Eventを作成
                    /*
                     * VehicleDispatchBoardへ通知
                     */
                    StockBox_DragDrop?.Invoke(this, new CustumDragDropEventArgs(setControl, _stockBoxFlowLayoutPanel, dropControl, null));
                    break;
                /*
                 * StockBox内でDropされた場合の処理
                 * つまり何もしない
                 */
                case StockBoxFlowLayoutPanel stockBoxFlowLayoutPanel:
                    /*
                     * VehicleDispatchBoardへ通知
                     */
                    StockBox_DragDrop?.Invoke(this, new CustumDragDropEventArgs(stockBoxFlowLayoutPanel, _stockBoxFlowLayoutPanel, dropControl, null));
                    break;
                /*
                 * DetailBoxFlowLayoutPanelからの移動
                 */
                case DetailBoxFlowLayoutPanel detailBoxFlowLayoutPanel:
                    detailBoxFlowLayoutPanel.Controls.Remove(dropControl);
                    detailBoxFlowLayoutPanel.Invalidate();

                    _stockBoxFlowLayoutPanel.Controls.Add(dropControl);
                    _stockBoxFlowLayoutPanel.AttachLabelEvents(dropControl);            // Eventを作成
                    /*
                     * VehicleDispatchBoardへ通知
                     */
                    StockBox_DragDrop?.Invoke(this, new CustumDragDropEventArgs(detailBoxFlowLayoutPanel, _stockBoxFlowLayoutPanel, dropControl, null));
                    break;
                default:
                    MessageBox.Show("dropControl.Parent が登録されていない。");
                    break;
            }
        }

        /// <summary>
        /// RsButton_Click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RsButton_Click(object sender, EventArgs e) {
            /*
             * StockBoxFlowLayoutPanel上のSetControlをDisposeする
             */
            RemoveControls(_stockBoxFlowLayoutPanel);
            /*
             * 各Buttonに対応したLabelを作成する
             */
            switch(((RsButton)sender).Name) {
                case "RsButtonSet":                                                 // 配車先
                    _stockBoxFlowLayoutPanel.CreateSetLabels(_listSetMaster);
                    break;

                case "RsButtonCar":                                                 // 車両
                    List<CarLabel> listCarLabel = new();
                    listCarLabel.AddRange(_board.GetAllCarLabels());
                    listCarLabel.AddRange(_detailBoxBase.GetAllCarLabels());
                    _stockBoxFlowLayoutPanel.CreateCarLabels(_listCarMaster.Where(carMaster => !listCarLabel.Any(carLabel => carLabel.CarMaster?.CarCode == carMaster.CarCode)).ToList());
                    break;

                case "RsButtonFullTime":                                            // 社員等
                case "RsButtonPartTime":                                            // アルバイト
                case "RsButtonLongTime":                                            // 労供(長期)
                case "RsButtonShortTime":                                           // 労供(短期)
                case "RsButtonDispatch":                                            // 派遣
                    /*
                     * SetControlとDetailBoxに配置されているStaffLabelは除外する処理
                     */
                    List<StaffLabel> listStaffLabel = new();
                    listStaffLabel.AddRange(_board.GetAllStaffLabels());
                    listStaffLabel.AddRange(_detailBoxBase.GetAllStaffLabels());
                    _stockBoxFlowLayoutPanel.CreateStaffLabels(_listStaffMaster.Where(staffMaster => !listStaffLabel.Any(staffLabel => staffLabel.StaffMaster?.StaffCode == staffMaster.StaffCode)).ToList(), ((RsButton)sender).Name);
                    break;
            }
        }

        private void StockBox_FormClosing(object sender, FormClosingEventArgs e) {

        }
    }
}
