/*
 * 2026-10-16
 */
using Common;

using Entity;

namespace RisControls {
    public partial class Board : TableLayoutPanel {
        ///----------------------------------------------------------------------------------
        //
        // delegate
        //
        //----------------------------------------------------------------------------------
        public event EventHandler Board_ContextMenuStrip_Opened = delegate { };
        public event EventHandler Board_ToolStripMenuItem_Click = delegate { };
        public event EventHandler Board_MouseEnter = delegate { };
        public event EventHandler Board_MouseLeave = delegate { };
        public event MouseEventHandler Board_MouseClick = delegate { };
        public event MouseEventHandler Board_MouseDoubleClick = delegate { };
        public event MouseEventHandler Board_MouseDown = delegate { };
        public event MouseEventHandler Board_MouseMove = delegate { };
        public event MouseEventHandler Board_MouseUp = delegate { };
        public event DragEventHandler Board_DragEnter = delegate { };
        public event DragEventHandler Board_DragOver = delegate { };
        public event EventHandler<CustumDragDropEventArgs> Board_DragDrop = delegate { };
        /*
         * BoardのCell数
         */
        private int _boardColumnNumber = Constants.BoardColumnNumber;                               // SetControlを配置出来るColumn数
        private int _boardRowNumber = Constants.BoardRowNumber;                                     // SetControlを配置出来るRow数
        /*
         * SetControlのサイズ
         */
        private int _columnWidth = Constants.CellWidth;
        private int _rowHeight = Constants.CellDummyHeight + (Constants.CellHeight * 4);
        /*
         * スクロール周りの変数
         */
        private Point _oldMousePoint;
        private Point _oldAutoScrollPosition;

