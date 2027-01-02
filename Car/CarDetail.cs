/*
 * 2026-12-31
 */
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;

using Dao;

using Entity;

using Microsoft.EntityFrameworkCore;

using RisControls;

using Vo;

namespace Car {
    public partial class CarDetail : Form {
        /*
         * アクセサー
         */
        private Form _parentForm;
        private LoginSession _loginSession;
        private int? _carCode;
        private RsPdfView[] _rsPdfViews = new RsPdfView[4];                             // 4つの PdfViewer（車検証 / 自動車検査証記録事項 / 自賠責(古い証明書) / 自賠責(新しい証明書)）
        private bool _newFlag;
        /*
         * Entity
         */
        List<ClassificationMaster>? _listClassificationMaster;
        List<ManagedSpaceMaster>? _listManagedSpaceMaster;
        List<ShapeMaster>? _listShapeMaster;
        List<ManufacturerMaster>? _listManufacturerMaster;
        List<CarKindMaster>? _listCarKindMaster;
        List<OtherMaster>? _listOtherMaster;

        public CarDetail(Form parentForm, LoginSession loginSession, int? carCode = null) {
            /*
             * アクセサー
             */
            _parentForm = parentForm;
            _loginSession = loginSession;
            _carCode = carCode;
            _newFlag = carCode is null;
            /*
             * InitializeControls
             */
            InitializeComponent();
            /*
             * MenuStrip
             */
            List<string> listString = new() {"ToolStripMenuItemFile",                   // ファイル
                                             "ToolStripMenuItemExit",                   // 終了
                                             "ToolStripMenuItemPrint",                  // 印刷
                                             "ToolStripMenuItemPrintA4CarDetail",
                                             "ToolStripMenuItemHelp"};                  // ヘルプ
            RsMenuStrip1.ChangeEnable(listString);
            RsMenuStrip1.Event_RsMenuStrip_ToolStripMenuItemClick += ToolStripMenuItemClick!;


            RsStatusStrip1.SetDetailText("初期化に成功しました");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void CarDetail_Load(object sender, EventArgs e) {
            try {
                using AppDbContext db = new();
                _listClassificationMaster = await db.ClassificationMaster.AsNoTracking().ToListAsync();
                _listManagedSpaceMaster = await db.ManagedSpaceMaster.AsNoTracking().ToListAsync();
                _listShapeMaster = await db.ShapeMaster.AsNoTracking().ToListAsync();
                _listManufacturerMaster = await db.ManufacturerMaster.AsNoTracking().ToListAsync();
                _listCarKindMaster = await db.CarKindMaster.AsNoTracking().ToListAsync();
                _listOtherMaster = await db.OtherMaster.AsNoTracking().ToListAsync();
                /*
                 * コントロールの初期化
                 */
                InitializeControls();
                /*
                 * 新規登録 / 修正
                 */
                if(_carCode is not null) {
                    await LoadCarMasterAsync(_carCode.Value);
                } else {
                    await SetNewCarCodeAsync();
                }

            } catch(Exception ex) {
                MessageBox.Show(ex.ToString());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="carCode"></param>
        /// <returns></returns>
        private async Task LoadCarMasterAsync(int carCode) {
            try {
                using AppDbContext db = new();
                CarMaster? carMaster = await db.CarMaster.AsNoTracking()
                                                         .FirstOrDefaultAsync(x => x.CarCode == carCode);
                if(carMaster is null) {
                    MessageBox.Show("車両データがありません。");
                    return;
                }
                SetControlsValue(carMaster);
                RsStatusStrip1.SetDetailText("車両データを取得しました");

            } catch(Exception ex) {
                MessageBox.Show($"車両データの取得に失敗しました。\n{ex.Message}");
            }
        }

        /// <summary>
        /// 新規車両コードを設定する
        /// </summary>
        private async Task SetNewCarCodeAsync() {
            /*
             * 現在の最大車両コード＋１
             */
            using AppDbContext db = new();
            int maxCarCode = await db.CarMaster.MaxAsync(x => (int?)x.CarCode) ?? 0;
            RsTextBoxCarCode.Text = (maxCarCode + 1).ToString();
            RsStatusStrip1.SetDetailText("新規車両コードを取得しました");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ToolStripMenuItemClick(object sender, EventArgs e) {
            switch(((ToolStripMenuItem)sender).Name) {
                /* A4印刷 */
                case "ToolStripMenuItemPrintA4CarDetail":
                    PrintA4();
                    break;
                /* 終了 */
                case "ToolStripMenuItemExit":
                    Close();
                    break;
            }
        }

        /// <summary>
        /// 車両情報の登録・更新
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void RsButtonUpdate_Click(object sender, EventArgs e) {
            try {
                /*
                 * 入力内容をCarMasterに変換
                 */
                CarMaster carMaster = GetControlsValue();
                using AppDbContext db = new();
                /*
                 * SQL Serverの現在日時を取得する
                 */
                DateTime serverNow = await SqlServerDateTime.GetNowAsync(db);

                if(NewFlag) {
                    /*
                     * 新規登録
                     */
                    carMaster.InsertPcName = LoginSession.DisplayName;
                    carMaster.InsertYmdHms = serverNow;
                    carMaster.DeleteFlag = false;
                    db.CarMaster.Add(carMaster);

                } else {
                    /*
                     * 更新対象を取得
                     */
                    CarMaster? carMasterDb = await db.CarMaster.FirstOrDefaultAsync(x => x.CarCode == carMaster.CarCode && !x.DeleteFlag);
                    if(carMasterDb is null) {
                        MessageBox.Show("更新対象の車両データが存在しません。", "確認", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    /*
                     * 入力内容を既存データに反映
                     */
                    db.Entry(carMasterDb).CurrentValues.SetValues(carMaster);
                    /*
                     * 更新情報
                     */
                    carMasterDb.UpdatePcName = LoginSession.DisplayName;
                    carMasterDb.UpdateYmdHms = serverNow;
                }
                /*
                 * DBに保存
                 */
                await db.SaveChangesAsync();
                RsStatusStrip1.SetDetailText("車両情報を登録・更新しました");
                MessageBox.Show("車両情報を登録・更新しました。", "完了", MessageBoxButtons.OK, MessageBoxIcon.Information);
            } catch(Exception ex) {
                MessageBox.Show($"車両情報の登録・更新に失敗しました。\r\n{ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// コントロール初期化する
        /// </summary>
        private void InitializeControls() {
            /*
             * システム情報
             */
            RsTextBoxCarCode.SetEmpty();                                                                                                                    // 車両コード
            RsTextBoxRegistrationNumber.SetEmpty();                                                                                                         // 車両ナンバー
            RsTextBoxDoorNumber.SetEmpty();                                                                                                                 // ドア番号
            RsCheckBoxEmergencyVehicleFlag.Checked = false;                                                                                                 // 緊急車両
            RsDateTimeEmergencyVehicleDate.SetClear();                                                                                                      // 緊急車両登録期限
            RsComboBoxRegistrationNumber1.DisplayEmpty();                                                                                                   // 車両ナンバー１
            RsTextBoxRegistrationNumber2.SetEmpty();                                                                                                        // 車両ナンバー２
            RsTextBoxRegistrationNumber3.SetEmpty();                                                                                                        // 車両ナンバー３
            RsTextBoxRegistrationNumber4.SetEmpty();                                                                                                        // 車両ナンバー４
            RsComboBoxClassificationCode.SetItems(_listClassificationMaster!, x => x.Name);                                                                 // 分類名(ComboBoxに初期値をセット)
            RsComboBoxManagedSpace.SetItems(_listManagedSpaceMaster!, x => x.Name);                                                                         // 車庫地(ComboBoxに初期値をセット)
            RsComboBoxDisguiseKind1.DisplayEmpty();                                                                                                         // 仮装の名称(システム表示)
            RsComboBoxDisguiseKind2.DisplayEmpty();                                                                                                         // 仮装の名称(事故報告書)
            RsComboBoxDisguiseKind3.DisplayEmpty();                                                                                                         // 仮装の名称(整備工場等)
            RsCheckBoxDigitalTachographFlag.Checked = false;                                                                                                // デジタコ装着フラグ
            RsComboBoxModel.DisplayEmpty();                                                                                                                 // デジタコ機種
            RsCheckBoxCameraFront.Checked = false;                                                                                                          // 前方カメラ
            RsCheckBoxCameraBack.Checked = false;                                                                                                           // 後方カメラ
            RsCheckBoxCameraLeftBack.Checked = false;                                                                                                       // 左後方カメラ
            RsCheckBoxCameraRightBack.Checked = false;                                                                                                      // 右後方カメラ
            RsCheckBoxCameraLeftUnder.Checked = false;                                                                                                      // 左下方位カメラ
            RsCheckBoxRoomCamera.Checked = false;                                                                                                           // 室内カメラ
            RsCheckBoxRoomMic.Checked = false;                                                                                                              // 室内マイク
            RsCheckBoxCameraCanopy.Checked = false;                                                                                                         // カメラ天蓋
            /*
             * １．基本情報
             */
            RsTextBoxVehicleNumber.SetEmpty();                                                                                                              // 車台番号
            RsDateTimeRegistrationDate.SetClear();                                                                                                          // 登録年月日/交付年月日
            RsDateTimeFirstRegistrationDate.SetClear();                                                                                                     // 初度登録年月
            RsDateTimeExpirationDate.SetClear();                                                                                                            // 有効期限の満了する日
            /*
             * ２．所有者・使用者情報
             */
            RsComboBoxOwnerName.DisplayEmpty();                                                                                                             // 所有者の氏名又は名称
            RsComboBoxOwnerAddress.DisplayEmpty();                                                                                                          // 所有者の住所
            RsComboBoxUserName.DisplayEmpty();                                                                                                              // 使用者の氏名又は名称
            RsComboBoxUserAddress.DisplayEmpty();                                                                                                           // 使用者の住所
            RsComboBoxBaseAddress.DisplayEmpty();                                                                                                           // 使用の本拠の位置
            /*
             * ３．車両詳細情報
             */
            RsComboBoxManufacturerCode.SetItems(_listManufacturerMaster!, x => x.Name);                                                                     // 車名
            RsTextBoxVersion.SetEmpty();                                                                                                                    // 型式
            RsTextBoxMotorVersion.SetEmpty();                                                                                                               // 原動機の型式
            RsComboBoxCarKindCode.SetItems(_listCarKindMaster!, x => x.Name);                                                                               // 自動車の種別
            RsComboBoxCarUse.DisplayEmpty();                                                                                                                // 用途
            RsComboBoxOtherCode.SetItems(_listOtherMaster!, x => x.Name);                                                                                   // 自家用・事業用の別
            RsComboBoxShapeCode.SetItems(_listShapeMaster!, x => x.Name);                                                                                   // 車体の形状
            RsNumericUpDownCapacity.Value = 0;                                                                                                              // 乗車定員
            RsNumericUpDownMaximumLoadCapacity.Value = 0;                                                                                                   // 最大積載量
            RsNumericUpDownVehicleWeight.Value = 0;                                                                                                         // 車両重量
            RsNumericUpDownTotalVehicleWeight.Value = 0;                                                                                                    // 車両総重量
            RsNumericUpDownLength.Value = 0;                                                                                                                // 長さ
            RsNumericUpDownWidth.Value = 0;                                                                                                                 // 幅
            RsNumericUpDownHeight.Value = 0;                                                                                                                // 高さ 
            RsNumericUpDownFfAxisWeight.Value = 0;                                                                                                          // 前前軸重
            RsNumericUpDownFrAxisWeight.Value = 0;                                                                                                          // 前後軸重
            RsNumericUpDownRfAxisWeight.Value = 0;                                                                                                          // 後前軸重
            RsNumericUpDownRrAxisWeight.Value = 0;                                                                                                          // 後後軸重
            RsNumericUpDownTotalDisplacement.Value = 0;                                                                                                     // 総排気量又は定格出力
            RsComboBoxTypesOfFuel.DisplayEmpty();                                                                                                           // 燃料の種類
            RsTextBoxVersionDesignateNumber.SetEmpty();                                                                                                     // 型式指定番号
            RsTextBoxCategoryDistinguishNumber.SetEmpty();                                                                                                  // 類別区分番号
            RsTextBoxRemarks.SetEmpty();                                                                                                                    // 備考
            TabPage[] tabPages = { TabPage1, TabPage2, TabPage3, TabPage4 };                                                                                // PDF 表示エリア
            for(int i = 0; i < tabPages.Length; i++) {                                                                                                      // 4つの RsPdfView を生成して TabPage に配置
                _rsPdfViews[i] = new(true);
                _rsPdfViews[i].Tag = i;
                tabPages[i].Controls.Add(_rsPdfViews[i]);
            }
            RsStatusStrip1.SetDetailText("Controlを初期化しました");
        }

        /// <summary>
        /// コントロールに値をセットする
        /// </summary>
        /// <param name="carMaster"></param>
        private void SetControlsValue(CarMaster carMaster) {
            /*
             * システム情報
             */
            RsTextBoxCarCode.Text = carMaster.CarCode.ToString("#####");                                                                                    // 車両コード
            RsTextBoxRegistrationNumber.Text = carMaster.RegistrationNumber;                                                                                // 車両ナンバー
            RsTextBoxDoorNumber.Text = carMaster.DoorNumber.ToString("###");                                                                                // ドア番号
            RsCheckBoxEmergencyVehicleFlag.Checked = carMaster.EmergencyVehicleFlag;                                                                        // 緊急車両
            RsDateTimeEmergencyVehicleDate.SetValueJp(carMaster.EmergencyVehicleDate);                                                                      // 緊急車両登録期限
            RsComboBoxRegistrationNumber1.Text = carMaster.RegistrationNumber1;                                                                             // 車両ナンバー１
            RsTextBoxRegistrationNumber2.Text = carMaster.RegistrationNumber2;                                                                              // 車両ナンバー２
            RsTextBoxRegistrationNumber3.Text = carMaster.RegistrationNumber3;                                                                              // 車両ナンバー３
            RsTextBoxRegistrationNumber4.Text = carMaster.RegistrationNumber4;                                                                              // 車両ナンバー４
            RsComboBoxClassificationCode.SelectedIndex = _listClassificationMaster!.FindIndex(x => x.Code == carMaster.ClassificationCode);                 // 分類名(ComboBoxに初期値をセット)
            RsComboBoxManagedSpace.SelectedIndex = _listManagedSpaceMaster!.FindIndex(x => x.Code == carMaster.GarageCode);                                 // 車庫地(ComboBoxに初期値をセット)
            RsComboBoxDisguiseKind1.Text = carMaster.DisguiseKind1;                                                                                         // 仮装の名称(システム表示)
            RsComboBoxDisguiseKind2.Text = carMaster.DisguiseKind2;                                                                                         // 仮装の名称(事故報告書)
            RsComboBoxDisguiseKind3.Text = carMaster.DisguiseKind3;                                                                                         // 仮装の名称(整備工場等)
            RsCheckBoxDigitalTachographFlag.Checked = carMaster.DigitalTachographFlag;                                                                      // デジタコ装着フラグ
            RsComboBoxModel.Text = carMaster.DigitalTachographType;                                                                                         // デジタコ機種
            RsCheckBoxCameraFront.Checked = carMaster.CameraFront;                                                                                          // 前方カメラ
            RsCheckBoxCameraBack.Checked = carMaster.CameraBack;                                                                                            // 後方カメラ
            RsCheckBoxCameraLeftBack.Checked = carMaster.CameraLeftBack;                                                                                    // 左後方カメラ
            RsCheckBoxCameraRightBack.Checked = carMaster.CameraRightBack;                                                                                  // 右後方カメラ
            RsCheckBoxCameraLeftUnder.Checked = carMaster.CameraLeftUnder;                                                                                  // 左下方位カメラ
            RsCheckBoxRoomCamera.Checked = carMaster.RoomCamera;                                                                                            // 室内カメラ
            RsCheckBoxRoomMic.Checked = carMaster.RoomMic;                                                                                                  // 室内マイク
            RsCheckBoxCameraCanopy.Checked = carMaster.CameraCanopy;                                                                                        // カメラ天蓋
            /*
             * １．基本情報
             */
            RsTextBoxVehicleNumber.Text = carMaster.VehicleNumber;                                                                                          // 車台番号
            RsDateTimeRegistrationDate.SetValueJp(carMaster.RegistrationDate);                                                                              // 登録年月日/交付年月日
            RsDateTimeFirstRegistrationDate.SetValueJp(carMaster.FirstRegistrationDate);                                                                    // 初度登録年月
            RsDateTimeExpirationDate.SetValueJp(carMaster.ExpirationDate);                                                                                  // 有効期限の満了する日
            /*
             * ２．所有者・使用者情報
             */
            RsComboBoxOwnerName.Text = carMaster.OwnerName;                                                                                                 // 所有者の氏名又は名称
            RsComboBoxOwnerAddress.Text = carMaster.OwnerAddress;                                                                                           // 所有者の住所
            RsComboBoxUserName.Text = carMaster.UserName;                                                                                                   // 使用者の氏名又は名称
            RsComboBoxUserAddress.Text = carMaster.UserAddress;                                                                                             // 使用者の住所
            RsComboBoxBaseAddress.Text = carMaster.BaseAddress;                                                                                             // 使用の本拠の位置
            /*
             * ３．車両詳細情報
             */
            RsComboBoxManufacturerCode.Text = _listManufacturerMaster?.FirstOrDefault(m => m.Code == carMaster.ManufacturerCode)?.Name;                     // 車名
            RsTextBoxVersion.Text = carMaster.Version;                                                                                                      // 型式
            RsTextBoxMotorVersion.Text = carMaster.MotorVersion;                                                                                            // 原動機の型式
            RsComboBoxCarKindCode.Text = _listCarKindMaster?.FirstOrDefault(m => m.Code == carMaster.CarKindCode)?.Name;                                    // 自動車の種別
            RsComboBoxCarUse.Text = carMaster.CarUse.ToString();                                                                                            // 用途
            RsComboBoxOtherCode.Text = _listOtherMaster?.FirstOrDefault(m => m.Code == carMaster.OtherCode)?.Name;                                          // 自家用・事業用の別
            RsComboBoxShapeCode.Text = _listShapeMaster?.FirstOrDefault(m => m.Code == carMaster.ShapeCode)?.Name;                                          // 車体の形状
            RsNumericUpDownCapacity.Value = carMaster.Capacity;                                                                                             // 乗車定員
            RsNumericUpDownMaximumLoadCapacity.Value = carMaster.MaximumLoadCapacity;                                                                       // 最大積載量
            RsNumericUpDownVehicleWeight.Value = carMaster.VehicleWeight;                                                                                   // 車両重量
            RsNumericUpDownTotalVehicleWeight.Value = carMaster.TotalVehicleWeight;                                                                         // 車両総重量
            RsNumericUpDownLength.Value = carMaster.Length;                                                                                                 // 長さ
            RsNumericUpDownWidth.Value = carMaster.Width;                                                                                                   // 幅
            RsNumericUpDownHeight.Value = carMaster.Height;                                                                                                 // 高さ 
            RsNumericUpDownFfAxisWeight.Value = carMaster.FfAxisWeight;                                                                                     // 前前軸重
            RsNumericUpDownFrAxisWeight.Value = carMaster.FrAxisWeight;                                                                                     // 前後軸重
            RsNumericUpDownRfAxisWeight.Value = carMaster.RfAxisWeight;                                                                                     // 後前軸重
            RsNumericUpDownRrAxisWeight.Value = carMaster.RrAxisWeight;                                                                                     // 後後軸重
            RsNumericUpDownTotalDisplacement.Value = carMaster.TotalDisplacement;                                                                           // 総排気量又は定格出力
            RsComboBoxTypesOfFuel.Text = carMaster.TypesOfFuel;                                                                                             // 燃料の種類
            RsTextBoxVersionDesignateNumber.Text = carMaster.VersionDesignateNumber;                                                                        // 型式指定番号
            RsTextBoxCategoryDistinguishNumber.Text = carMaster.CategoryDistinguishNumber;                                                                  // 類別区分番号
            RsTextBoxRemarks.Text = carMaster.Remarks;                                                                                                      // 備考
            _rsPdfViews[0].SetPdfViewToBytes(carMaster.VehicleInspectionCertificatePicture);
            _rsPdfViews[1].SetPdfViewToBytes(carMaster.RecordDetailsPicture);
            _rsPdfViews[2].SetPdfViewToBytes(carMaster.CompulsoryAutomobileLiabilityInsuranceOld);
            _rsPdfViews[3].SetPdfViewToBytes(carMaster.CompulsoryAutomobileLiabilityInsuranceNew);

            RsStatusStrip1.SetDetailText("SetMasterの読込に成功しました");
        }

        /// <summary>
        /// Controlの値をCarMasterへセットする
        /// </summary>
        /// <returns></returns>
        private CarMaster GetControlsValue() {
            CarMaster carMaster = new();
            /*
             * システム情報
             */
            carMaster.CarCode = string.IsNullOrWhiteSpace(RsTextBoxCarCode.Text) ? 0 : Convert.ToInt32(RsTextBoxCarCode.Text);                              // 車両コード
            carMaster.RegistrationNumber = RsTextBoxRegistrationNumber.Text;                                                                                // 車両ナンバー
            carMaster.DoorNumber = string.IsNullOrWhiteSpace(RsTextBoxDoorNumber.Text) ? 0 : Convert.ToInt32(RsTextBoxDoorNumber.Text);                     // ドア番号
            carMaster.EmergencyVehicleFlag = RsCheckBoxEmergencyVehicleFlag.Checked;                                                                        // 緊急車両
            carMaster.EmergencyVehicleDate = RsDateTimeEmergencyVehicleDate.GetValue();                                                                     // 緊急車両登録期限
            carMaster.RegistrationNumber1 = RsComboBoxRegistrationNumber1.Text;                                                                             // 車両ナンバー１
            carMaster.RegistrationNumber2 = RsTextBoxRegistrationNumber2.Text;                                                                              // 車両ナンバー２
            carMaster.RegistrationNumber3 = RsTextBoxRegistrationNumber3.Text;                                                                              // 車両ナンバー３
            carMaster.RegistrationNumber4 = RsTextBoxRegistrationNumber4.Text;                                                                              // 車両ナンバー４
            carMaster.ClassificationCode = _listClassificationMaster!.FirstOrDefault(x => x.Name == RsComboBoxClassificationCode.Text)?.Code ?? 99;         // 分類コード
            carMaster.GarageCode = _listManagedSpaceMaster!.FirstOrDefault(x => x.Name == RsComboBoxManagedSpace.Text)?.Code ?? 0;                          // 車庫地コード
            carMaster.DisguiseKind1 = RsComboBoxDisguiseKind1.Text;                                                                                         // 仮装の名称(システム表示)
            carMaster.DisguiseKind2 = RsComboBoxDisguiseKind2.Text;                                                                                         // 仮装の名称(事故報告書)
            carMaster.DisguiseKind3 = RsComboBoxDisguiseKind3.Text;                                                                                         // 仮装の名称(整備工場等)
            carMaster.DigitalTachographFlag = RsCheckBoxDigitalTachographFlag.Checked;                                                                      // デジタコ装着フラグ
            carMaster.DigitalTachographType = RsComboBoxModel.Text;                                                                                         // デジタコ機種
            carMaster.CameraFront = RsCheckBoxCameraFront.Checked;                                                                                          // 前方カメラ
            carMaster.CameraBack = RsCheckBoxCameraBack.Checked;                                                                                            // 後方カメラ
            carMaster.CameraLeftBack = RsCheckBoxCameraLeftBack.Checked;                                                                                    // 左後方カメラ
            carMaster.CameraRightBack = RsCheckBoxCameraRightBack.Checked;                                                                                  // 右後方カメラ
            carMaster.CameraLeftUnder = RsCheckBoxCameraLeftUnder.Checked;                                                                                  // 左下方カメラ
            carMaster.RoomCamera = RsCheckBoxRoomCamera.Checked;                                                                                            // 室内カメラ
            carMaster.RoomMic = RsCheckBoxRoomMic.Checked;                                                                                                  // 室内マイク
            carMaster.CameraCanopy = RsCheckBoxCameraCanopy.Checked;                                                                                        // カメラ天蓋
            /*
             * １．基本情報
             */
            carMaster.VehicleNumber = RsTextBoxVehicleNumber.Text;                                                                                          // 車台番号
            carMaster.RegistrationDate = RsDateTimeRegistrationDate.GetValue();                                                                             // 登録年月日/交付年月日
            carMaster.FirstRegistrationDate = RsDateTimeFirstRegistrationDate.GetValue();                                                                   // 初度登録年月
            carMaster.ExpirationDate = RsDateTimeExpirationDate.GetValue();                                                                                 // 有効期限の満了する日
            /*
             * ２．所有者・使用者情報
             */
            carMaster.OwnerName = RsComboBoxOwnerName.Text;                                                                                                 // 所有者の氏名又は名称
            carMaster.OwnerAddress = RsComboBoxOwnerAddress.Text;                                                                                           // 所有者の住所
            carMaster.UserName = RsComboBoxUserName.Text;                                                                                                   // 使用者の氏名又は名称
            carMaster.UserAddress = RsComboBoxUserAddress.Text;                                                                                             // 使用者の住所
            carMaster.BaseAddress = RsComboBoxBaseAddress.Text;                                                                                             // 使用の本拠の位置
            /*
             * ３．車両詳細情報
             */
            carMaster.ManufacturerCode = _listManufacturerMaster!.FirstOrDefault(x => x.Name == RsComboBoxManufacturerCode.Text)?.Code ?? 99;               // メーカーコード
            carMaster.Version = RsTextBoxVersion.Text;                                                                                                      // 型式
            carMaster.MotorVersion = RsTextBoxMotorVersion.Text;                                                                                            // 原動機の型式
            carMaster.CarKindCode = _listCarKindMaster!.FirstOrDefault(x => x.Name == RsComboBoxCarKindCode.Text)?.Code ?? 99;                              // 自動車の種別コード
            carMaster.CarUse = RsComboBoxCarUse.Text;                                                                                                       // 用途
            carMaster.OtherCode = _listOtherMaster!.FirstOrDefault(x => x.Name == RsComboBoxOtherCode.Text)?.Code ?? 99;                                    // 自家用・事業用コード
            carMaster.ShapeCode = _listShapeMaster!.FirstOrDefault(x => x.Name == RsComboBoxShapeCode.Text)?.Code ?? 99;                                    // 車体の形状コード
            carMaster.Capacity = RsNumericUpDownCapacity.Value;                                                                                             // 乗車定員
            carMaster.MaximumLoadCapacity = RsNumericUpDownMaximumLoadCapacity.Value;                                                                       // 最大積載量
            carMaster.VehicleWeight = RsNumericUpDownVehicleWeight.Value;                                                                                   // 車両重量
            carMaster.TotalVehicleWeight = RsNumericUpDownTotalVehicleWeight.Value;                                                                         // 車両総重量
            carMaster.Length = RsNumericUpDownLength.Value;                                                                                                 // 長さ
            carMaster.Width = RsNumericUpDownWidth.Value;                                                                                                   // 幅
            carMaster.Height = RsNumericUpDownHeight.Value;                                                                                                 // 高さ
            carMaster.FfAxisWeight = RsNumericUpDownFfAxisWeight.Value;                                                                                     // 前前軸重
            carMaster.FrAxisWeight = RsNumericUpDownFrAxisWeight.Value;                                                                                     // 前後軸重
            carMaster.RfAxisWeight = RsNumericUpDownRfAxisWeight.Value;                                                                                     // 後前軸重
            carMaster.RrAxisWeight = RsNumericUpDownRrAxisWeight.Value;                                                                                     // 後後軸重
            carMaster.TotalDisplacement = RsNumericUpDownTotalDisplacement.Value;                                                                           // 総排気量又は定格出力
            carMaster.TypesOfFuel = RsComboBoxTypesOfFuel.Text;                                                                                             // 燃料の種類
            carMaster.VersionDesignateNumber = RsTextBoxVersionDesignateNumber.Text;                                                                        // 型式指定番号
            carMaster.CategoryDistinguishNumber = RsTextBoxCategoryDistinguishNumber.Text;                                                                  // 類別区分番号
            carMaster.Remarks = RsTextBoxRemarks.Text;                                                                                                      // 備考
            /*
             * PDF画像
             */
            carMaster.VehicleInspectionCertificatePicture = _rsPdfViews[0].GetPdfBytes();
            carMaster.RecordDetailsPicture = _rsPdfViews[1].GetPdfBytes();
            carMaster.CompulsoryAutomobileLiabilityInsuranceOld = _rsPdfViews[2].GetPdfBytes();
            carMaster.CompulsoryAutomobileLiabilityInsuranceNew = _rsPdfViews[3].GetPdfBytes();

            return carMaster;
        }

        /// <summary>
        /// RsTextBoxRegistrationNumberを作成する
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RsComboBox_SelectedIndexChanged(object sender, EventArgs e) {
            RsTextBoxRegistrationNumber.Text = SetRsTextBoxRegistrationNumber();
        }

        /// <summary>
        /// RsTextBoxRegistrationNumberを作成する
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RsTextBox_TextChanged(object sender, EventArgs e) {
            RsTextBoxRegistrationNumber.Text = SetRsTextBoxRegistrationNumber();
        }

        /// <summary>
        /// RsTextBoxRegistrationNumberを作成する
        /// </summary>
        /// <returns></returns>
        private string SetRsTextBoxRegistrationNumber() {
            return string.Concat(RsComboBoxRegistrationNumber1.Text, RsTextBoxRegistrationNumber2.Text, RsTextBoxRegistrationNumber3.Text, RsTextBoxRegistrationNumber4.Text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CarDetail_FormClosing(object sender, FormClosingEventArgs e) {

        }

        private void PrintA4() {
            try {
                /*
                 * 車検証のBitmapを取得
                 */
                using Bitmap? bitmapViewVehicleCertificate = _rsPdfViews[0].GetPageImage(0, 300);
                /*
                 * 自動車検査証記録事項のBitmapを取得
                 */
                using Bitmap? bitmapVehicleCertificateDetails = _rsPdfViews[1].GetPageImage(0, 300);
                /*
                 * 画像の存在確認
                 */
                if(bitmapViewVehicleCertificate is null || bitmapVehicleCertificateDetails is null) {
                    MessageBox.Show("車検証等を取得できません。", "印刷エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                /*
                 * 車検証の余白を除去
                 */
                using Bitmap trimmedFront = RsPdfView.TrimWhiteMargin(bitmapViewVehicleCertificate);
                /*
                 * 車検証の実寸(mm)
                 */
                const float cardWidthMm = 85.6f;
                const float cardHeightMm = 54.0f;
                /*
                 * 印刷位置(mm)
                 */
                const float marginTopMm = 10.0f;
                /*
                 * 印刷ドキュメント
                 */
                using PrintDocument printDocument = new();
                /*
                 * A4用紙
                 */
                printDocument.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169);
                /*
                 * 縦向き
                 */
                printDocument.DefaultPageSettings.Landscape = false;
                /*
                 * 余白なし
                 */
                printDocument.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
                /*
                 * 用紙余白を原点にする
                 */
                printDocument.OriginAtMargins = true;
                /*
                 * カラー印刷
                 */
                printDocument.DefaultPageSettings.Color = true;
                /*
                 * ページ番号
                 */
                int pageNumber = 0;
                /*
                 * 印刷処理
                 */
                printDocument.PrintPage += (sender, e) => {
                    if(e.Graphics is null) {
                        e.HasMorePages = false;
                        return;
                    }
                    /*
                     * 描画単位をmmに設定
                     */
                    e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                    /*
                     * 高品質描画
                     */
                    e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    e.Graphics.SmoothingMode = SmoothingMode.HighQuality;
                    /*
                     * 表面：車検証
                     */
                    if(pageNumber == 0) {
                        /*
                         * A4用紙の上部中央に配置
                         */
                        RectangleF frontBounds = new((210.0f - cardWidthMm) / 2.0f, marginTopMm, cardWidthMm, cardHeightMm);
                        /*
                         * 車検証を印刷
                         */
                        DrawImageFit(e.Graphics, trimmedFront, frontBounds);
                        /*
                         * 裏面へ
                         */
                        pageNumber++;
                        e.HasMorePages = true;
                    } else {
                        /*
                         * 裏面：自動車検査証記録事項
                         */
                        RectangleF backBounds = new(0, 0, 210.0f, 297.0f);
                        /*
                         * A4全面に印刷
                         */
                        DrawImageFit(e.Graphics, bitmapVehicleCertificateDetails, backBounds);
                        /*
                         * 印刷終了
                         */
                        e.HasMorePages = false;
                    }
                };
                /*
                 * 印刷ダイアログ
                 */
                using PrintDialog printDialog = new() {
                    Document = printDocument,
                    UseEXDialog = true
                };
                /*
                 * キャンセルされた場合
                 */
                if(printDialog.ShowDialog(this) != DialogResult.OK)
                    return;
                /*
                 * 両面印刷の確認
                 */
                if(!printDocument.PrinterSettings.CanDuplex) {
                    MessageBox.Show("選択されたプリンターは両面印刷に対応していません。", "印刷エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                /*
                 * 長辺とじ両面印刷
                 */
                printDocument.PrinterSettings.Duplex = Duplex.Vertical;
                /*
                 * カラー印刷
                 */
                printDocument.PrinterSettings.DefaultPageSettings.Color = true;
                /*
                 * 印刷実行
                 */
                printDocument.Print();

            } catch(Exception ex) {
                MessageBox.Show($"印刷中にエラーが発生しました。\r\n{ex.Message}", "印刷エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 画像の縦横比を維持して指定領域内に描画する
        /// </summary>
        /// <param name="graphics">描画先</param>
        /// <param name="image">描画画像</param>
        /// <param name="bounds">描画領域(mm)</param>
        private static void DrawImageFit(Graphics graphics, Image image, RectangleF bounds) {

            /*
             * 縦横比を計算
             */
            float imageRatio = (float)image.Width / image.Height;
            float boundsRatio = bounds.Width / bounds.Height;

            float width;
            float height;

            /*
             * 描画サイズを決定
             */
            if(imageRatio > boundsRatio) {
                width = bounds.Width;
                height = width / imageRatio;
            } else {
                height = bounds.Height;
                width = height * imageRatio;
            }

            /*
             * 中央配置
             */
            float x = bounds.X + ((bounds.Width - width) / 2);
            float y = bounds.Y + ((bounds.Height - height) / 2);

            /*
             * 描画
             */
            graphics.DrawImage(
                image,
                new RectangleF(x, y, width, height)
            );
        }

        //----------------------------------------------------------------------------------
        //
        // アクセサー
        //
        //----------------------------------------------------------------------------------
        /// <summary>
        /// 
        /// </summary>
        [Category("RisSoft")]
        [Browsable(false)]
        [Description("")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Form ParentForm1 {
            get => _parentForm;
            set => _parentForm = value;
        }
        /// <summary>
        /// 
        /// </summary>
        [Category("RisSoft")]
        [Browsable(false)]
        [Description("")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public LoginSession LoginSession {
            get => _loginSession;
            set => _loginSession = value;
        }
        /// <summary>
        /// 
        /// </summary>
        [Category("RisSoft")]
        [Browsable(false)]
        [Description("")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? CarCode {
            get => _carCode;
            set => _carCode = value;
        }
        /// <summary>
        /// true:新規登録 / false:修正
        /// </summary>
        [Category("RisSoft")]
        [Browsable(false)]
        [Description("")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool NewFlag {
            get => _newFlag;
            set => _newFlag = value;
        }
    }
}
