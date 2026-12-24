/*
 * 2026-11-30
 */
using System.ComponentModel;
using System.Diagnostics;

using Common;

using Entity;

namespace RisControls {
    public partial class DetailBoxBase : FlowLayoutPanel {
        //----------------------------------------------------------------------------------
        //
        // delegate
        //
        //----------------------------------------------------------------------------------
        public event EventHandler DetailBoxBase_ContextMenuStripOpened = delegate { };
        public event EventHandler DetailBoxBase_ToolStripMenuItemClick = delegate { };
        public event MouseEventHandler DetailBoxBase_MouseClick = delegate { };
        public event MouseEventHandler DetailBoxBase_MouseDoubleClick = delegate { };
        public event MouseEventHandler DetailBoxBase_MouseDown = delegate { };
        public event EventHandler DetailBoxBase_MouseEnter = delegate { };
        public event EventHandler DetailBoxBase_MouseLeave = delegate { };
        public event MouseEventHandler DetailBoxBase_MouseMove = delegate { };
        public event MouseEventHandler DetailBoxBase_MouseUp = delegate { };
        public event DragEventHandler DetailBoxBase_DragEnter = delegate { };
        public event DragEventHandler DetailBoxBase_DragOver = delegate { };
        public event EventHandler<CustumDragDropEventArgs> DetailBoxBase_DragDrop = delegate { };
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

