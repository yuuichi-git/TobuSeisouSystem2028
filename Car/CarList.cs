/*
 * c2026-12-29
 */
using System.ComponentModel;

using Common;

using Dao;

using Entity;

using FarPoint.Excel;
using FarPoint.Win.Spread;

using Microsoft.EntityFrameworkCore;

using Vo;

using Color = System.Drawing.Color;
using Font = System.Drawing.Font;

namespace Car {
    public partial class CarList : Form {
        /*
         * SPREADのColumnの番号
         */
        /// <summary>
        /// 車両コード
        /// </summary>
        private const int _colCarCode = 0;
        /// <summary>
        /// 緊急車両登録フラグ
        /// </summary>
        private const int _colEmergencyVehicle = 1;
        /// <summary>
        /// 緊急車両登録有効期限
        /// </summary>
        private const int _colEmergencyVehicleDate = 2;
        /// <summary>
        /// デジタコ機種
        /// </summary>
        private const int _colDigitalTachographType = 3;
        /// <summary>
        /// 自動車登録番号1
        /// </summary>
        private const int _colRegistrationNumber1 = 4;
        /// <summary>
        /// 自動車登録番号2(4桁の数字部分)
        /// </summary>
        private const int _colRegistrationNumber2 = 5;
        /// <summary>
        /// Door番号
        /// </summary>
        private const int _colDoorNumber = 6;
        /// <summary>
        /// 区分(雇上・区契・一般)
        /// </summary>
        private const int _colClassificationName = 7;
        /// <summary>
        /// 車庫地
        /// </summary>
        private const int _colGarageName = 8;
        /// <summary>
        /// 名称(配車パネル)
        /// </summary>
        private const int _colDisguiseKind_1 = 9;
        /// <summary>
        /// 登録年月日
        /// </summary>
        private const int _colRegistrationDate = 10;
        /// <summary>
        /// 初年度登録年月
        /// </summary>
        private const int _colFirstRegistrationDate = 11;
        /// <summary>
        /// 自動車の種類
        /// </summary>
        private const int _colCarKindName = 12;
        /// <summary>
        /// 用途
        /// </summary>
        private const int _colCarUse = 13;
        /// <summary>
        /// 自家用・事業用の別
        /// </summary>
        private const int _colOtherCode = 14;
        /// <summary>
        /// 車体の形状
        /// </summary>
        private const int _colShapeName = 15;
        /// <summary>
        /// 有効期限の満了する日
        /// </summary>
        private const int _colExpirationDate = 16;
        /// <summary>
        /// 備考
        /// </summary>
        private const int _colRemarks = 17;

        private Form _parentForm;
        private LoginSession? _loginSession;
        private int _spreadListTopRow = 0;

        private readonly RsScreenForm _rsScreenForm = new();
        private CarDetail? _carDetail = null;
        /*
         * Entity
         */
        private List<CarMaster> _listCarMaster = new();
        /*
         * Dictionary
         */
        private Dictionary<int, ClassificationMaster> _dictionaryClassification = new();
        private Dictionary<int, ManagedSpaceMaster> _dictionaryManagedSpaceMaster = new();
        private Dictionary<int, CarKindMaster> _dictionaryCarKindMaster = new();
        private Dictionary<int, string> _dictionaryOtherName = new() { { 10, "事業用" }, { 11, "自家用" } };
        private Dictionary<int, ShapeMaster> _dictionaryShapeMaster = new();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parentForm"></param>
        /// <param name="loginSession"></param>
        public CarList(Form parentForm, LoginSession? loginSession) {
            _parentForm = parentForm;
            _loginSession = loginSession;
            /*
             * InitializeControls
             */
            InitializeComponent();
            /*
             * MenuStrip
             */
            List<string> listString = new() {"ToolStripMenuItemFile",                                   // ファイル
                                             "ToolStripMenuItemExit",                                   // 修了
                                             "ToolStripMenuItemEdit",                                   // 編集
                                             "ToolStripMenuItemInsertNewRecord",                        // 新規レコード作成
                                             "ToolStripMenuItemExport",                                 // エクスポート
                                             "ToolStripMenuItemExportExcel",                            // Excel出力
                                             "ToolStripMenuItemHelp"};                                  // ヘルプ
            RsMenuStrip1.ChangeEnable(listString);
            RsMenuStrip1.Event_RsMenuStrip_ToolStripMenuItemOpened += ContextMenuStripOpened!;
            RsMenuStrip1.Event_RsMenuStrip_ToolStripMenuItemClick += ToolStripMenuItemClick!;
        }

