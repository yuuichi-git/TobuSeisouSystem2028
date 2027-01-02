/*
 * 2027-01-01
 */
using System.ComponentModel;

using Common;

using Dao;

using Entity;

using FarPoint.Excel;
using FarPoint.Win.Spread;

using Microsoft.EntityFrameworkCore;

using Vo;

namespace Staff {
    public partial class StaffList : Form {
        /*
         * SPREADのColumnの番号
         */
        /// <summary>
        /// コード
        /// </summary>
        private const int _colStaffCode = 0;
        /// <summary>
        /// 役職又は所属
        /// </summary>
        private const int _colBelongs = 1;
        /// <summary>
        /// 雇用形態
        /// </summary>
        private const int _colJobForm = 2;
        /// <summary>
        /// 職種
        /// </summary>
        private const int _colOccupation = 3;
        /// <summary>
        /// 配車対象
        /// </summary>
        private const int _colDispatchTarget = 4;
        /// <summary>
        /// 組合コード
        /// </summary>
        private const int _colUnionCode = 5;
        /// <summary>
        /// 氏名
        /// </summary>
        private const int _colName = 6;
        /// <summary>
        /// カナ
        /// </summary>
        private const int _colKana = 7;
        /// <summary>
        /// 生年月日
        /// </summary>
        private const int _colBirthday = 8;
        /// <summary>
        /// 年齢
        /// </summary>
        private const int _colAge = 9;
        /// <summary>
        /// 雇用年月日
        /// </summary>
        private const int _colHireDate = 10;
        /// <summary>
        /// 勤続年数
        /// </summary>
        private const int _colSeniority = 11;
        /// <summary>
        /// 東環保カード有無
        /// </summary>
        private const int _colElderlyCard = 12;
        /// <summary>
        /// 東環保研修対象
        /// </summary>
        private const int _colElderlyTraining = 13;
        /// <summary>
        /// 定期健康診断対象
        /// </summary>
        private const int _colHealthCheck = 14;
        /// <summary>
        /// 12項目講習対象
        /// </summary>
        private const int _col12ItemTraining = 15;
        /// <summary>
        /// リスクアセスメント講習対象
        /// </summary>
        private const int _colRiskAssessment = 16;
        /// <summary>
        /// 免許証期限
        /// </summary>
        private const int _colLicenseExpirationDate = 17;
        /// <summary>
        /// 初任診断
        /// </summary>
        private const int _colInitialMedical = 18;
        /// <summary>
        /// 適齢診断
        /// </summary>
        private const int _colEligibleMedical = 19;
        /// <summary>
        /// 1年以内の健康診断
        /// </summary>
        private const int _colRecentHealthCheck = 20;
        /// <summary>
        /// 現住所
        /// </summary>
        private const int _colCurrentAddress = 21;
        /// <summary>
        /// 備考
        /// </summary>
        private const int _colRemarks = 22;