        /// <summary>
        /// コンストラクター
        /// </summary>
        public DetailBoxBase() {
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
             * DetailBoxの配置設定
             */
            FlowDirection = FlowDirection.TopDown; // 上から下へ配置
            WrapContents = false;                  // 折り返し禁止
            AutoScroll = true;                     // 縦スクロールを有効にする

            BackColor = SystemColors.Control;
            Dock = DockStyle.Fill;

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

        /// <summary>
        /// DetailBoxを作成する
        /// </summary>
        /// <param name="labelName"></param>
        public void CreateDetailBox(int code, string labelName) {
            DetailBox _detailBox = new(code, labelName);
            _detailBox.DetailBox_ContextMenuStripOpened += ContextMenuStripOpened!;
            _detailBox.DetailBox_ToolStripMenuItemClick += ToolStripMenuItemClick!;
            _detailBox.DetailBox_MouseDown += OnMouseDown!;
            _detailBox.DetailBox_MouseClick += OnMouseClick!;
            _detailBox.DetailBox_MouseDoubleClick += OnMouseDoubleClick!;
            _detailBox.DetailBox_MouseEnter += OnMouseEnter!;
            _detailBox.DetailBox_MouseLeave += OnMouseLeave!;
            _detailBox.DetailBox_MouseMove += OnMouseMove!;
            _detailBox.DetailBox_MouseUp += OnMouseUp!;
            _detailBox.DetailBox_DragEnter += OnDragEnter!;
            _detailBox.DetailBox_DragOver += OnDragOver!;
            _detailBox.DetailBox_DragDrop += OnDragDrop!;
            Controls.Add(_detailBox);
        }

        /// <summary>
        /// 全てのDetailBoxを取得する
        /// </summary>
        /// <returns>DetailBox[]</returns>
        public List<DetailBox> GetDetailBoxControls() {
            return Controls.OfType<DetailBox>().ToList();
        }
        /// <summary>
        /// 配置されている全てのSetLabelを取得する
        /// </summary>
        /// <returns></returns>
        public List<SetLabel> GetAllSetLabels() {
            return Controls.OfType<DetailBox>().SelectMany(x => x.GetControls().OfType<SetLabel>()).ToList();
        }
        /// <summary>
        /// 配置されている全てのCarLabelを取得する
        /// </summary>
        /// <returns></returns>
        public List<CarLabel> GetAllCarLabels() {
            return Controls.OfType<DetailBox>().SelectMany(x => x.GetControls().OfType<CarLabel>()).ToList();
        }
        /// <summary>
        /// 配置されている全てのStaffLabelを取得する
        /// </summary>
        /// <returns></returns>
        public List<StaffLabel> GetAllStaffLabels() {
            return Controls.OfType<DetailBox>().SelectMany(x => x.GetControls().OfType<StaffLabel>()).ToList();
        }

        /// <summary>
        /// 各DetailBoxにSetLabel/CarLabel/StaffLabelを配置する
        /// MapはVehicleDispatchBoardから渡される
        /// </summary>
        /// <param name="listVehicleDispatchDetailBox"></param>
        public void SetDetailBox(Dictionary<int, SetMaster> setMasterMap, Dictionary<int, CarMaster> carMasterMap, Dictionary<int, StaffMaster> staffMasterMap, List<VehicleDispatchDetailBox> listVehicleDispatchDetailBox) {
            /*
             * 配置されているDetailBoxの分類コードと、VehicleDispatchDetailBoxの分類コードを比較して一致するものを取得する
             */
            foreach(DetailBox detailBox in Controls.OfType<DetailBox>()) {
                List<VehicleDispatchDetailBox> _listVehicleDispatchDetailBox = listVehicleDispatchDetailBox.Where(x => x.ClassificationCode == detailBox.ClassificationCode).ToList();
                /*
                 * 一致するものがあれば、SetLabel/CarLabel/StaffLabelを作成する
                 */
                List<Control> controls = new(); // 配置するControlを格納するリストを作成する
                foreach(VehicleDispatchDetailBox vehicleDispatchDetailBox in _listVehicleDispatchDetailBox) {
                    switch(vehicleDispatchDetailBox.Type) {
                        case "SetLabel":        // セット
                            if(setMasterMap.TryGetValue(vehicleDispatchDetailBox.Code, out var setMaster)) {
                                SetLabel setLabel = new(setMaster);
                                controls.Add(setLabel);
                                /*
                                 * SetLabelのEventを紐づけする
                                 */
                                AttachLabelEvents(setLabel);
                            }
                            break;

                        case "CarLabel":        // 車両
                            if(carMasterMap.TryGetValue(vehicleDispatchDetailBox.Code, out var carMaster)) {
                                CarLabel carLabel = new(carMaster);
                                controls.Add(carLabel);
                                /*
                                 * CarLabelのEventを紐づけする
                                 */
                                AttachLabelEvents(carLabel);
                            }
                            break;

                        case "StaffLabel":      // 社員
                            if(staffMasterMap.TryGetValue(vehicleDispatchDetailBox.Code, out var staffMaster)) {
                                StaffLabel staffLabel = new(staffMaster);
                                controls.Add(staffLabel);
                                /*
                                 * StaffLabelのEventを紐づけする
                                 */
                                AttachLabelEvents(staffLabel);
                            }

                            break;
                    }
                }
                /*
                 * 作成したControlをDetailBoxに追加する
                 */
                detailBox.AddControl(controls);
            }

        }

        /// <summary>
        /// すべてのラベルを削除する
        /// </summary>
        public void RemoveAllLabels() {
            // 描画停止
            SendMessage(Handle, WM_SETREDRAW, false, 0);
            try {
                foreach(DetailBox detailBox in Controls.OfType<DetailBox>()) {
                    detailBox.RemoveAllLabels();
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
        }

        private void ContextMenuStripOpened(object sender, EventArgs e) {
            DetailBoxBase_ContextMenuStripOpened.Invoke(sender, e);
        }

        private void ToolStripMenuItemClick(object sender, EventArgs e) {
            DetailBoxBase_ToolStripMenuItemClick.Invoke(sender, e);
        }

        private void OnMouseDown(object sender, MouseEventArgs e) {
            DetailBoxBase_MouseDown.Invoke(sender, e);
        }

        private void OnMouseClick(object sender, MouseEventArgs e) {
            DetailBoxBase_MouseClick.Invoke(sender, e);
        }

        private void OnMouseDoubleClick(object sender, MouseEventArgs e) {
            DetailBoxBase_MouseDoubleClick.Invoke(sender, e);
        }

        private void OnMouseEnter(object sender, EventArgs e) {
            DetailBoxBase_MouseEnter.Invoke(sender, e);
        }

        private void OnMouseLeave(object sender, EventArgs e) {
            DetailBoxBase_MouseLeave.Invoke(sender, e);
        }

        private void OnMouseMove(object sender, MouseEventArgs e) {
            DetailBoxBase_MouseMove.Invoke(sender, e);
        }

        private void OnMouseUp(object sender, MouseEventArgs e) {
            DetailBoxBase_MouseUp.Invoke(sender, e);
        }

        private void OnDragEnter(object? sender, DragEventArgs e) {
            DetailBoxBase_DragEnter.Invoke(sender, e);
        }

        private void OnDragOver(object? sender, DragEventArgs e) {
            DetailBoxBase_DragOver.Invoke(sender, e);
        }

        /// <summary>
        /// DetailBoxBaseのサイズ変更後にレイアウトを更新する
        /// </summary>
        protected override void OnSizeChanged(EventArgs e) {
            base.OnSizeChanged(e);

            /*
             * ハンドルが作成されていない場合は処理しない
             */
            if(!IsHandleCreated)
                return;

            /*
             * サイズ変更処理が完了した後に実行する
             */
            BeginInvoke(new Action(() => {
                /*
                 * 破棄済みの場合は処理しない
                 */
                if(IsDisposed)
                    return;

                /*
                 * DetailBoxの幅を再計算する
                 */
                RefreshSize();

                /*
                 * 各DetailBoxの高さを再計算する
                 */
                foreach(DetailBox detailBox in Controls.OfType<DetailBox>()) {
                    /*
                     * Labelの折り返し位置を確定させる
                     */
                    detailBox.DetailBoxFlowLayoutPanel.PerformLayout();

                    /*
                     * 折り返し後の高さを計算する
                     */
                    detailBox.UpdateHeight();
                }

                /*
                 * DetailBoxBase全体の配置を更新する
                 */
                PerformLayout();

                /*
                 * 再描画する
                 */
                Invalidate();
            }));
        }

        /// <summary>
        /// DetailBoxFlowLayoutPanelに関わるEventはここでセット/解除すること
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnDragDrop(object? sender, CustumDragDropEventArgs e) {
            /*
             * Drop先のDetailBoxを取得する
             */
            if(sender is not DetailBox detailBox)
                return;
            /*
             * Drop先のDetailBoxFlowLayoutPanelを取得する
             */
            DetailBoxFlowLayoutPanel targetPanel = detailBox.DetailBoxFlowLayoutPanel;
            /*
             * DragされているControlを取得する
             */
            Control? dragControl = e.DragControl;
            if(dragControl is null)
                return;

            switch(e.SourceControl) {
                /*
                 * SetControlからの移動
                 */
                case SetControl setControl:
                    setControl.Controls.Remove(dragControl);
                    setControl.MouseEnterFlag = false;
                    setControl.DetachLabelEvents(dragControl);
                    AttachLabelEvents(dragControl);
                    detailBox.AddControl(dragControl);
                    DetailBoxBase_DragDrop.Invoke(this, new CustumDragDropEventArgs(setControl, targetPanel, dragControl, null));
                    break;
                /*
                 * StockBoxからの移動
                 */
                case StockBoxFlowLayoutPanel stockBoxFlowLayoutPanel:
                    stockBoxFlowLayoutPanel.Controls.Remove(dragControl);
                    stockBoxFlowLayoutPanel.Invalidate();
                    stockBoxFlowLayoutPanel.DetachLabelEvents(dragControl);
                    AttachLabelEvents(dragControl);
                    detailBox.AddControl(dragControl);
                    DetailBoxBase_DragDrop.Invoke(this, new CustumDragDropEventArgs(stockBoxFlowLayoutPanel, targetPanel, dragControl, null));
                    break;
                /*
                 * DetailBoxFlowLayoutPanelからの移動
                 */
                case DetailBoxFlowLayoutPanel detailBoxFlowLayoutPanel:
                    detailBoxFlowLayoutPanel.Controls.Remove(dragControl);
                    detailBoxFlowLayoutPanel.Invalidate();
                    DetachLabelEvents(dragControl);
                    AttachLabelEvents(dragControl);
                    detailBox.AddControl(dragControl);
                    DetailBoxBase_DragDrop.Invoke(this, new CustumDragDropEventArgs(detailBoxFlowLayoutPanel, targetPanel, dragControl, null));
                    break;

                default:
                    MessageBox.Show("dragControl.Parent が登録されていない。");
                    break;
            }
        }

        protected override void OnLayout(LayoutEventArgs e) {
            base.OnLayout(e);

            RefreshSize();
        }

        //----------------------------------------------------------------------------------
        //
        // アクセサー
        //
        //----------------------------------------------------------------------------------

        private bool _refreshSizeFlag = false;
        /// <summary>
        /// DetailBoxのサイズを調整する
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public void RefreshSize() {
            /*
             * サイズ変更処理が再帰的に呼び出されることを防止する
             */
            if(_refreshSizeFlag)
                return;

            _refreshSizeFlag = true;

            try {
                /*
                 * 使用可能な横幅を取得する
                 */
                int availableWidth = ClientSize.Width - Padding.Horizontal;

                /*
                 * 縦スクロールバーが表示されている場合は幅を差し引く
                 */
                if(VerticalScroll.Visible) {
                    availableWidth -= SystemInformation.VerticalScrollBarWidth;
                }

                /*
                 * 全てのDetailBoxの幅を先に更新する
                 */
                foreach(DetailBox detailBox in Controls.OfType<DetailBox>()) {
                    int newWidth = Math.Max(
                        1,
                        availableWidth - detailBox.Margin.Horizontal
                    );

                    if(detailBox.Width != newWidth) {
                        detailBox.Width = newWidth;
                    }
                }

                /*
                 * 幅の変更後にLabelの折り返しと高さを再計算する
                 */
                foreach(DetailBox detailBox in Controls.OfType<DetailBox>()) {
                    detailBox.DetailBoxFlowLayoutPanel.PerformLayout();
                    detailBox.UpdateHeight();
                }

                /*
                 * DetailBoxBaseの再配置はOnLayoutに任せる
                 */
            } finally {
                _refreshSizeFlag = false;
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
            Debug.WriteLine("DetailBoxBaseでEventを追加しました");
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
            Debug.WriteLine("DetailBoxBaseでEventを削除しました");
        }
    }
}