        private void CarList_Load(object sender, EventArgs e) {
            try {
                using AppDbContext db = new();
                /*
                 * Dictionary
                 */
                List<ClassificationMaster> listClassificationMaster = db.ClassificationMaster.AsNoTracking().ToList();
                _dictionaryClassification = listClassificationMaster.ToDictionary(x => x.Code);
                List<ShapeMaster> listShapeMaster = db.ShapeMaster.AsNoTracking().ToList();
                _dictionaryShapeMaster = listShapeMaster.ToDictionary(x => x.Code);
                List<ManagedSpaceMaster> listManagedSpaceMaster = db.ManagedSpaceMaster.AsNoTracking().ToList();
                _dictionaryManagedSpaceMaster = listManagedSpaceMaster.ToDictionary(x => x.Code);
                List<CarKindMaster> listCarKindMaster = db.CarKindMaster.AsNoTracking().ToList();
                _dictionaryCarKindMaster = listCarKindMaster.ToDictionary(x => x.Code);

            } catch(Exception ex) {
                MessageBox.Show(ex.ToString());
            }

            InitializeSheetViewList(SheetViewList);
        }

        /// <summary>
        /// ContextMenuStripOpened
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ContextMenuStripOpened(object sender, EventArgs e) {
            /*
             * ここでMenuがOpenされた時の処理をする
             */

        }

