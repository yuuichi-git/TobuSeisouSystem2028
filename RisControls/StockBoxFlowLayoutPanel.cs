/*
 * 2026-11-25
 */
using Entity;

namespace RisControls {
    public partial class StockBoxFlowLayoutPanel : FlowLayoutPanel {
        /*
         * デリゲート
         */
        public event EventHandler StockBoxPanel_ContextMenuStripOpened = delegate { };
        public event EventHandler StockBoxPanel_ToolStripMenuItemClick = delegate { };
        public event MouseEventHandler StockBoxPanel_MouseDown = delegate { };
        public event MouseEventHandler StockBoxPanel_MouseClick = delegate { };
        public event MouseEventHandler StockBoxPanel_MouseDoubleClick = delegate { };
        public event EventHandler StockBoxPanel_MouseEnter = delegate { };
        public event EventHandler StockBoxPanel_MouseLeave = delegate { };
        public event MouseEventHandler StockBoxPanel_MouseMove = delegate { };
        public event MouseEventHandler StockBoxPanel_MouseUp = delegate { };
        public event DragEventHandler StockBoxPanel_OnDragEnter = delegate { };
        public event DragEventHandler StockBoxPanel_OnDragOver = delegate { };
        public event DragEventHandler StockBoxPanel_OnDragDrop = delegate { };