        private Form _parentForm;
        private LoginSession? _loginSession;
        private int _spreadListTopRow = 0;
        /*
         * Entity
         */
        private List<StaffMaster> _listStaffMaster = new();
        /*
         * Dictionary
         */
        private Dictionary<int, JobFormMaster> _dictionaryJobFormMaster = new();
        private Dictionary<int, BelongsMaster> _dictionaryBelongsMaster = new();
        private Dictionary<int, OccupationMaster> _dictionaryOccupationMaster = new();
        private Dictionary<int, LicenseMaster> _dictionaryLicenseMaster = new();
        private HashSet<int> _hashSetToukanpoStaffCode = new();
        private Dictionary<int, DateTime> _dictionaryInitialMedical = new();                            // 初任診断の最新日付を保持するDictionary
        private Dictionary<int, DateTime> _dictionaryEligibleMedical = new();                           // 適齢診断の最新日付を保持するDictionary
        private Dictionary<int, DateTime> _dictionaryStaffMedicalExamination = new();                        // 健康診断の最新日付を保持するDictionary

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parentForm"></param>
        /// <param name="loginSession"></param>
        public StaffList(Form parentForm, LoginSession? loginSession) {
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

        private void StaffList_Load(object sender, EventArgs e) {
            try {
                using AppDbContext db = new();
                /*
                 * Dictionary
                 */
                _dictionaryJobFormMaster = db.JobFormMaster.AsNoTracking().ToDictionary(x => x.Code);
                _dictionaryBelongsMaster = db.BelongsMaster.AsNoTracking().ToDictionary(x => x.Code);
                _dictionaryOccupationMaster = db.OccupationMaster.AsNoTracking().ToDictionary(x => x.Code);
                _dictionaryLicenseMaster = db.LicenseMaster.AsNoTracking().Select(x => new LicenseMaster {
                    StaffCode = x.StaffCode,
                    NameKana = x.NameKana,
                    Name = x.Name,
                    BirthDate = x.BirthDate,
                    DeliveryDate = x.DeliveryDate,
                    ExpirationDate = x.ExpirationDate,
                    LicenseCondition = x.LicenseCondition,
                    LicenseNumber = x.LicenseNumber,
                    GetDate1 = x.GetDate1,
                    GetDate2 = x.GetDate2,
                    GetDate3 = x.GetDate3
                }).ToDictionary(x => x.StaffCode);
                _hashSetToukanpoStaffCode = db.ToukanpoTrainingCardMaster.AsNoTracking().Select(x => x.StaffCode).ToHashSet();
                _dictionaryInitialMedical = db.StaffProperMaster.AsNoTracking()
                                                                .Where(x => x.ProperKind == "初任診断")
                                                                .GroupBy(x => x.StaffCode)
                                                                .ToDictionary(x => x.Key, x => x.Max(y => y.ProperDate));
                _dictionaryEligibleMedical = db.StaffProperMaster.AsNoTracking()
                                                                 .Where(x => x.ProperKind == "適齢診断")
                                                                 .GroupBy(x => x.StaffCode)
                                                                 .ToDictionary(x => x.Key, x => x.Max(y => y.ProperDate));
                _dictionaryStaffMedicalExamination = db.StaffMedicalExaminationMaster.AsNoTracking()
                                                                                     .Where(x => x.DeleteFlag == false && x.MedicalExaminationDate != new DateTime(1900, 01, 01))
                                                                                     .GroupBy(x => x.StaffCode)
                                                                                     .ToDictionary(x => x.Key, x => x.Max(y => y.MedicalExaminationDate));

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
                    string fileName = string.Concat("従事者台帳 ", DateTime.Now.ToString("MM月dd日"), "作成");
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
        private void RsButtonUpdate_Click(object sender, EventArgs e) {
            DateTime _defaultDateTime = new(1900, 01, 01);
            try {
                using AppDbContext db = new();
                _listStaffMaster = db.StaffMaster.AsNoTracking()
                                                 .Select(x => new StaffMaster {
                                                     StaffCode = x.StaffCode,
                                                     UnionCode = x.UnionCode,
                                                     Belongs = x.Belongs,
                                                     VehicleDispatchTarget = x.VehicleDispatchTarget,
                                                     JobForm = x.JobForm,
                                                     Occupation = x.Occupation,
                                                     NameKana = x.NameKana,
                                                     Name = x.Name,
                                                     DisplayName = x.DisplayName,
                                                     OtherNameKana = x.OtherNameKana,
                                                     OtherName = x.OtherName,
                                                     Gender = x.Gender,
                                                     BirthDate = x.BirthDate,
                                                     EmploymentDate = x.EmploymentDate,
                                                     CurrentAddress = x.CurrentAddress,
                                                     BeforeChangeAddress = x.BeforeChangeAddress,
                                                     Remarks = x.Remarks,
                                                     //TelephoneNumber = x.TelephoneNumber,
                                                     //CellphoneNumber = x.CellphoneNumber,
                                                     //Picture = x.Picture,
                                                     //StampPicture = x.StampPicture,
                                                     //BloodType = x.BloodType,
                                                     //SelectionDate = x.SelectionDate,
                                                     //NotSelectionDate = x.NotSelectionDate,
                                                     //NotSelectionReason = x.NotSelectionReason,
                                                     //private LicenseMaster _licenseMaster;
                                                     //private List<StaffHistory> _listStaffHistory;
                                                     //private List<StaffExperience> _listStaffExperience;
                                                     //ContractFlag = x.ContractFlag,
                                                     //ContractDate = x.ContractDate,
                                                     //PaidLeaveFlag = x.PaidLeaveFlag,                                                    
                                                     //PaidLeaveReferenceDate = x.PaidLeaveReferenceDate,                                      
                                                     //PaidLeaveCommencementDate = x.PaidLeaveCommencementDate,                                  
                                                     RetirementFlag = x.RetirementFlag,
                                                     RetirementDate = x.RetirementDate,
                                                     RetirementNote = x.RetirementNote,
                                                     //DeathDate = x.DeathDate,
                                                     //DeathNote = x.DeathNote,
                                                     LegalTwelveItemFlag = x.LegalTwelveItemFlag,
                                                     MedicalCheckupFlag = x.MedicalCheckupFlag,
                                                     ToukanpoFlag = x.ToukanpoFlag,
                                                     RiskAssessmentFlag = x.RiskAssessmentFlag,
                                                     //private List<StaffFamily> _listStaffFamily;
                                                     //UrgentTelephoneNumber = x.UrgentTelephoneNumber,
                                                     //UrgentTelephoneMethod = x.UrgentTelephoneMethod,
                                                     HealthInsuranceDate = x.HealthInsuranceDate,
                                                     HealthInsuranceNumber = x.HealthInsuranceNumber,
                                                     HealthInsuranceNote = x.HealthInsuranceNote,
                                                     WelfarePensionDate = x.WelfarePensionDate,
                                                     WelfarePensionNumber = x.WelfarePensionNumber,
                                                     WelfarePensionNote = x.WelfarePensionNote,
                                                     EmploymentInsuranceDate = x.EmploymentInsuranceDate,
                                                     EmploymentInsuranceNumber = x.EmploymentInsuranceNumber,
                                                     EmploymentInsuranceNote = x.EmploymentInsuranceNote,
                                                     WorkerAccidentInsuranceDate = x.WorkerAccidentInsuranceDate,
                                                     WorkerAccidentInsuranceNumber = x.WorkerAccidentInsuranceNumber,
                                                     WorkerAccidentInsuranceNote = x.WorkerAccidentInsuranceNote,
                                                     //private List<StaffMedicalExamination> _listStaffMedicalExamination;
                                                     //private List<StaffCarViolate> _listStaffCarViolate;
                                                     //private List<StaffEducate> _listStaffEducate;
                                                     //private List<StaffProper> _listStaffProper;
                                                     //private List<StaffPunishment> _listStaffPunishment;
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
            /*
             * 退職済レコードを表示するかどうか
             */
            if(RsCheckBoxDelete.Checked) {
                _listStaffMaster = _listStaffMaster.ToList();
            } else {
                _listStaffMaster = _listStaffMaster.Where(x => x.RetirementFlag == false).ToList();
            }
            /*
             * 五十音による抽出
             */
            string[]? initials = RsTabControl1.SelectedTab!.Text switch {
                "あ行" => ["ア", "イ", "ウ", "エ", "オ"],
                "か行" => ["カ", "ガ", "キ", "ギ", "ク", "グ", "ケ", "ゲ", "コ", "ゴ"],
                "さ行" => ["サ", "シ", "ス", "セ", "ソ"],
                "た行" => ["タ", "ダ", "チ", "ツ", "テ", "デ", "ト", "ド"],
                "な行" => ["ナ", "ニ", "ヌ", "ネ", "ノ"],
                "は行" => ["ハ", "パ", "バ", "ヒ", "ビ", "フ", "ブ", "ヘ", "ベ", "ホ"],
                "ま行" => ["マ", "ミ", "ム", "メ", "モ"],
                "や行" => ["ヤ", "ユ", "ヨ"],
                "ら行" => ["ラ", "リ", "ル", "レ", "ロ"],
                "わ行" => ["ワ", "ヲ", "ン"],
                _ => null,
            };
            if(initials != null) {
                _listStaffMaster = _listStaffMaster.Where(x => x.NameKana != null && initials.Any(y => x.NameKana.StartsWith(y))).ToList();
            } else {
                _listStaffMaster = _listStaffMaster.ToList();
            }
            /*
             * FpSpreadListを表示する
             */
            SetFpSpreadList();
        }

        /// <summary>
        /// 
        /// </summary>
        private void SetFpSpreadList() {
            SheetView sheetView = SheetViewList;
            FpSpreadList.SuspendLayout();                                                                                                                                       // 非活性化
            SpreadListTopRow = FpSpreadList.GetViewportTopRow(0);                                                                                                               // 先頭行（列）インデックスを取得
            if(sheetView.Rows.Count > 0)                                                                                                                                        // Rowを削除する
                sheetView.RemoveRows(0, sheetView.Rows.Count);

            int i = 0;
            foreach(StaffMaster staffMaster in _listStaffMaster.OrderBy(x => x.NameKana)) {
                sheetView.Rows.Add(i, 1);
                sheetView.RowHeader.Columns[0].Label = (i + 1).ToString();                                                                                                      // Rowヘッダ
                sheetView.Rows[i].Height = 22;                                                                                                                                  // Rowの高さ
                sheetView.Rows[i].Resizable = false;                                                                                                                            // RowのResizableを禁止
                sheetView.Rows[i].ForeColor = !staffMaster.RetirementFlag ? Color.Black : Color.Red;                                                                            // 削除済レコードは赤色で表示する

                sheetView.Cells[i, _colStaffCode].Value = staffMaster.StaffCode;                                                                                                // コード
                sheetView.Cells[i, _colBelongs].Text = _dictionaryBelongsMaster[staffMaster.Belongs].Name;                                                                      // 所属
                sheetView.Cells[i, _colJobForm].Text = _dictionaryJobFormMaster[staffMaster.JobForm].Name;                                                                      // 雇用形態
                sheetView.Cells[i, _colOccupation].Text = _dictionaryOccupationMaster[staffMaster.Occupation].Name;                                                             // 職種
                sheetView.Cells[i, _colDispatchTarget].Value = staffMaster.VehicleDispatchTarget;                                                                               // 配車対象
                sheetView.Cells[i, _colUnionCode].Value = staffMaster.UnionCode;                                                                                                // 組合コード
                sheetView.Cells[i, _colName].Text = staffMaster.Name;                                                                                                           // 氏名
                sheetView.Cells[i, _colKana].Text = staffMaster.NameKana;                                                                                                       // 氏名（カナ）
                sheetView.Cells[i, _colBirthday].Value = staffMaster.BirthDate;                                                                                                 // 生年月日
                sheetView.Cells[i, _colAge].Value = DateUtility.GetAge(staffMaster.BirthDate) is int age ? string.Concat(age, "歳") : string.Empty;                              // 年齢
                sheetView.Cells[i, _colBirthday].Value = staffMaster.BirthDate;
                sheetView.Cells[i, _colHireDate].Value = staffMaster.EmploymentDate == new DateTime(1900, 01, 01) ? null : staffMaster.EmploymentDate;                          // 雇用年月日
                sheetView.Cells[i, _colSeniority].Value = DateUtility.GetEmploymenteYear(staffMaster.EmploymentDate) is int year && DateUtility.GetEmploymenteMonth(staffMaster.EmploymentDate) is int month ? string.Concat(year.ToString("#0年"), month.ToString("00月")) : string.Empty;
                sheetView.Cells[i, _colElderlyCard].Value = _hashSetToukanpoStaffCode.Contains(staffMaster.StaffCode);                                                          // 東環保カード有無
                sheetView.Cells[i, _colElderlyTraining].Value = staffMaster.ToukanpoFlag;                                                                                       // 東環保研修対象
                sheetView.Cells[i, _colHealthCheck].Value = staffMaster.MedicalCheckupFlag;                                                                                     // 定期健康診断対象
                sheetView.Cells[i, _col12ItemTraining].Value = staffMaster.LegalTwelveItemFlag;                                                                                 // 12項目講習対象
                sheetView.Cells[i, _colRiskAssessment].Value = staffMaster.RiskAssessmentFlag;                                                                                  // リスクアセスメント講習対象
                sheetView.Cells[i, _colLicenseExpirationDate].Value = _dictionaryLicenseMaster.TryGetValue(staffMaster.StaffCode, out LicenseMaster? licenseMaster) ? licenseMaster.ExpirationDate : null;
                sheetView.Cells[i, _colInitialMedical].Value = _dictionaryInitialMedical.TryGetValue(staffMaster.StaffCode, out DateTime properDate) ? properDate : null;       // 初任診断
                sheetView.Cells[i, _colEligibleMedical].Text = _dictionaryEligibleMedical.TryGetValue(staffMaster.StaffCode, out DateTime eligibleMedicalDate) ? string.Concat((eligibleMedicalDate.AddYears(3).Date - DateTime.Today).Days, "日後") : string.Empty;
                if(_dictionaryStaffMedicalExamination.TryGetValue(staffMaster.StaffCode, out DateTime medicalExaminationDate)) {                                                // 1年以内の健康診断
                    bool isWithinOneYear = medicalExaminationDate.AddYears(1) > DateTime.Now;
                    sheetView.Cells[i, _colRecentHealthCheck].ForeColor = isWithinOneYear ? Color.Black : Color.Red;
                    sheetView.Cells[i, _colRecentHealthCheck].Value = string.Concat(isWithinOneYear ? "受診日(" : "☆受診日(", medicalExaminationDate.ToString("yyyy年MM月dd日"), ")");
                } else {
                    sheetView.Cells[i, _colRecentHealthCheck].ForeColor = Color.DarkGray;
                    sheetView.Cells[i, _colRecentHealthCheck].Value = "健康診断の記録無し";
                }
                sheetView.Cells[i, _colCurrentAddress].Text = staffMaster.CurrentAddress;                                                                                       // 現住所
                sheetView.Cells[i, _colRemarks].Text = staffMaster.Remarks;                                                                                                     // 備考
                sheetView.Rows[i].Tag = staffMaster;
                i++;
            }
            FpSpreadList.SetViewportTopRow(0, SpreadListTopRow);                                                                                                                // 先頭行（列）インデックスをセット
            FpSpreadList.ResumeLayout();                                                                                                                                        // 活性化
            RsStatusStrip1.SetDetailText(string.Concat(" ", i, " 件"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FpSpreadList_CellDoubleClick(object sender, FarPoint.Win.Spread.CellClickEventArgs e) {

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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void StaffList_FormClosing(object sender, FormClosingEventArgs e) {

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
