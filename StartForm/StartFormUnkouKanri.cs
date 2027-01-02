/*
 * 2026-10-05
 */
using Car;

using Common;

using Dao;

using RisControls;

using Staff;

using VehicleDispatch;

using Vo;

namespace StartForm {
    public partial class StartFormUnkouKanri : Form {
        private readonly RsScreenForm _rsScreenForm = new();
        private Form _parentForm;
        private LoginSession? _loginSession;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="parentForm"></param>
        public StartFormUnkouKanri(Form parentForm, LoginSession? loginSession) {
            _parentForm = parentForm;
            _loginSession = loginSession;
            /*
             * InitializeControls
             */
            InitializeComponent();
            /*
             * MenuStrip
             */
            List<string> listString = new() {"ToolStripMenuItemFile",
                                             "ToolStripMenuItemExit",
                                             "ToolStripMenuItemHelp"};
            this.RsMenuStrip1.ChangeEnable(listString);
            this.RsMenuStrip1.Event_RsMenuStrip_ToolStripMenuItemClick += ToolStripMenuItem_Click;
            /*
             * StatusStrip
             */
            RsStatusStrip1.SetDetailText("Initialize");
        }

        /// <summary>
        /// ツールストリップメニュー項目がクリックされたときのイベントハンドラ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ToolStripMenuItem_Click(object? sender, EventArgs e) {
            if(sender is null)
                return;

            switch(((ToolStripMenuItem)sender).Name) {
                case "ToolStripMenuItemExit":
                    this.Close();
                    break;
                case "ToolStripMenuItemDataBaseLocal":
                    RsMenuStrip1.ToolStripMenuItemDataBaseLocalFlag = !((ToolStripMenuItem)sender).Checked;
                    break;
            }
        }

        private VehicleDispatchBoard? _vehicleDispatchBoard = null;
        private CarList? _carList = null;
        private StaffList? _staffList = null;

        /// <summary>
        /// ラベルがクリックされたときのイベントハンドラ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RsLabel_Click(object sender, EventArgs e) {
            switch(((RsLabel)sender).Name) {
                case "RsLabelVehicleDispatchBoardAdachi":
                    if(_vehicleDispatchBoard == null || _vehicleDispatchBoard.IsDisposed) {
                        _vehicleDispatchBoard = new VehicleDispatchBoard(this, _loginSession);
                        _rsScreenForm.SetPosition(Screen.FromPoint(Cursor.Position), _vehicleDispatchBoard);
                        _vehicleDispatchBoard.Show();
                    } else {
                        MessageBox.Show("既に起動しています", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    RsStatusStrip1.ClearDetailText();
                    break;

                case "RsLabelCarList":
                    if(_carList == null || _carList.IsDisposed) {
                        _carList = new CarList(this, _loginSession);
                        _rsScreenForm.SetPosition(Screen.FromPoint(Cursor.Position), _carList);
                        _carList.Show();
                    } else {
                        MessageBox.Show("既に起動しています", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    RsStatusStrip1.ClearDetailText();
                    break;

                case "RsLabelStaffList":
                    if(_staffList == null || _staffList.IsDisposed) {
                        _staffList = new StaffList(this, _loginSession);
                        _rsScreenForm.SetPosition(Screen.FromPoint(Cursor.Position), _staffList);
                        _staffList.Show();
                    } else {
                        MessageBox.Show("既に起動しています", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    RsStatusStrip1.ClearDetailText();
                    break;

                case "RsLabelVehicleDispatchBoardMisato":
                    if(_vehicleDispatchBoard == null || _vehicleDispatchBoard.IsDisposed) {
                        _vehicleDispatchBoard = new VehicleDispatchBoard(this, _loginSession);
                        _rsScreenForm.SetPosition(Screen.FromPoint(Cursor.Position), _vehicleDispatchBoard);
                        _vehicleDispatchBoard.Show();
                    } else {
                        MessageBox.Show("既に起動しています ", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    RsStatusStrip1.ClearDetailText();
                    break;

                default:
                    RsStatusStrip1.SetDetailText("この機能は未実装です");
                    break;
            }
        }

        /// <summary>
        /// マウスがラベルに入ったときのイベントハンドラ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RsLabel_MouseEnter(object sender, EventArgs e) {
            ((RsLabel)sender).ForeColor = Color.Red;
        }

        /// <summary>
        /// マウスがラベルから離れたときのイベントハンドラ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RsLabel_MouseLeave(object sender, EventArgs e) {
            ((RsLabel)sender).ForeColor = SystemColors.ControlText;
        }

        /// <summary>
        /// フォームがロードされたときのイベントハンドラ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void StartFormUnkouKanri_LoadAsync(object sender, EventArgs e) {
            /*
             * InitializeVoを作成
             */
            InitializeVo.ManagedSpaceCode = await ConnectionDiagnosticService.GetOfficeCodeByClientIpAsync();// 管理対象スペースの識別コードを取得または設定
            InitializeVo.Screen = (Screen)RsComboBoxMonitor1.SelectedValue!;

            Dictionary<string, string> dictionary = await ConnectionDiagnosticService.DiagnoseAsync();
            /*
             * クライアント情報を表示
             */
            RsLabelClientName.Text = dictionary["HOST_NAME()"];
            RsLabelClientIpAddress.Text = RsNetwork.GetLocalIPv4();
            RsLabelDefaultGateway.Text = RsNetwork.GetDefaultGateway();
            /*
             * 接続診断結果を表示（例：サーバー名やDB名など）
             */
            RsLabelServerName.Text = dictionary["@@SERVERNAME"];
            if(dictionary["HOST_NAME()"] == dictionary["@@SERVERNAME"]) {
                RsLabelServerIpAddress.Text = "(local)";
            } else {
                RsLabelServerIpAddress.Text = dictionary["SQL Server IP"];
            }
            RsLabelDbName.Text = dictionary["DB_NAME()"];
            RsLabelDbStatus.Text = dictionary["@@VERSION"];
        }

        /// <summary>
        /// フォームが閉じられたときのイベントハンドラ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void StartFormUnkouKanri_FormClosed(object sender, FormClosedEventArgs e) {
            _parentForm.Show();
        }
    }
}
