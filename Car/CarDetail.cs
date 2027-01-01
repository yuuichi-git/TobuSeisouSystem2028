/*
 * 2026-12-31
 */
using Dao;

using Entity;

using Microsoft.EntityFrameworkCore;

using RisControls;

using Vo;

namespace Car {
    public partial class CarDetail : Form {
        private RsPdfView[] _rsPdfViews = new RsPdfView[4];                             // 4つの PdfViewer（車検証 / 自動車検査証記録事項 / 自賠責(古い証明書) / 自賠責(新しい証明書)）
        /*
         * Entity
         */
        List<ClassificationMaster>? _listClassificationMaster;
        List<ManagedSpaceMaster>? _listManagedSpaceMaster;
        List<ShapeMaster>? _listShapeMaster;

        public CarDetail(Form parentForm, LoginSession? loginSession) {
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
        private void CarDetail_Load(object sender, EventArgs e) {
            try {
                using AppDbContext db = new();
                _listClassificationMaster = db.ClassificationMaster.AsNoTracking().ToList();
                _listManagedSpaceMaster = db.ManagedSpaceMaster.AsNoTracking().ToList();
                _listShapeMaster = db.ShapeMaster.AsNoTracking().ToList();
            } catch(Exception ex) {
                MessageBox.Show(ex.ToString());
            }
            
            InitializeControls();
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
                    //PrintA4();
                    break;
                /* 終了 */
                case "ToolStripMenuItemExit":
                    Close();
                    break;
            }
        }

        /// <summary>
        /// コントロール初期化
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
            RsComboBoxManufacturerCode.DisplayEmpty();                                                                                                      // 車名
            RsTextBoxVersion.SetEmpty();                                                                                                                    // 型式
            RsTextBoxMotorVersion.SetEmpty();                                                                                                               // 原動機の型式
            RsComboBoxCarKindCode.DisplayEmpty();                                                                                                           // 自動車の種別
            RsComboBoxCarUse.DisplayEmpty();                                                                                                                // 用途
            RsComboBoxOtherCode.DisplayEmpty();                                                                                                             // 自家用・事業用の別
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
        /// 
        /// </summary>
        /// <param name="setMaster"></param>
        private void SetControlsValue(CarMaster carMaster) {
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
            RsComboBoxManufacturerCode.DisplayEmpty();                                                                                                      // 車名
            RsTextBoxVersion.SetEmpty();                                                                                                                    // 型式
            RsTextBoxMotorVersion.SetEmpty();                                                                                                               // 原動機の型式
            RsComboBoxCarKindCode.DisplayEmpty();                                                                                                           // 自動車の種別
            RsComboBoxCarUse.DisplayEmpty();                                                                                                                // 用途
            RsComboBoxOtherCode.DisplayEmpty();                                                                                                             // 自家用・事業用の別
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
            RsStatusStrip1.SetDetailText("SetMasterの読込に成功しました");
        }

        private SetMaster GetControlsValue() {

            return new SetMaster();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CarDetail_FormClosing(object sender, FormClosingEventArgs e) {

        }

        //----------------------------------------------------------------------------------
        //
        // アクセサー
        //
        //----------------------------------------------------------------------------------


    }
}
