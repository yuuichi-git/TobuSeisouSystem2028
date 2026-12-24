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
                                  DateTime operationDate,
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
                setControl.VehicleDispatchDetail = null;
                setControl.CreateSetControl(purposeFlag);
                setControl.SetControlIndex = cellNumber;
                setControl.VehicleDispatchFlag = vehicleDispatchFlag;
                setControl.PurposeFlag = purposeFlag;
                setControl.NumberOfPeople = numberOfPeople;
                /*
                 * SetLabelを作成してSetControlに追加する
                 */
                if(vehicleDispatchFlag && setMaster is not null) {
                    SetLabel setLabel = setControl.CreateSetLabel(setMaster);
                    setLabel.SetMaster = setMaster;
                    setLabel.OperationFlag = DateUtility.GetWorkingDays(operationDate, setMaster.WorkingDays, setMaster.FiveLap);
                    setLabel.VehicleDispatchFlag = true;                                            // SetMasterが存在しているのでsetLabel.VehicleDispatchFlag = true
                    setLabel.ManagedSpaceCode = setMaster.ManagedSpaceCode;
                    setLabel.ClassificationCode = setMaster.ClassificationCode;
                    setLabel.LastRollCallFlag = false;                                              // 新規作成だから帰庫点呼はやってないよね
                    setLabel.LastRollCallYmdHms = new(1900, 1, 1);
                    setLabel.SetMemoFlag = !string.IsNullOrEmpty(setMaster.Remarks);                // 新規作成の場合setMaster.Remarksをセットする
                    setLabel.SetMemo = setMaster.Remarks ?? string.Empty;
                    setLabel.ShiftCode = 0;                                                         // 該当なしで初期化
                    setLabel.StandByFlag = false;
                    setLabel.AddWorkerFlag = setMaster.AddWorkerFlag;
                    setLabel.ContactInformationFlag = false;
                    setLabel.FaxTransmissionFlag = false;                                           // 新規作成の場合Fax送信なしで初期化
                }
                /*
                 * CarLabelを作成してSetControlに追加する
                 */
                if(carMaster is not null) {
                    CarLabel carLabel = setControl.CreateCarLabel(carMaster);
                    carLabel.CarMaster = carMaster;
                    carLabel.CarGarageCode = carMaster.GarageCode;
                    carLabel.CarProxyFlag = false;                                                  // 新規作成(HEAD/BODY)からの作成は基本全て本番車両だからcarLabel.CarProxyFlag = false
                    carLabel.CarMemoFlag = !string.IsNullOrEmpty(carMaster.Remarks);                // 新規作成の場合carMaster.Remarksをセットする
                    carLabel.CarMemo = carMaster.Remarks ?? string.Empty;
                }
                /*
                 * StaffLabelを作成してSetControlに追加する
                 */
                if(listStaffMaster is not null) {
                    int count = 0;
                    foreach(StaffMaster? staffMaster in listStaffMaster) {
                        if(staffMaster is null) {
                            count++;
                            continue;
                        }
                        StaffLabel staffLabel = setControl.CreateStaffLabel(count, staffMaster);
                        staffLabel.StaffMaster = staffMaster;
                        staffLabel.StaffOccupation = staffMaster.Occupation;
                        staffLabel.StaffProxyFlag = false;                                          // 新規作成(HEAD/BODY)からの作成は基本全て本番だからstaffLabel.StaffProxyFlag = false
                        staffLabel.StaffRollCallFlag = false;                                       // 新規作成だから出庫点呼はやってないよね
                        staffLabel.StaffRollCallYmdHms = new(1900, 1, 1);
                        staffLabel.StaffMemoFlag = !string.IsNullOrEmpty(staffMaster.Remarks);      // 新規作成の場合staffMaster.Remarksをセットする
                        staffLabel.StaffMemo = staffMaster.Remarks ?? string.Empty;
                        count++;
                    }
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
                if(vehicleDispatchFlag && setMaster is not null) {
                    SetLabel setLabel = setControl.CreateSetLabel(setMaster);
                    setLabel.SetMaster = setMaster;
                    setLabel.OperationFlag = vehicleDispatchDetail.OperationFlag;
                    setLabel.VehicleDispatchFlag = vehicleDispatchDetail.VehicleDispatchFlag;
                    setLabel.ManagedSpaceCode = vehicleDispatchDetail.ManagedSpaceCode;
                    setLabel.ClassificationCode = vehicleDispatchDetail.ClassificationCode;
                    setLabel.LastRollCallFlag = vehicleDispatchDetail.LastRollCallFlag;
                    setLabel.LastRollCallYmdHms = vehicleDispatchDetail.LastRollCallYmdHms;
                    setLabel.SetMemoFlag = vehicleDispatchDetail.SetMemoFlag;
                    setLabel.SetMemo = vehicleDispatchDetail.SetMemo;
                    setLabel.ShiftCode = vehicleDispatchDetail.ShiftCode;
                    setLabel.StandByFlag = vehicleDispatchDetail.StandByFlag;
                    setLabel.AddWorkerFlag = vehicleDispatchDetail.AddWorkerFlag;
                    setLabel.ContactInformationFlag = vehicleDispatchDetail.ContactInfomationFlag;
                    setLabel.FaxTransmissionFlag = vehicleDispatchDetail.FaxTransmissionFlag;
                }
                /*
                 * CarLabelを作成してSetControlに追加する
                 */
                if(vehicleDispatchFlag && carMaster is not null) {
                    CarLabel carLabel = setControl.CreateCarLabel(carMaster);
                    carLabel.CarMaster = carMaster;
                    carLabel.CarGarageCode = vehicleDispatchDetail.CarGarageCode;
                    carLabel.CarProxyFlag = vehicleDispatchDetail.CarProxyFlag;
                    carLabel.CarMemoFlag = vehicleDispatchDetail.CarMemoFlag;
                    carLabel.CarMemo = vehicleDispatchDetail.CarMemo;
                }
                /*
                 * StaffLabelを作成してSetControlに追加する
                 */
                if(listStaffMaster is not null && vehicleDispatchDetail is not null) {
                    int count = 0;

                    foreach(StaffMaster? staffMaster in listStaffMaster) {
                        if(staffMaster is null) {
                            count++;
                            continue;
                        }

                        StaffLabel staffLabel = setControl.CreateStaffLabel(count, staffMaster);
                        staffLabel.StaffMaster = staffMaster;

                        /*
                         * countに応じたStaffの情報を取得する
                         */
                        switch(count) {
                            case 0:
                                staffLabel.StaffOccupation = vehicleDispatchDetail.StaffOccupation1;
                                staffLabel.StaffProxyFlag = vehicleDispatchDetail.StaffProxyFlag1;
                                staffLabel.StaffRollCallFlag = vehicleDispatchDetail.StaffRollCallFlag1;
                                staffLabel.StaffRollCallYmdHms = vehicleDispatchDetail.StaffRollCallYmdHms1;
                                staffLabel.StaffMemoFlag = vehicleDispatchDetail.StaffMemoFlag1;
                                staffLabel.StaffMemo = vehicleDispatchDetail.StaffMemo1;
                                break;
                            case 1:
                                staffLabel.StaffOccupation = vehicleDispatchDetail.StaffOccupation2;
                                staffLabel.StaffProxyFlag = vehicleDispatchDetail.StaffProxyFlag2;
                                staffLabel.StaffRollCallFlag = vehicleDispatchDetail.StaffRollCallFlag2;
                                staffLabel.StaffRollCallYmdHms = vehicleDispatchDetail.StaffRollCallYmdHms2;
                                staffLabel.StaffMemoFlag = vehicleDispatchDetail.StaffMemoFlag2;
                                staffLabel.StaffMemo = vehicleDispatchDetail.StaffMemo2;
                                break;
                            case 2:
                                staffLabel.StaffOccupation = vehicleDispatchDetail.StaffOccupation3;
                                staffLabel.StaffProxyFlag = vehicleDispatchDetail.StaffProxyFlag3;
                                staffLabel.StaffRollCallFlag = vehicleDispatchDetail.StaffRollCallFlag3;
                                staffLabel.StaffRollCallYmdHms = vehicleDispatchDetail.StaffRollCallYmdHms3;
                                staffLabel.StaffMemoFlag = vehicleDispatchDetail.StaffMemoFlag3;
                                staffLabel.StaffMemo = vehicleDispatchDetail.StaffMemo3;
                                break;
                            case 3:
                                staffLabel.StaffOccupation = vehicleDispatchDetail.StaffOccupation4;
                                staffLabel.StaffProxyFlag = vehicleDispatchDetail.StaffProxyFlag4;
                                staffLabel.StaffRollCallFlag = vehicleDispatchDetail.StaffRollCallFlag4;
                                staffLabel.StaffRollCallYmdHms = vehicleDispatchDetail.StaffRollCallYmdHms4;
                                staffLabel.StaffMemoFlag = vehicleDispatchDetail.StaffMemoFlag4;
                                staffLabel.StaffMemo = vehicleDispatchDetail.StaffMemo4;
                                break;
                        }
                        count++;
                    }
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

        /// <summary>
        /// 配置されているControlを全て解放する
        /// </summary>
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

        /// <summary>
        /// 配置されている全てのSetControlを取得する
        /// </summary>
        /// <returns></returns>
        public List<SetControl> GetAllSetControls() {
            return Controls.OfType<SetControl>().ToList();
        }

        /// <summary>
        /// 配置されている全てのSetLabelを取得する
        /// </summary>
        /// <returns></returns>
        public List<SetLabel> GetAllSetLabels() {
            return Controls.OfType<SetControl>().SelectMany(x => x.Controls.OfType<SetLabel>()).ToList();
        }

        /// <summary>
        /// 配置されている全てのCarLabelを取得する
        /// </summary>
        /// <returns></returns>
        public List<CarLabel> GetAllCarLabels() {
            return Controls.OfType<SetControl>().SelectMany(x => x.Controls.OfType<CarLabel>()).ToList();
        }

        /// <summary>
        /// 配置されている全てのStaffLabelを取得する
        /// </summary>
        /// <returns></returns>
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
        /// SetControl/StockBoxFlowLayoutPanel/DetailBoxFlowLayoutPanel からのDrop処理
        /// </summary>
        /// <param name="sender">Dragを受け入れた親Control</param>
        /// <param name="e"></param>
        private void OnDragDrop(object sender, CustumDragDropEventArgs e) {
            Control dragControl = e.DragControl;

            switch(dragControl.Parent) {
                /*
                 * SetControlからの移動
                 */
                case SetControl setControl:
                    setControl.Controls.Remove(dragControl);
                    //setControl.MouseEnterFlag = false;
                    setControl.Invalidate();
                    setControl.DetachLabelEvents(dragControl);                                                      // Eventを削除

                    ((SetControl)sender).AttachLabelEvents(dragControl);                                            // Eventを作成
                    ((SetControl)sender).Controls.Add(dragControl, e.CellPoint!.Value.X, e.CellPoint!.Value.Y);     // Controlを移動
                    ((SetControl)sender).VehicleDispatchFlag = ((SetControl)sender).GetSetLabel() is not null;      // True:配車割当あり False:配車割当なし
                    ((SetControl)sender).Invalidate();                                                              // 再描画

                    /*
                     * Dropされた情報を親Controlに渡す
                     */
                    Board_DragDrop.Invoke(this, new CustumDragDropEventArgs(setControl, (SetControl)sender, dragControl, e.CellPoint));
                    break;
                /*
                 * StockBoxからの移動
                 */
                case StockBoxFlowLayoutPanel stockBoxFlowLayoutPanel:
                    stockBoxFlowLayoutPanel.Controls.Remove(dragControl);
                    stockBoxFlowLayoutPanel.Invalidate();                                                           // 再描画
                    stockBoxFlowLayoutPanel.DetachLabelEvents(dragControl);                                         // Eventを削除

                    ((SetControl)sender).AttachLabelEvents(dragControl);                                            // Eventを削除
                    ((SetControl)sender).Controls.Add(dragControl, e.CellPoint!.Value.X, e.CellPoint!.Value.Y);     // Controlを移動
                    ((SetControl)sender).VehicleDispatchFlag = ((SetControl)sender).GetSetLabel() is not null;      // True:配車割当あり False:配車割当なし
                    ((SetControl)sender).Invalidate();
                    /*
                     * DropされたSetControlの情報を親Controlに渡す
                     */
                    Board_DragDrop.Invoke(this, new CustumDragDropEventArgs(stockBoxFlowLayoutPanel, (SetControl)sender, dragControl, e.CellPoint));
                    break;
                /*
                 * DetailBoxFlowLayoutPanelからの移動
                 */
                case DetailBoxFlowLayoutPanel detailBoxFlowLayoutPanel:
                    /*
                     * 移動元からControlを削除する
                     */
                    detailBoxFlowLayoutPanel.Controls.Remove(dragControl);
                    detailBoxFlowLayoutPanel.Invalidate(); // 再描画
                    /*
                     * DetailBoxBaseに登録されているEventを解除する
                     *
                     */
                    Control? parent = detailBoxFlowLayoutPanel.Parent;
                    while(parent is not null && parent is not DetailBoxBase) {
                        parent = parent.Parent;
                    }
                    if(parent is DetailBoxBase detailBoxBase) {
                        detailBoxBase.DetachLabelEvents(dragControl);
                    }
                    /*
                     * 移動先のSetControlにEventを登録する
                     */
                    ((SetControl)sender).AttachLabelEvents(dragControl); // Eventを作成
                    /*
                     * Controlを移動する
                     */
                    ((SetControl)sender).Controls.Add(dragControl, e.CellPoint!.Value.X, e.CellPoint!.Value.Y);
                    /*
                     * 配車状態を更新する
                     */
                    ((SetControl)sender).VehicleDispatchFlag = ((SetControl)sender).GetSetLabel() is not null;
                    ((SetControl)sender).Invalidate(); // 再描画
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
