/*
 * 2026-10-17
 */
using System.ComponentModel;
using System.Diagnostics;

using Common;

using Entity;

namespace RisControls {
    public partial class SetControl : TableLayoutPanel {
        ///----------------------------------------------------------------------------------
        //
        // delegate
        //
        //----------------------------------------------------------------------------------
        public event EventHandler SetControl_ContextMenuStripOpened = delegate { };
        public event EventHandler SetControl_ToolStripMenuItemClick = delegate { };
        public event MouseEventHandler SetControl_MouseClick = delegate { };
        public event MouseEventHandler SetControl_MouseDoubleClick = delegate { };
        public event MouseEventHandler SetControl_MouseDown = delegate { };
        public event EventHandler SetControl_MouseEnter = delegate { };
        public event EventHandler SetControl_MouseLeave = delegate { };
        public event MouseEventHandler SetControl_MouseMove = delegate { };
        public event MouseEventHandler SetControl_MouseUp = delegate { };
        public event DragEventHandler SetControl_DragEnter = delegate { };
        public event DragEventHandler SetControl_DragOver = delegate { };
        public event EventHandler<CustumDragDropEventArgs> SetControl_DragDrop = delegate { };
        /*
         * Cellの数
         */
        private const int _columnCount = 1;                                     // Columnの数
        private const int _rowCount = 5;                                        // Rowの数(Detail + 4行)
        /*
         * アクセサー
         */
        private VehicleDispatchDetail? _vehicleDispatchDetail = null;           // 配車割当詳細情報
        private int _setControlIndex = 0;                                       // SetControlのIndex(0～159) 配置されるSetControlのMaxIndexは159まで
        private bool _vehicleDispatchFlag = false;                              // True:配車割当あり False:配車割当なし
        private bool _purposeFlag = false;                                      // True: Purpose, False:Single
        private int _numberOfPeople = 0;                                        // 配車割当人数
        private bool _mouseEnterFlag = false;                                   // マウスがSetControl上にあるかどうかのフラグ

        /// <summary>
        /// コンストラクター
        /// 最低限のプロパティをセットする
        /// </summary>
        public SetControl() {
            /*
             * アクセサー　初期化
             */
            SetControlIndex = 0;                                                // SetControlのIndex(0～159) 配置されるSetControlのMaxIndexは159まで
            VehicleDispatchFlag = false;                                        // True:配車割当あり False:配車割当なし
            PurposeFlag = false;                                                // True: Purpose, False:Single
            NumberOfPeople = 0;                                                 // 配車割当人数
            MouseEnterFlag = false;                                             // マウスがSetControl上にあるかどうかのフラグ
            /* 
             * ダブルバッファリングを有効にする
             */
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            /*
             * SetControlのプロパティをセットする
             */
            AllowDrop = true;
            Dock = DockStyle.None;
            Margin = new Padding(0);
            Name = "SetControl";
            Padding = new Padding(0);
            /*
             * ContextMenuStripを作成
             */
            CreateContextMenuStrip();
        }

