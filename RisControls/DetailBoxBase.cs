/*
 * 2026-11-30
 */
using System.ComponentModel;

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
            AutoScroll = true;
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
            //DragEnter += OnDragEnter!;
            //DragOver += OnDragOver!;
            //DragDrop += OnDragDrop!;
        }

        /// <summary>
        /// DetailBoxを作成する
        /// </summary>
        /// <param name="labelName"></param>
        public void CreateDetailBox(int code, string labelName) {
            DetailBox _detailBox = new(code,labelName);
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
        public DetailBox[] GetDetailBoxControls() {
            return Controls.OfType<DetailBox>().ToArray();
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
                List<Control> controls = new();                                             // 配置するControlを格納するリストを作成する
                foreach(VehicleDispatchDetailBox _vehicleDispatchDetailBox in _listVehicleDispatchDetailBox) {
                    if(setMasterMap.TryGetValue(_vehicleDispatchDetailBox.Code, out var setMaster))
                        controls.Add(new SetLabel(setMaster));
                    if(carMasterMap.TryGetValue(_vehicleDispatchDetailBox.Code, out var carMaster))
                        controls.Add(new CarLabel(carMaster));
                    if(staffMasterMap.TryGetValue(_vehicleDispatchDetailBox.Code, out var staffMaster))
                        controls.Add(new StaffLabel(staffMaster));
                }
                /*
                 * 作成したControlをDetailBoxに追加する
                 */
                detailBox.AddControl(controls);
            }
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

        private void OnDragDrop(object? sender, CustumDragDropEventArgs e) {
            DetailBoxBase_DragDrop.Invoke(sender, e);
        }

        protected override void OnClientSizeChanged(EventArgs e) {
            RefreshSize();
        }

        //----------------------------------------------------------------------------------
        //
        // アクセサー
        //
        //----------------------------------------------------------------------------------

        /// <summary>
        /// DetailBoxのサイズを調整する
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public void RefreshSize() {
            foreach(DetailBox detailBox in Controls.OfType<DetailBox>()) {
                detailBox.Width = ClientSize.Width;
            }
        }
    }
}