        /// <summary>
        /// コンストラクター
        /// </summary>
        public Board() {
            /* 
             * ダブルバッファリングを有効にする
             */
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            /*
             * InitializeControls
             */
            AllowDrop = true;
            AutoScroll = true;
            AutoSize = true;
            Dock = DockStyle.Fill;
            Margin = new Padding(16, 8, 16, 8);
            Name = "Board";
            Padding = new Padding(0);
            /*
             * Column追加(SetControlを配置出来るColumn数)
             */
            ColumnCount = _boardColumnNumber;
            for(int i = 0; i < _boardColumnNumber; i++)
                ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _columnWidth));
            /*
             * Row追加(SetControlを配置出来るRow数)
             */
            RowCount = _boardRowNumber;
            for(int i = 0; i < _boardRowNumber; i++) {
                RowStyles.Add(new RowStyle(SizeType.Absolute, _rowHeight));
            }
        }

        /// <summary>
        /// SetControlをBoardに追加する(VehicleDispatchHead/VehicleDispatchBody)
        /// </summary>
        /// <param name="vehicleDispatchDetail">null:新規作成 false:編集</param>
        /// <param name="cellNumber">0～159</param>
        /// <param name="vehicleDispatchFlag">true:配車されている false:配車されていない</param>
        /// <param name="purposeFlag">SetControlの形状 true:２列 false:１列</param>
        /// <param name="numberOfPeople">配車される基本人数</param>
        /// <param name="setMaster"></param>
        /// <param name="carMaster"></param>
        /// <param name="listStaffMaster"></param>
        public void AddSetControl(VehicleDispatchDetail? vehicleDispatchDetail,
                                  int cellNumber,
                                  bool vehicleDispatchFlag,
                                  bool purposeFlag,
                                  int numberOfPeople,
                                  SetMaster? setMaster,
                                  CarMaster? carMaster,
                                  List<StaffMaster?> listStaffMaster) {

            SetControl setControl = new();
            if(vehicleDispatchDetail is null) {
                /*
                 * 新規登録
                 * SetControlを作成してBoardに追加する
                 */
                setControl.VehicleDispatchDetail = vehicleDispatchDetail;
                setControl.CreateSetControl(purposeFlag);
                setControl.SetControlIndex = cellNumber;
                setControl.VehicleDispatchFlag = vehicleDispatchFlag;
                setControl.PurposeFlag = purposeFlag;
                setControl.NumberOfPeople = numberOfPeople;
                /*
                 * SetLabelを作成してSetControlに追加する
                 */
                if(vehicleDispatchFlag && setMaster is not null)
                    setControl.CreateSetLabel(setMaster);
                /*
                 * CarLabelを作成してSetControlに追加する
                 */
                if(vehicleDispatchFlag && carMaster is not null) {
                    setControl.CreateCarLabel(carMaster);
                }
                /*
                 * StaffLabelを作成してSetControlに追加する
                 */
                if(vehicleDispatchFlag && listStaffMaster is not null) {
                    setControl.CreateStaffLabel(listStaffMaster);
                }
            } else {
                /*
                 * 修正登録
                 * SetControlを作成してBoardに追加する
                 */
                setControl.VehicleDispatchDetail = vehicleDispatchDetail;
                setControl.CreateSetControl(purposeFlag);
                setControl.SetControlIndex = cellNumber;
                setControl.VehicleDispatchFlag = vehicleDispatchFlag;
                setControl.PurposeFlag = purposeFlag;
                setControl.NumberOfPeople = numberOfPeople;
                /*
                 * SetLabelを作成してSetControlに追加する
                 */
                if(vehicleDispatchFlag && setMaster is not null)
                    setControl.CreateSetLabel(setMaster);
                /*
                 * CarLabelを作成してSetControlに追加する
                 */
                if(vehicleDispatchFlag && carMaster is not null) {
                    setControl.CreateCarLabel(carMaster);
                }
                /*
                 * StaffLabelを作成してSetControlに追加する
                 */
                if(vehicleDispatchFlag && listStaffMaster is not null) {
                    setControl.CreateStaffLabel(listStaffMaster);
                }
            }
            /*
             * Eventを登録する
             */
            setControl.SetControl_ContextMenuStripOpened += ContextMenuStripOpened!;
            setControl.SetControl_ToolStripMenuItemClick += ToolStripMenuItemClick!;
            setControl.SetControl_MouseClick += OnMouseClick!;
            setControl.SetControl_MouseDoubleClick += OnMouseDoubleClick!;
            setControl.SetControl_MouseEnter += OnMouseEnter!;
            setControl.SetControl_MouseLeave += OnMouseLeave!;
            setControl.SetControl_MouseDown += OnMouseDown!;
            setControl.SetControl_MouseMove += OnMouseMove!;
            setControl.SetControl_MouseUp += OnMouseUp!;
            setControl.SetControl_DragEnter += OnDragEnter!;
            setControl.SetControl_DragOver += OnDragOver!;
            setControl.SetControl_DragDrop += OnDragDrop!;

            Controls.Add(setControl, GetCellPoint(cellNumber).X, GetCellPoint(cellNumber).Y);
            SetColumnSpan(setControl, purposeFlag ? 2 : 1);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellNumber">0～159</param>
        /// <returns></returns>
        private Point GetCellPoint(int cellNumber) {
            return new Point(cellNumber % _boardColumnNumber, cellNumber / _boardColumnNumber);
        }

        /*
         * WM_SETREDRAW で描画そのものを止める
         * 配置されている全てのControlを解放する
         * メソッドをClear呼び出してもコントロール ハンドルはメモリから削除されません。 メモリリークを回避するにはメソッドをDispose明示的に呼び出す必要があります。
         * ※後ろから解放している点が重要らしい。
         */
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, bool wParam, int lParam);

        private const int WM_SETREDRAW = 0x000B;

        public void RemoveAllControls() {
            // 描画停止
            SendMessage(Handle, WM_SETREDRAW, false, 0);

            try {
                for(int i = Controls.Count - 1; 0 <= i; i--)
                    Controls[i].Dispose();
            } finally {
                // 描画再開
                SendMessage(Handle, WM_SETREDRAW, true, 0);
                Invalidate();
                Update();
            }
        }

        public List<SetControl> GetAllSetControls() {
            return Controls.OfType<SetControl>().ToList();
        }

        public List<SetLabel> GetAllSetLabels() {
            return Controls.OfType<SetControl>().SelectMany(x => x.Controls.OfType<SetLabel>()).ToList();
        }

        public List<CarLabel> GetAllCarLabels() {
            return Controls.OfType<SetControl>().SelectMany(x => x.Controls.OfType<CarLabel>()).ToList();
        }

        public List<StaffLabel> GetAllStaffLabels() {
            return Controls.OfType<SetControl>().SelectMany(x => x.Controls.OfType<StaffLabel>()).ToList();
        }

        ///----------------------------------------------------------------------------------
        //
        // Event
        //
        //----------------------------------------------------------------------------------
        protected override void OnCellPaint(TableLayoutCellPaintEventArgs e) {
            base.OnCellPaint(e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ContextMenuStripOpened(object sender, EventArgs e) {
            Board_ContextMenuStrip_Opened.Invoke(sender, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ToolStripMenuItemClick(object sender, EventArgs e) {
            Board_ToolStripMenuItem_Click.Invoke(sender, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseClick(object sender, MouseEventArgs e) {
            Board_MouseClick.Invoke(sender, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseDoubleClick(object sender, MouseEventArgs e) {
            Board_MouseDoubleClick.Invoke(sender, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseEnter(object sender, EventArgs e) {
            Board_MouseEnter.Invoke(sender, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseDown(object sender, MouseEventArgs e) {
            /*
             * SetControl
             * SetLabel
             * CarLabel
             * StaffLabel
             */
            switch(sender) {
                // 画面スクロールの準備
                case SetControl:
                    if(e.Button == MouseButtons.Left) {
                        _oldMousePoint = ((Control)sender).PointToScreen(new Point(e.X, e.Y));
                        _oldAutoScrollPosition = AutoScrollPosition;                                    // スクロールバーで移動している場合、AutoScrollPositionの値が変化するので、MouseDown時のAutoScrollPositionを保持しておく
                        Cursor = Cursors.Hand;
                    }
                    break;
                case SetLabel:
                case CarLabel:
                case StaffLabel:
                    Board_MouseDown.Invoke(sender, e);
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseLeave(object sender, EventArgs e) {
            Board_MouseLeave.Invoke(sender, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseMove(object sender, MouseEventArgs e) {
            /*
             * SetControl
             * SetLabel
             * CarLabel
             * StaffLabel
             */
            switch(sender) {
                case SetControl:
                    if(e.Button == MouseButtons.Left) {
                        Point _newMousePoint = ((Control)sender).PointToScreen(new Point(e.X, e.Y));
                        int x = _oldAutoScrollPosition.X + (_newMousePoint.X - _oldMousePoint.X);
                        int y = _oldAutoScrollPosition.Y + (_newMousePoint.Y - _oldMousePoint.Y);
                        AutoScrollPosition = new Point(-x, -y);
                    }
                    break;
                case SetLabel:
                case CarLabel:
                case StaffLabel:
                    Board_MouseDown.Invoke(sender, e);
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseUp(object sender, MouseEventArgs e) {
            /*
             * SetControl
             * SetLabel
             * CarLabel
             * StaffLabel
             */
            switch(sender) {
                case SetControl:
                    _oldAutoScrollPosition = AutoScrollPosition;
                    Cursor = Cursors.Default;
                    break;
                case SetLabel:
                case CarLabel:
                case StaffLabel:
                    Board_MouseUp.Invoke(sender, e);
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender">Drag中のLabelが入っている</param>
        /// <param name="e"></param>
        private void OnDragEnter(object sender, DragEventArgs e) {
            Board_DragEnter.Invoke(sender, e);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="sender">Drag中のLabelが入っている</param>
        /// <param name="e"></param>
        private void OnDragOver(object sender, DragEventArgs e) {
            Board_DragOver.Invoke(sender, e);
        }

        /// <summary>
        /// カスタムイベント
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnDragDrop(object sender, CustumDragDropEventArgs e) {
            Control dragControl = e.DragControl;

            switch(dragControl.Parent) {
                /*
                 * SetControl間の移動
                 */
                case SetControl dragSetControl:
                    dragSetControl.DetachLabelEvents(dragControl);                                  // Eventを削除
                    dragSetControl.Controls.Remove(dragControl);
                    dragSetControl.MouseEnterFlag = false;
                    dragSetControl.Invalidate();

                    ((SetControl)sender).Controls.Add(dragControl, e.CellPoint!.Value.X, e.CellPoint!.Value.Y);
                    ((SetControl)sender).MouseEnterFlag = false;
                    ((SetControl)sender).Invalidate();
                    ((SetControl)sender).AttachLabelEvents(dragControl);                            // Eventを作成
                    /*
                     * Dropされた情報を親Controlに渡す
                     */
                    Board_DragDrop.Invoke(this, new CustumDragDropEventArgs(dragSetControl, (SetControl)sender, dragControl, e.CellPoint));
                    break;
                /*
                 * StockBoxからの移動
                 */
                case StockBoxFlowLayoutPanel stockBoxFlowLayoutPanel:
                    stockBoxFlowLayoutPanel.DetachLabelEvents(dragControl);                         // Eventを削除
                    stockBoxFlowLayoutPanel.Controls.Remove(dragControl);
                    stockBoxFlowLayoutPanel.Invalidate();

                    ((SetControl)sender).Controls.Add(dragControl, e.CellPoint!.Value.X, e.CellPoint!.Value.Y);
                    ((SetControl)sender).Invalidate();
                    ((SetControl)sender).AttachLabelEvents(dragControl);                            // Eventを作成
                    /*
                     * DropされたSetControlの情報を親Controlに渡す
                     */
                    Board_DragDrop.Invoke(this, new CustumDragDropEventArgs(stockBoxFlowLayoutPanel, (SetControl)sender, dragControl, e.CellPoint));
                    break;
                /*
                 * DetailBoxFlowLayoutPanelからの移動
                 */
                case DetailBoxFlowLayoutPanel detailBoxFlowLayoutPanel:
                    detailBoxFlowLayoutPanel.DetachLabelEvents(dragControl);                        // Eventを削除
                    detailBoxFlowLayoutPanel.Controls.Remove(dragControl);
                    detailBoxFlowLayoutPanel.Invalidate();
                    ((SetControl)sender).Controls.Add(dragControl, e.CellPoint!.Value.X, e.CellPoint!.Value.Y);
                    ((SetControl)sender).Invalidate();
                    ((SetControl)sender).AttachLabelEvents(dragControl);                            // Eventを作成
                    /*
                     * DropされたSetControlの情報を親Controlに渡す
                     */
                    Board_DragDrop.Invoke(this, new CustumDragDropEventArgs(detailBoxFlowLayoutPanel, (SetControl)sender, dragControl, e.CellPoint));
                    break;
                default:
                    MessageBox.Show("dragControl.Parent が登録されていない。");
                    break;
            }
        }
    }
}