        /// <summary>
        /// SetControlを作成する
        /// </summary>
        /// /// <param name="purposeFlag">true:2列 false:1列</param>
        public void CreateSetControl(bool purposeFlag = false) {
            PurposeFlag = purposeFlag;
            /*
             * Column作成
             */
            switch(PurposeFlag) {
                case false: // １列
                    Size = new Size(Constants.CellWidth * _columnCount, Constants.CellDummyHeight + (Constants.CellHeight * 4));
                    ColumnCount = _columnCount;
                    ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Constants.CellWidth));
                    break;
                case true: // ２列
                    Size = new Size(Constants.CellWidth * _columnCount * 2, Constants.CellDummyHeight + (Constants.CellHeight * 4));
                    ColumnCount = _columnCount + 1;
                    ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Constants.CellWidth));
                    ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Constants.CellWidth));
                    break;
            }
            /*
             * Row作成
             */
            RowCount = _rowCount;
            RowStyles.Add(new RowStyle(SizeType.Absolute, Constants.CellDummyHeight));  // Detail
            RowStyles.Add(new RowStyle(SizeType.Absolute, Constants.CellHeight));       // 1行目
            RowStyles.Add(new RowStyle(SizeType.Absolute, Constants.CellHeight));       // 2行目
            RowStyles.Add(new RowStyle(SizeType.Absolute, Constants.CellHeight));       // 3行目
            RowStyles.Add(new RowStyle(SizeType.Absolute, Constants.CellHeight));       // 4行目
            /*
             * イベントハンドラを登録する
             * オーバーライドは使わない。SetControlの配下にある各LabelのEventを受け入れるため
             */
            MouseDown += OnMouseDown!;
            //MouseClick += OnMouseClick!;                      // SetControlではMouseClickは使わない。
            //MouseDoubleClick += OnMouseDoubleClick!;          // SetControlではMouseDoubleClickは使わない。
            MouseEnter += OnMouseEnter!;
            MouseLeave += OnMouseLeave!;
            MouseMove += OnMouseMove!;
            MouseUp += OnMouseUp!;

            DragEnter += OnDragEnter!;
            DragOver += OnDragOver!;
            DragDrop += OnDragDrop!;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="setMaster"></param>
        /// <returns></returns>
        public SetLabel CreateSetLabel(SetMaster setMaster) {
            VehicleDispatchFlag = true;                             // ここを通貨するってことはSetLabelが存在する。つまりSetLabelがあることが配車ありってこと
            SetLabel setLabel = new(setMaster);
            AttachLabelEvents(setLabel);
            Controls.Add(setLabel, 0, 1);
            return setLabel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="carMaster"></param>
        /// <returns></returns>
        public CarLabel CreateCarLabel(CarMaster carMaster) {
            CarLabel carLabel = new(carMaster);
            AttachLabelEvents(carLabel);
            Controls.Add(carLabel, 0, 2);
            return carLabel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="number">StaffLabelの番号(0～3)</param>
        /// <param name="staffMaster"></param>
        /// <returns></returns>
        public StaffLabel CreateStaffLabel(int number, StaffMaster staffMaster) {
            /*
             * PurposeFlagによって最大人数を決定する
             */
            int maxCount = PurposeFlag ? 4 : 2;
            StaffLabel staffLabel = new(staffMaster);
            AttachLabelEvents(staffLabel);
            Controls.Add(staffLabel, number / 2, (number % 2) + 3);
            return staffLabel;
        }

        /// <summary>
        /// StaffLabelを作成する
        /// </summary>
        /// <param name="listStaffMaster"></param>
        /// <returns></returns>
        public List<StaffLabel> CreateStaffLabel(List<StaffMaster?> listStaffMaster) {
            List<StaffLabel> staffLabels = new();
            /*
             * PurposeFlagによって最大人数を決定する
             */
            int maxCount = PurposeFlag ? 4 : 2;

            for(int i = 0; i < Math.Min(listStaffMaster.Count, maxCount); i++) {
                StaffMaster? staffMaster = listStaffMaster[i];
                if(staffMaster is null)
                    continue;
                StaffLabel staffLabel = new(staffMaster);
                staffLabel.StaffOccupation = staffMaster.Occupation;
                AttachLabelEvents(staffLabel);
                Controls.Add(staffLabel, i / 2, (i % 2) + 3);
                staffLabels.Add(staffLabel);
            }
            return staffLabels;
        }

        /// <summary>
        /// SetLabelを取得する
        /// </summary>
        /// <returns>SetLabel/Null</returns>
        public SetLabel? GetSetLabel() {
            return Controls.OfType<SetLabel>().FirstOrDefault(x => GetColumn(x) == 0 && GetRow(x) == 1);
        }

        /// <summary>
        /// CarLabelを取得する
        /// </summary>
        /// <returns>CarLabel/Null</returns>
        public CarLabel? GetCarLabel() {
            return Controls.OfType<CarLabel>().FirstOrDefault(x => GetColumn(x) == 0 && GetRow(x) == 2);
        }

        /// <summary>
        /// StaffLabelを取得する
        /// </summary>
        /// <param name="index">０～３</param>
        /// <returns>StaffLabel/Null</returns>
        public StaffLabel? GetStaffLabel(int index) {
            return GetControlFromPosition(index / 2, (index % 2) + 3) as StaffLabel;
        }

        //----------------------------------------------------------------------------------
        //
        // Event
        //
        //----------------------------------------------------------------------------------

        protected override void OnCellPaint(TableLayoutCellPaintEventArgs e) {
            // セルの矩形を取得
            Rectangle rectangle = e.CellBounds;
            // 少し内側に縮める（線が太く見えないように）
            rectangle.Inflate(-1, -1);
            if(VehicleDispatchFlag) {
                switch(e.Column) {
                    case 0: // １列目
                        switch(e.Row) {
                            case 3: // StaffLabel(1人目)
                                if(NumberOfPeople >= 1)
                                    ControlPaint.DrawBorder(e.Graphics, rectangle, Color.Black, ButtonBorderStyle.Dotted);          // StaffLabel1の枠線
                                break;
                            case 4: // StaffLabel(2人目)
                                if(NumberOfPeople >= 2)
                                    ControlPaint.DrawBorder(e.Graphics, rectangle, Color.Gray, ButtonBorderStyle.Dotted);           // StaffLabel2の枠線
                                break;
                        }
                        break;
                    case 1: // ２列目
                        switch(e.Row) {
                            case 3: // StaffLabel(3人目)
                                if(NumberOfPeople >= 3)
                                    ControlPaint.DrawBorder(e.Graphics, rectangle, Color.Gray, ButtonBorderStyle.Dotted);           // StaffLabel3の枠線
                                break;
                            case 4: // StaffLabel(4人目)
                                if(NumberOfPeople >= 4)
                                    ControlPaint.DrawBorder(e.Graphics, rectangle, Color.Gray, ButtonBorderStyle.Dotted);           // StaffLabel4の枠線
                                break;
                        }
                        break;
                }
            }
            /*
             * H_SetControlの外枠を描画する
             */
            using Pen pen = new(Color.Gray, 2);
            if(MouseEnterFlag) {
                if(PurposeFlag) {
                    e.Graphics.DrawRectangle(pen, new Rectangle(1, Constants.CellDummyHeight + 1, (Constants.CellWidth * 2) - 2, (Constants.CellHeight * 4) - 2));
                } else {
                    e.Graphics.DrawRectangle(pen, new Rectangle(1, Constants.CellDummyHeight + 1, Constants.CellWidth - 2, (Constants.CellHeight * 4) - 2));
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ContextMenuStripOpened(object sender, EventArgs e) {
            SetControl_ContextMenuStripOpened.Invoke(sender, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ToolStripMenuItemClick(object sender, EventArgs e) {
            SetControl_ToolStripMenuItemClick.Invoke(sender, e);
        }

        /// <summary>
        /// スクロールに使用
        /// 配下にある各LabelのEventを受け入れ 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseDown(object sender, MouseEventArgs e) {
            SetControl_MouseDown.Invoke(sender, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseClick(object sender, MouseEventArgs e) {
            SetControl_MouseClick.Invoke(sender, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseDoubleClick(object sender, MouseEventArgs e) {
            SetControl_MouseDoubleClick.Invoke(sender, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseEnter(object sender, EventArgs e) {
            MouseEnterFlag = true;
            Invalidate();                                       // コントロールの再描画を要求する
            SetControl_MouseEnter.Invoke(this, e);              // デリゲートを呼び出す
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseLeave(object sender, EventArgs e) {
            MouseEnterFlag = false;
            Invalidate();                                       // コントロールの再描画を要求する
            SetControl_MouseLeave.Invoke(this, e);              // デリゲートを呼び出す
        }

        /// <summary>
        /// スクロールに使用
        /// 配下にある各LabelのEventを受け入れ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseMove(object sender, MouseEventArgs e) {
            SetControl_MouseMove.Invoke(sender, e);
        }

        /// <summary>
        /// スクロールに使用
        /// 配下にある各LabelのEventを受け入れ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseUp(object sender, MouseEventArgs e) {
            SetControl_MouseUp.Invoke(sender, e);
        }

        /// <summary>
        /// DragEnter
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnDragEnter(object? sender, DragEventArgs e) {
            /*
             * ドラッグされているControlを取得する
             */
            Control? dragControl = GetDragControl(e);
            /*
             * 対象Control以外は受付しない
             */
            if(dragControl is null) {
                e.Effect = DragDropEffects.None;
                return;
            }
            /*
             * DragDropの受付設定
             */
            e.Effect = dragControl switch {
                SetLabel => DragDropEffects.Move,
                CarLabel => DragDropEffects.Move,
                StaffLabel => DragDropEffects.Move,
                _ => DragDropEffects.None
            };
            /*
             * イベントを親Controlに通知する
             */
            SetControl_DragEnter.Invoke(dragControl, e);
        }

        /// <summary>
        /// ドラッグ アンド ドロップ操作中にマウス カーソルがコントロールの境界内を移動したときに発生します。
        /// Copy  :データがドロップ先にコピーされようとしている状態
        /// Move  :データがドロップ先に移動されようとしている状態
        /// Scroll:データによってドロップ先でスクロールが開始されようとしている状態、あるいは現在スクロール中である状態
        /// All   :上の3つを組み合わせたもの
        /// Link  :データのリンクがドロップ先に作成されようとしている状態
        /// None  :いかなるデータもドロップ先が受け付けようとしない状態
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnDragOver(object? sender, DragEventArgs e) {
            Control dragControl = GetDragControl(e)!;

            Point clientPoint = PointToClient(new Point(e.X, e.Y));
            Point cellPoint = GetCellPoint(clientPoint);
            bool isEmpty = IsEmptyCell(cellPoint);
            bool canDrop = dragControl switch {
                SetLabel => cellPoint.X == 0 && cellPoint.Y == 1 && isEmpty,
                CarLabel => cellPoint.X == 0 && cellPoint.Y == 2 && isEmpty,
                StaffLabel => (cellPoint.Y == 3 || cellPoint.Y == 4) && cellPoint.X >= 0 && cellPoint.X < ColumnCount && isEmpty,
                _ => false
            };
            e.Effect = canDrop ? DragDropEffects.Move : DragDropEffects.None;
            /*
             * BoardのDragOverイベントでDragLabelのイメージを表示するためにdragControlを渡す
             */
            SetControl_DragOver.Invoke(dragControl, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnDragDrop(object sender, DragEventArgs e) {
            Control dragControl = GetDragControl(e)!;

            if(dragControl is null)
                return;
            Point clientPoint = PointToClient(new Point(e.X, e.Y));
            Point cellPoint = GetCellPoint(clientPoint);
            bool isEmpty = IsEmptyCell(cellPoint);
            bool canDrop = dragControl switch {
                SetLabel => cellPoint.X == 0 && cellPoint.Y == 1 && isEmpty,
                CarLabel => cellPoint.X == 0 && cellPoint.Y == 2 && isEmpty,
                StaffLabel => (cellPoint.Y == 3 || cellPoint.Y == 4) && cellPoint.X >= 0 && cellPoint.X < ColumnCount && isEmpty,
                _ => false
            };
            if(!canDrop)
                return;

            // DropされたSetControlの情報を更新して親Controlに渡す
            SetControl_DragDrop.Invoke(this, new CustumDragDropEventArgs(dragControl.Parent!, (SetControl)sender, dragControl, cellPoint));
        }

        /// <summary>
        /// SetControl上のマウス座標からCell座標を取得する
        /// </summary>
        /// <param name="clientPoint"></param>
        /// <returns>Cell座標。範囲外の場合は(-1,-1)</returns>
        private Point GetCellPoint(Point clientPoint) {
            /*
             * SetControlの範囲外なら無効座標を返す
             */
            if(!ClientRectangle.Contains(clientPoint))
                return new Point(-1, -1);
            /*
             * Columnを取得する
             */
            int column = clientPoint.X / Constants.CellWidth;
            /*
             * Rowを取得する
             */
            int row = 0;
            if(clientPoint.Y >= Constants.CellDummyHeight) {
                row = ((clientPoint.Y - Constants.CellDummyHeight) / Constants.CellHeight) + 1;
            }
            /*
             * Cell範囲を確認する
             */
            if(column < 0 || column >= ColumnCount ||
               row < 0 || row >= RowCount) {
                return new Point(-1, -1);
            }
            return new Point(column, row);
        }

        /// <summary>
        /// CellにControlが配置されていないか確認する
        /// </summary>
        /// <param name="cellPoint"></param>
        /// <returns>true:空き false:使用中または無効座標</returns>
        private bool IsEmptyCell(Point cellPoint) {
            /*
             * 無効な座標の場合はfalse
             */
            if(cellPoint.X < 0 || cellPoint.X >= ColumnCount || cellPoint.Y < 0 || cellPoint.Y >= RowCount) {
                return false;
            }
            return GetControlFromPosition(cellPoint.X, cellPoint.Y) is null;
        }

        /// <summary>
        /// DragされているLabelControlを取得する
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        private Control? GetDragControl(DragEventArgs e) {
            if(e.Data is null)
                return null;
            return e.Data.GetData(typeof(SetLabel)) as Control
                ?? e.Data.GetData(typeof(CarLabel)) as Control
                ?? e.Data.GetData(typeof(StaffLabel)) as Control;
        }

        //----------------------------------------------------------------------------------
        //
        // ContextMenuStrip
        //
        //----------------------------------------------------------------------------------
        ContextMenuStrip contextMenuStrip = new();
        ToolStripMenuItem toolStripMenuItem00 = new("SetControlの形状");
        ToolStripMenuItem toolStripMenuItem00_0 = new("Single-SetControl");         // 子アイテム１
        ToolStripMenuItem toolStripMenuItem00_1 = new("Double-SetControl");         // 子アイテム２
        ToolStripMenuItem toolStripMenuItem01 = new("この組合せを本番としてマスター登録する");
        ToolStripMenuItem toolStripMenuItem02 = new("プロパティ");
        /// <summary>
        /// CreateContextMenuStrip
        /// </summary>
        private void CreateContextMenuStrip() {
            /*
             * ContextMenuStripを作成
             */
            contextMenuStrip.Name = "ContextMenuStripSetControl";
            contextMenuStrip.Opened += ContextMenuStripOpened!;
            ContextMenuStrip = contextMenuStrip;
            /*
             * ToolStripMenuItem(SetControlの形状)を作成
             */
            toolStripMenuItem00.Name = "ToolStripMenuItemCarVerification";
            toolStripMenuItem00.Click += ToolStripMenuItemClick!;
            contextMenuStrip.Items.Add(toolStripMenuItem00);
            /*
             * ToolStripMenuItem(子アイテム Single-SetControl)を作成
             */
            toolStripMenuItem00_0.Name = "ToolStripMenuItemSetControlSingle";
            toolStripMenuItem00_0.Click += ToolStripMenuItemClick!;
            toolStripMenuItem00.DropDownItems.Add(toolStripMenuItem00_0);
            contextMenuStrip.Items.Add(toolStripMenuItem00);
            /*
             * ToolStripMenuItem(子アイテム Double-SetControl)を作成
             */
            toolStripMenuItem00_1.Name = "ToolStripMenuItemSetControlDouble";
            toolStripMenuItem00_1.Click += ToolStripMenuItemClick!;
            toolStripMenuItem00.DropDownItems.Add(toolStripMenuItem00_1);
            contextMenuStrip.Items.Add(toolStripMenuItem00);
            /*
             * スペーサー
             */
            contextMenuStrip.Items.Add(new ToolStripSeparator());
            /*
             * Head/Bodyマスターへ登録する
             */
            toolStripMenuItem01.Name = "ToolStripMenuItemSetControlMasteRecord";
            toolStripMenuItem01.Click += ToolStripMenuItemClick!;
            contextMenuStrip.Items.Add(toolStripMenuItem01);
            /*
             * プロパティ
             */
            toolStripMenuItem02.Name = "ToolStripMenuItemSetControlProperty";
            toolStripMenuItem02.Click += ToolStripMenuItemClick!;
            contextMenuStrip.Items.Add(toolStripMenuItem02);
        }

        //----------------------------------------------------------------------------------
        //
        // アクセサー
        //
        //----------------------------------------------------------------------------------
        /// <summary>
        /// SetControlに割り当てられたVehicleDispatchDetailを取得または設定します。
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public VehicleDispatchDetail? VehicleDispatchDetail {
            get => _vehicleDispatchDetail;
            set => _vehicleDispatchDetail = value;
        }
        /// <summary>
        /// コントロールのCell番号を取得または設定します。
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public int SetControlIndex {
            get => _setControlIndex;
            set => _setControlIndex = value;
        }
        /// <summary>
        /// 配車割当の有無を取得または設定します。
        /// true:配車割当あり false:配車割当なし
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public bool VehicleDispatchFlag {
            get => _vehicleDispatchFlag;
            set => _vehicleDispatchFlag = value;
        }
        /// <summary>
        /// SetControlの形状を取得または設定します。
        /// True:Double False:Single
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public bool PurposeFlag {
            get => _purposeFlag;
            set => _purposeFlag = value;
        }
        /// <summary>
        /// SetControlに割り当てられた人数を取得または設定します。
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public int NumberOfPeople {
            get => _numberOfPeople;
            set => _numberOfPeople = value;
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

        //----------------------------------------------------------------------------------
        //
        // Eventの付け替え処理
        //
        //----------------------------------------------------------------------------------
        public void AttachLabelEvents(Control control) {
            switch(control) {
                case SetLabel setLabel:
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
            Debug.WriteLine("SetControlでEventを追加しました");
        }
        public void DetachLabelEvents(Control control) {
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
                    break;
            }
            Debug.WriteLine("SetControlでEventを削除しました");
        }
    }
}