        /// <summary>
        /// コンストラクター
        /// </summary>
        public StockBoxFlowLayoutPanel() {
            /* 
            * ダブルバッファリングを有効にする
            */
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            /*
             * InitializeContro
             */
            AllowDrop = true;
            AutoScroll = true;
            Dock = DockStyle.Fill;
            Margin = new Padding(0);
            Name = "StockBoxFlowLayoutPanel";
            Padding = new Padding(0);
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
        /// 配車先
        /// </summary>
        /// <param name="listSetMaster"></param>
        public void CreateSetLabels(List<SetMaster> listSetMaster) {
            Controls.AddRange(GetArraySetLabel(listSetMaster));
        }

        /// <summary>
        /// 車両
        /// </summary>
        /// <param name="listCarMaster"></param>
        public void CreateCarLabels(List<CarMaster> listCarMaster) {
            Controls.AddRange(GetArrayCarLabel(listCarMaster));
        }

        /// <summary>
        /// 従事者
        /// </summary>
        /// <param name="listStaffMaster"></param>
        /// <param name="key"></param>
        public void CreateStaffLabels(List<StaffMaster> listStaffMaster, string key) {
            Controls.AddRange(GetArrayStaffLabel(listStaffMaster, key));
        }

        /*
         * ①ArraySetLabelの配列を作成する
         */
        public SetLabel[] GetArraySetLabel(List<SetMaster> listSetMaster) {
            List<SetMaster> _listSetMaster = listSetMaster.Where(x => x.ClassificationCode >= 12).OrderBy(x => x.ClassificationCode).ThenBy(x => x.WordCode).ToList();
            SetLabel[] _arrayControl = new SetLabel[_listSetMaster.Count];
            int i = 0;
            foreach(SetMaster setMaster in _listSetMaster) {
                _arrayControl[i] = CreateOneSetLabel(setMaster);
                i++;
            }
            return _arrayControl;
        }
        /*
         * ②ArraySetLabelを作成する
         */
        public SetLabel CreateOneSetLabel(SetMaster setMaster) {
            SetLabel setLabel = new(setMaster);
            AttachLabelEvents(setLabel);
            return setLabel;
        }

        /*
         * ①ArrayCarLabelの配列を作成する
         */
        public CarLabel[] GetArrayCarLabel(List<CarMaster> listCarMaster) {
            List<CarMaster> _listCarMaster = listCarMaster.Where(x => x.DeleteFlag == false).OrderBy(x => x.DoorNumber).ThenBy(x => x.RegistrationNumber4).ToList();
            CarLabel[] _arrayControl = new CarLabel[_listCarMaster.Count];
            int i = 0;
            foreach(CarMaster carMaster in _listCarMaster) {
                _arrayControl[i] = CreateOneCarLabel(carMaster);
                i++;
            }
            return _arrayControl;
        }
        /*
         * ②ArrayCarLabelを作成する
         */
        public CarLabel CreateOneCarLabel(CarMaster carMaster) {
            CarLabel carLabel = new(carMaster);
            AttachLabelEvents(carLabel);
            return carLabel;
        }

        /*
         * ①ArrayStaffLabelの配列を作成する
         */
        public StaffLabel[] GetArrayStaffLabel(List<StaffMaster> listStaffMaster, string key) {
            List<StaffMaster> _listStaffMaster = listStaffMaster.Where(x => x.DeleteFlag == false).OrderBy(x => x.NameKana).ToList();
            switch(key) {
                case "RsButtonFullTime": // 社員
                    _listStaffMaster = _listStaffMaster.Where(x => (x.Belongs == 10 || x.Belongs == 11 || x.Belongs == 14 || x.Belongs == 15) && x.RetirementFlag == false).ToList();
                    break;
                case "RsButtonPartTime": // アルバイト
                    _listStaffMaster = _listStaffMaster.Where(x => x.Belongs == 12 && x.RetirementFlag == false).ToList();
                    break;
                case "RsButtonLongTime": // 長期
                    _listStaffMaster = _listStaffMaster.Where(x => x.Belongs == 22 && (x.JobForm == 20 || x.JobForm == 22) && x.RetirementFlag == false).ToList();
                    break;
                case "RsButtonShortTime": // 短期
                    _listStaffMaster = _listStaffMaster.Where(x => x.Belongs == 22 && (x.JobForm == 21 || x.JobForm == 23) && x.RetirementFlag == false).ToList();
                    break;
                case "RsButtonDispatch": // 派遣
                    _listStaffMaster = _listStaffMaster.Where(x => x.Belongs == 13 && x.RetirementFlag == false).ToList();
                    break;
            }

            int i = 0;
            StaffLabel[] _arrayControl = new StaffLabel[_listStaffMaster.Count];
            foreach(StaffMaster staffMaster in _listStaffMaster) {
                _arrayControl[i] = CreateOneStaffLabel(staffMaster);
                i++;
            }
            return _arrayControl;
        }
        /*
         * ②ArrayStaffLabelを作成する
         */
        public StaffLabel CreateOneStaffLabel(StaffMaster staffMaster) {
            StaffLabel staffLabel = new(staffMaster);
            AttachLabelEvents(staffLabel);
            return staffLabel;
        }

        /// <summary>
        /// SetControlを移動した場合のEventの付け替え処理
        /// </summary>
        /// <param name="control">SetLabel CarLabel StaffLabel</param>
        public void AttachLabelEvents(Control control) {
            switch(control) {
                case SetLabel setLabel:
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

        /// <summary>
        /// SetControlを移動した場合のEventの付け替え処理
        /// </summary>
        /// <param name="control">SetLabel CarLabel StaffLabel</param>
        public void DetachLabelEvents(Control control) {
            switch(control) {
                case SetLabel setLabel:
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
        }

        //----------------------------------------------------------------------------------
        //
        // Event
        //
        //----------------------------------------------------------------------------------
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pe"></param>
        protected override void OnPaint(PaintEventArgs pe) {
            base.OnPaint(pe);
        }

        private void ContextMenuStripOpened(object sender, EventArgs e) {
            StockBoxPanel_ContextMenuStripOpened.Invoke(sender, e);
        }

        private void ToolStripMenuItemClick(object sender, EventArgs e) {
            StockBoxPanel_ToolStripMenuItemClick.Invoke(sender, e);
        }

        private void OnMouseDown(object sender, MouseEventArgs e) {
            StockBoxPanel_MouseDown.Invoke(sender, e);
        }

        private void OnMouseClick(object sender, MouseEventArgs e) {
            StockBoxPanel_MouseClick.Invoke(sender, e);
        }

        private void OnMouseDoubleClick(object sender, MouseEventArgs e) {
            StockBoxPanel_MouseDoubleClick.Invoke(sender, e);
        }

        private void OnMouseEnter(object sender, EventArgs e) {
            StockBoxPanel_MouseEnter.Invoke(sender, e);
        }

        private void OnMouseLeave(object sender, EventArgs e) {
            StockBoxPanel_MouseLeave.Invoke(sender, e);
        }

        private void OnMouseMove(object sender, MouseEventArgs e) {
            StockBoxPanel_MouseMove.Invoke(sender, e);
        }

        private void OnMouseUp(object sender, MouseEventArgs e) {
            StockBoxPanel_MouseUp.Invoke(sender, e);
        }

        protected override void OnDragEnter(DragEventArgs e) {
            StockBoxPanel_OnDragEnter.Invoke(this, e);
        }

        protected override void OnDragOver(DragEventArgs e) {
            StockBoxPanel_OnDragOver.Invoke(this, e);
        }

        protected override void OnDragDrop(DragEventArgs e) {
            StockBoxPanel_OnDragDrop.Invoke(this, e);
        }
    }
}