        /// <summary>
        /// ToolStripMenuItemClick
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void ToolStripMenuItemClick(object sender, EventArgs e) {
            switch(((ToolStripMenuItem)sender).Name) {
                case "ToolStripMenuItemInsertNewRecord":

                    break;

                case "ToolStripMenuItemExportExcel":
                    //xlsx形式ファイルをエクスポートします
                    string fileName = string.Concat("車両台帳 ", DateTime.Now.ToString("MM月dd日"), "作成");
                    FpSpreadList.SaveExcel(new DirectryUtility().GetExcelDesktopPassXlsx(fileName), ExcelSaveFlags.UseOOXMLFormat | ExcelSaveFlags.SaveBothCustomRowAndColumnHeaders);
                    MessageBox.Show("デスクトップへエクスポートしました", "message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;

                case "ToolStripMenuItemExit":                                                                   // アプリケーションを終了する
                    this.Close();
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RsButton_Click(object sender, EventArgs e) {
            try {
                using AppDbContext db = new();
                _listCarMaster = db.CarMaster.AsNoTracking()
                                             .Select(x => new CarMaster {
                                                 CarCode = x.CarCode,
                                                 ClassificationCode = x.ClassificationCode,
                                                 RegistrationNumber = x.RegistrationNumber,
                                                 RegistrationNumber1 = x.RegistrationNumber1,
                                                 RegistrationNumber2 = x.RegistrationNumber2,
                                                 RegistrationNumber3 = x.RegistrationNumber3,
                                                 RegistrationNumber4 = x.RegistrationNumber4,
                                                 GarageCode = x.GarageCode,
                                                 DoorNumber = x.DoorNumber,
                                                 RegistrationDate = x.RegistrationDate,
                                                 FirstRegistrationDate = x.FirstRegistrationDate,
                                                 CarKindCode = x.CarKindCode,
                                                 DisguiseKind1 = x.DisguiseKind1,
                                                 DisguiseKind2 = x.DisguiseKind2,
                                                 DisguiseKind3 = x.DisguiseKind3,
                                                 CarUse = x.CarUse,
                                                 OtherCode = x.OtherCode,
                                                 ShapeCode = x.ShapeCode,
                                                 ManufacturerCode = x.ManufacturerCode,
                                                 Capacity = x.Capacity,
                                                 MaximumLoadCapacity = x.MaximumLoadCapacity,
                                                 VehicleWeight = x.VehicleWeight,
                                                 TotalVehicleWeight = x.TotalVehicleWeight,
                                                 VehicleNumber = x.VehicleNumber,
                                                 Length = x.Length,
                                                 Width = x.Width,
                                                 Height = x.Height,
                                                 FfAxisWeight = x.FfAxisWeight,
                                                 FrAxisWeight = x.FrAxisWeight,
                                                 RfAxisWeight = x.RfAxisWeight,
                                                 RrAxisWeight = x.RrAxisWeight,
                                                 Version = x.Version,
                                                 MotorVersion = x.MotorVersion,
                                                 TotalDisplacement = x.TotalDisplacement,
                                                 TypesOfFuel = x.TypesOfFuel,
                                                 VersionDesignateNumber = x.VersionDesignateNumber,
                                                 CategoryDistinguishNumber = x.CategoryDistinguishNumber,
                                                 OwnerName = x.OwnerName,
                                                 OwnerAddress = x.OwnerAddress,
                                                 UserName = x.UserName,
                                                 UserAddress = x.UserAddress,
                                                 BaseAddress = x.BaseAddress,
                                                 ExpirationDate = x.ExpirationDate,
                                                 Remarks = x.Remarks,
                                                 //CompulsoryAutomobileLiabilityInsuranceOld = x.CompulsoryAutomobileLiabilityInsuranceOld,
                                                 //CompulsoryAutomobileLiabilityInsuranceNew = x.CompulsoryAutomobileLiabilityInsuranceNew,
                                                 //VehicleInspectionCertificatePicture = x.VehicleInspectionCertificatePicture,
                                                 //RecordDetailsPicture = x.RecordDetailsPicture,
                                                 EmergencyVehicleFlag = x.EmergencyVehicleFlag,
                                                 EmergencyVehicleDate = x.EmergencyVehicleDate,
                                                 DigitalTachographFlag = x.DigitalTachographFlag,
                                                 DigitalTachographType = x.DigitalTachographType,
                                                 //CameraFront = x.CameraFront,
                                                 //CameraBack = x.CameraBack,
                                                 //CameraLeftBack = x.CameraLeftBack,
                                                 //CameraRightBack = x.CameraRightBack,
                                                 //CameraLeftUnder = x.CameraLeftUnder,
                                                 //CameraRoomMic = x.CameraRoomMic,
                                                 //CameraCanopy = x.CameraCanopy,
                                                 //InsertPcName = x.InsertPcName,
                                                 //InsertYmdHms = x.InsertYmdHms,
                                                 //UpdatePcName = x.UpdatePcName,
                                                 //UpdateYmdHms = x.UpdateYmdHms,
                                                 //DeletePcName = x.DeletePcName,
                                                 //DeleteYmdHms = x.DeleteYmdHms,
                                                 DeleteFlag = x.DeleteFlag
                                             })
                                             .ToList();
            } catch(Exception ex) {
                MessageBox.Show(ex.ToString());
            }

            if(RsCheckBoxDelete.Checked) {
                _listCarMaster = _listCarMaster.ToList();
            } else {
                _listCarMaster = _listCarMaster.Where(x => x.DeleteFlag == false).ToList();
            }

            SheetView sheetView = SheetViewList;
            FpSpreadList.SuspendLayout();                                                                                                                                       // 非活性化
            SpreadListTopRow = FpSpreadList.GetViewportTopRow(0);                                                                                                               // 先頭行（列）インデックスを取得
            if(sheetView.Rows.Count > 0)                                                                                                                                        // Rowを削除する
                sheetView.RemoveRows(0, sheetView.Rows.Count);

            int i = 0;
            foreach(CarMaster carMaster in _listCarMaster.OrderBy(x => x.RegistrationNumber4)) {
                sheetView.Rows.Add(i, 1);
                sheetView.RowHeader.Columns[0].Label = (i + 1).ToString();                                                                                                      // Rowヘッダ
                sheetView.Rows[i].Height = 22;                                                                                                                                  // Rowの高さ
                sheetView.Rows[i].Resizable = false;                                                                                                                            // RowのResizableを禁止
                sheetView.Rows[i].ForeColor = !carMaster.DeleteFlag ? Color.Black : Color.Red;                                                                                  // 削除済レコードは赤色で表示する

                sheetView.Cells[i, _colCarCode].Value = carMaster.CarCode;
                sheetView.Cells[i, _colEmergencyVehicle].Value = carMaster.EmergencyVehicleFlag;
                if(carMaster.EmergencyVehicleFlag) {                                                                                                                            // 緊急車両登録期限
                    sheetView.Cells[i, _colEmergencyVehicleDate].ForeColor = carMaster.EmergencyVehicleDate.Date < DateTime.Now.Date ? Color.Red : Color.Black;
                    sheetView.Cells[i, _colEmergencyVehicleDate].Value = carMaster.EmergencyVehicleDate.Date;
                }
                if(carMaster.DigitalTachographFlag) {                                                                                                                           // デジタコ機種
                    sheetView.Cells[i, _colDigitalTachographType].Text = carMaster.DigitalTachographType;
                } else {
                    sheetView.Cells[i, _colDigitalTachographType].Text = string.Empty;
                }
                sheetView.Cells[i, _colRegistrationNumber1].Text = string.Concat(carMaster.RegistrationNumber1, carMaster.RegistrationNumber2, carMaster.RegistrationNumber3);
                sheetView.Cells[i, _colRegistrationNumber2].Text = carMaster.RegistrationNumber4.ToString();
                sheetView.Cells[i, _colDoorNumber].Text = carMaster.DoorNumber.ToString("###");
                sheetView.Cells[i, _colClassificationName].Text = _dictionaryClassification[carMaster.ClassificationCode].Name;
                sheetView.Cells[i, _colGarageName].Text = _dictionaryManagedSpaceMaster[carMaster.GarageCode].Name;
                sheetView.Cells[i, _colDisguiseKind_1].Text = carMaster.DisguiseKind1;
                sheetView.Cells[i, _colRegistrationDate].Value = carMaster.RegistrationDate.Date;
                sheetView.Cells[i, _colFirstRegistrationDate].Value = carMaster.FirstRegistrationDate.Date;
                sheetView.Cells[i, _colCarKindName].Text = _dictionaryCarKindMaster[carMaster.CarKindCode].Name;
                sheetView.Cells[i, _colCarUse].Text = carMaster.CarUse;
                sheetView.Cells[i, _colOtherCode].Text = _dictionaryOtherName[carMaster.OtherCode];
                sheetView.Cells[i, _colShapeName].Text = _dictionaryShapeMaster[carMaster.ShapeCode].Name;
                sheetView.Cells[i, _colExpirationDate].ForeColor = carMaster.ExpirationDate.Date < DateTime.Now.Date ? Color.Red : Color.Black;
                sheetView.Cells[i, _colExpirationDate].Value = carMaster.ExpirationDate.Date;
                sheetView.Cells[i, _colRemarks].Text = carMaster.Remarks;
                sheetView.Rows[i].Tag = carMaster.CarCode;
                i++;
            }
            FpSpreadList.SetViewportTopRow(0, SpreadListTopRow);                                                                                                                // 先頭行（列）インデックスをセット

            FpSpreadList.ResumeLayout();                                                                                                                                        // 活性化
            this.RsStatusStrip1.SetDetailText(string.Concat(" ", i, " 件"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FpSpreadList_CellDoubleClick(object sender, CellClickEventArgs e) {
            if(e.ColumnHeader || e.RowHeader)
                return;                                                                                 // ヘッダーがクリックされた場合
            /*
             * CarDetailフォームを開く
             */
            if(_carDetail == null || _carDetail.IsDisposed) {
                _carDetail = new CarDetail(this, _loginSession);
                _rsScreenForm.SetPosition(Screen.FromPoint(Cursor.Position), _carDetail);
                _carDetail.Show(this);
            } else {
                MessageBox.Show("すでに起動しています", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sheetView">対象となるSheetView</param>
        /// <returns></returns>
        private SheetView InitializeSheetViewList(SheetView sheetView) {
            FpSpreadList.AllowDragDrop = false;                                                         // DrugDropを禁止する
            FpSpreadList.PaintSelectionHeader = false;                                                  // ヘッダの選択状態をしない
            FpSpreadList.TabStrip.DefaultSheetTab.Font = new Font("Yu Gothic UI", 9);
            FpSpreadList.TabStripPolicy = TabStripPolicy.Never;                                         // シートタブを非表示
            sheetView.AlternatingRows.Count = 2;                                                        // 行スタイルを２行単位とします
            sheetView.AlternatingRows[0].BackColor = Color.WhiteSmoke;                                  // 1行目の背景色を設定します
            sheetView.AlternatingRows[1].BackColor = Color.White;                                       // 2行目の背景色を設定します
            sheetView.ColumnHeader.Rows[0].Height = 30;                                                 // Columnヘッダの高さ
            sheetView.GrayAreaBackColor = Color.White;
            sheetView.HorizontalGridLine = new GridLine(GridLineType.None);
            sheetView.RowHeader.Columns[0].Font = new Font("Yu Gothic UI", 9);                          // 行ヘッダのFont
            sheetView.RowHeader.Columns[0].Width = 50;                                                  // 行ヘッダの幅を変更します
            sheetView.VerticalGridLine = new GridLine(GridLineType.Flat, Color.LightGray);
            sheetView.RemoveRows(0, sheetView.Rows.Count);
            return sheetView;
        }

        private void CarList_FormClosing(object sender, FormClosingEventArgs e) {

        }

        //----------------------------------------------------------------------------------
        //
        // アクセサー
        //
        //----------------------------------------------------------------------------------

        /// <summary>
        /// SheetViewの最上位行を保持
        /// </summary>
        [Category("RisSoft")]
        [Browsable(false)]
        [Description("")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SpreadListTopRow {
            get => _spreadListTopRow;
            set => _spreadListTopRow = value;
        }
    }
}
