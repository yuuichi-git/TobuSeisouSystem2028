/*
 * 2026-10-14
 */
using System.Diagnostics;

using Car;

using Common;

using Dao;

using Entity;

using License;

using Microsoft.EntityFrameworkCore;

using RisControls;

using RollCall;

using StockBoxs;

using Vo;

namespace VehicleDispatch {

    public partial class VehicleDispatchBoard : Form {
        private readonly Board _board;
        /*
         * 参照
         */
        private Form _parentForm;
        private LoginSession? _loginSession;
        private RsScreenForm _rsScreenForm;
        private DetailBoxBase _detailBoxBase;
        private StockBox? _stockBoxs;
        /*
         * Entity
         */
        private List<SetMaster> _listSetMaster = new();
        private List<CarMaster> _listCarMaster = new();
        private List<StaffMaster> _listStaffMaster = new();
        /*
         * Dictionary
         */
        private Dictionary<int, SetMaster> _setMasterMap = new();
        private Dictionary<int, CarMaster> _carMasterMap = new();
        private Dictionary<int, StaffMaster> _staffMasterMap = new();
        /*
         * Enum
         */
        private enum DropPattern {
            Unknown,
            SetControlToSetControl,
            SetControlToStockBox,
            SetControlToDetailBox,
            StockBoxToSetControl,
            StockBoxToStockBox,
            StockBoxToDetailBox,
            DetailBoxToSetControl,
            DetailBoxToStockBox,
            DetailBoxToDetailBox
        }

        /// <summary>
        /// コンストラクター
        /// </summary>
        /// <param name="initializeVo"></param>
        /// <param name="parentForm"></param>
        public VehicleDispatchBoard(Form parentForm, LoginSession? loginSession) {
            /*
             * 参照
             */
            _parentForm = parentForm;
            _loginSession = loginSession;
            _rsScreenForm = new();
            _detailBoxBase = new();
            _stockBoxs = null;
            /*
             * Event
             * 配下のSetControlのイベントをBoardで受け取るため、Boardのイベントを登録する
             */
            _board = new();
            _board.Board_ContextMenuStrip_Opened += ContextMenuStripOpened!;
            _board.Board_ToolStripMenuItem_Click += ToolStripMenuItemClick!;
            _board.Board_MouseClick += OnMouseClick!;
            _board.Board_MouseDoubleClick += OnMouseDoubleClick!;
            _board.Board_MouseDown += OnMouseDown!;
            _board.Board_MouseEnter += OnMouseEnter!;
            _board.Board_MouseLeave += OnMouseLeave!;
            _board.Board_MouseMove += OnMouseMove!;
            _board.Board_MouseUp += OnMouseUp!;

            _board.Board_DragEnter += OnDragEnter!;
            _board.Board_DragOver += OnDragOver!;
            _board.Board_DragDrop += OnDragDrop!;
            /*
             * InitializeControls
             */
            InitializeComponent();
            /*
             * MenuStrip
             */
            List<string> listString = new() {"ToolStripMenuItemFile",                                   // ファイル
                                             "ToolStripMenuItemInitializeVehicleDispatchBoard",
                                             "ToolStripMenuItemSetting",                                // 設定
                                             "ToolStripMenuItemExit",                                   // 修了
                                             "ToolStripMenuItemView",                                   // 表示
                                             "ToolStripMenuItemViewProper",
                                             "ToolStripMenuItemStockBoxs",                              // StockBoxs
                                             "ToolStripMenuItemEdit",                                   // 編集
                                             "ToolStripMenuItemUpdateTaitou",
                                             "ToolStripMenuItemHelp"};                                  // ヘルプ
            RsMenuStrip1.ChangeEnable(listString);
            RsMenuStrip1.Event_RsMenuStrip_ToolStripMenuItemOpened += ContextMenuStripOpened!;
            RsMenuStrip1.Event_RsMenuStrip_ToolStripMenuItemClick += ToolStripMenuItemClick!;
            /*
             * DateTimeOperationDate
             */
            RsDateTimeOperationDate.SetToday();
            /*
             * StatusStrip
             */
            RsStatusStrip1.SetDetailText("InitializeSuccess");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void VehicleDispatchBoard_Load(object sender, EventArgs e) {
            try {
                using AppDbContext db = new();
                /*
                 * SetMaster
                 */
                _listSetMaster = db.SetMaster.AsNoTracking().ToList();
                /*
                 * CarMaster
                 * Entityと同一にすること
                 */
                _listCarMaster = db.CarMaster.Select(x => new CarMaster {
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
                    CameraFront = x.CameraFront,
                    CameraBack = x.CameraBack,
                    CameraLeftBack = x.CameraLeftBack,
                    CameraRightBack = x.CameraRightBack,
                    CameraLeftUnder = x.CameraLeftUnder,
                    CameraRoomMic = x.CameraRoomMic,
                    CameraCanopy = x.CameraCanopy,
                    //InsertPcName = x.InsertPcName,
                    //InsertYmdHms = x.InsertYmdHms,
                    //UpdatePcName = x.UpdatePcName,
                    //UpdateYmdHms = x.UpdateYmdHms,
                    //DeletePcName = x.DeletePcName,
                    //DeleteYmdHms = x.DeleteYmdHms,
                    DeleteFlag = x.DeleteFlag
                }).ToList();
                /*
                 * StaffMaster
                 * Entityと同一にすること
                 */
                _listStaffMaster = db.StaffMaster.Select(x => new StaffMaster {
                    StaffCode = x.StaffCode,
                    UnionCode = x.UnionCode,
                    Belongs = x.Belongs,
                    VehicleDispatchTarget = x.VehicleDispatchTarget,
                    JobForm = x.JobForm,
                    Occupation = x.Occupation,
                    NameKana = x.NameKana,
                    Name = x.Name,
                    OtherNameKana = x.OtherNameKana,
                    OtherName = x.OtherName,
                    DisplayName = x.DisplayName,
                    Gender = x.Gender,
                    BirthDate = x.BirthDate,
                    EmploymentDate = x.EmploymentDate,
                    CurrentAddress = x.CurrentAddress,
                    BeforeChangeAddress = x.BeforeChangeAddress,
                    Remarks = x.Remarks,
                    TelephoneNumber = x.TelephoneNumber,
                    CellphoneNumber = x.CellphoneNumber,
                    //Picture = x.Picture,
                    //StampPicture = x.StampPicture,
                    BloodType = x.BloodType,
                    SelectionDate = x.SelectionDate,
                    NotSelectionDate = x.NotSelectionDate,
                    NotSelectionReason = x.NotSelectionReason,
                    ContractFlag = x.ContractFlag,
                    ContractDate = x.ContractDate,
                    PaidLeaveFlag = x.PaidLeaveFlag,
                    PaidLeaveReferenceDate = x.PaidLeaveReferenceDate,
                    PaidLeaveCommencementDate = x.PaidLeaveCommencementDate,
                    RetirementFlag = x.RetirementFlag,
                    RetirementDate = x.RetirementDate,
                    RetirementNote = x.RetirementNote,
                    DeathDate = x.DeathDate,
                    DeathNote = x.DeathNote,
                    LegalTwelveItemFlag = x.LegalTwelveItemFlag,
                    MedicalCheckupFlag = x.MedicalCheckupFlag,
                    ToukanpoFlag = x.ToukanpoFlag,
                    RiskAssessmentFlag = x.RiskAssessmentFlag,
                    UrgentTelephoneNumber = x.UrgentTelephoneNumber,
                    UrgentTelephoneMethod = x.UrgentTelephoneMethod,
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
                    //InsertPcName = x.InsertPcName,
                    //InsertYmdHms = x.InsertYmdHms,
                    //UpdatePcName = x.UpdatePcName,
                    //UpdateYmdHms = x.UpdateYmdHms,
                    //DeletePcName = x.DeletePcName,
                    //DeleteYmdHms = x.DeleteYmdHms,
                    DeleteFlag = x.DeleteFlag
                }).ToList();

                /*
                 * Dictionary作成
                 */
                _setMasterMap = _listSetMaster.ToDictionary(x => x.SetCode);
                _carMasterMap = _listCarMaster.ToDictionary(x => x.CarCode);
                _staffMasterMap = _listStaffMaster.ToDictionary(x => x.StaffCode);

            } catch(Exception ex) {
                MessageBox.Show(ex.ToString());
            }
            /*
             * Board/DetailBoxBaseを作成する
             */
            AddBoard();
            AddDetailBox();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RsButton_Click(object sender, EventArgs e) {
            switch(((RsButton)sender).Name) {
                case "RsButtonUpdate": {
                    SuspendLayout();                                                            // レイアウト更新を一時停止
                    try {
                        DateTime operationDate = RsDateTimeOperationDate.GetDate();
                        CreateControlsForVehicleDispatchDetail(operationDate);                  // 配車明細の再作成
                        CreateControlsVehicleDispatchDetailBox(operationDate);                  // 明細ボックスの再作成
                    } finally {
                        ResumeLayout(true);                                                     // レイアウト更新を再開
                    }
                }
                break;
            }
        }

        /// <summary>
        /// Boardを作成する
        /// </summary>
        private void AddBoard() {
            /*
             * BoardをPanel1に配置する
             */
            RsSplitContainer1.Panel1.Controls.Add(_board);
        }

        /// <summary>
        /// DetailBoxを作成する
        /// </summary>
        private void AddDetailBox() {
            /*
             * DetailBoxBaseをPanel2に配置する
             */
            _detailBoxBase.DetailBoxBase_ContextMenuStripOpened += ContextMenuStripOpened!;
            _detailBoxBase.DetailBoxBase_ToolStripMenuItemClick += ToolStripMenuItemClick!;
            _detailBoxBase.DetailBoxBase_MouseClick += OnMouseClick!;
            _detailBoxBase.DetailBoxBase_MouseDoubleClick += OnMouseDoubleClick!;
            _detailBoxBase.DetailBoxBase_MouseDown += OnMouseDown!;
            _detailBoxBase.DetailBoxBase_MouseEnter += OnMouseEnter!;
            _detailBoxBase.DetailBoxBase_MouseLeave += OnMouseLeave!;
            _detailBoxBase.DetailBoxBase_MouseMove += OnMouseMove!;
            _detailBoxBase.DetailBoxBase_MouseUp += OnMouseUp!;
            _detailBoxBase.DetailBoxBase_DragEnter += OnDragEnter!;
            _detailBoxBase.DetailBoxBase_DragOver += OnDragOver!;
            _detailBoxBase.DetailBoxBase_DragDrop += OnDragDrop!;
            RsSplitContainer1.Panel2.Controls.Add(_detailBoxBase);

            using AppDbContext db = new();
            List<ClassificationMaster> listClassificationMaster = db.ClassificationMaster.AsNoTracking()
                                                                                         .Where(x => x.LocationCode == 2)
                                                                                         .OrderBy(x => x.Code)
                                                                                         .ToList();
            foreach(ClassificationMaster classificationMaster in listClassificationMaster) {
                _detailBoxBase.CreateDetailBox(classificationMaster.Code, $"{classificationMaster.Code}:{classificationMaster.Name}");
            }
            _detailBoxBase.RefreshSize();
        }

        /// <summary>
        /// VehicleDispatchHead/BodyからUIを作成する
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        private void CreateControlsForVehicleDispatchHeadBody() {
            /*
             * Board上のSetControlをDisposeする
             */
            _board.RemoveAllControls();
            /*
             * DBからVehicleDispatchHeadを取得する
             */
            using AppDbContext db = new();
            List<VehicleDispatchHead> listVehicleDispatchHead = db.VehicleDispatchHead.AsNoTracking()
                                                                                      .Include(x => x.ListVehicleDispatchBody)
                                                                                      .Where(x => x.FinancialYear == DateUtility.GetFiscalYear(RsDateTimeOperationDate.GetDate()))
                                                                                      .OrderBy(x => x.CellNumber)
                                                                                      .ToList();
            /*
             * CellNumber検索用
             */
            Dictionary<int, VehicleDispatchHead> headMap = listVehicleDispatchHead.ToDictionary(x => x.CellNumber);
            /*
             * 曜日を作成する
             */
            string dayOfWeek = RsDateTimeOperationDate.GetDate().DayOfWeek switch {
                DayOfWeek.Sunday => "日",
                DayOfWeek.Monday => "月",
                DayOfWeek.Tuesday => "火",
                DayOfWeek.Wednesday => "水",
                DayOfWeek.Thursday => "木",
                DayOfWeek.Friday => "金",
                DayOfWeek.Saturday => "土",
                _ => throw new NotImplementedException(),
            };
            /*
             * BoardにSetControlを追加する
             */
            for(int i = Constants.MinCellNumber; i <= Constants.MaxCellNumber; i++) {

                if(!headMap.TryGetValue(i, out var vehicleDispatchHead)) {
                    continue;
                }
                /*
                 * 対象曜日のBody取得
                 */
                var body = vehicleDispatchHead.ListVehicleDispatchBody.FirstOrDefault(x => x.DayOfWeek == dayOfWeek);
                /*
                 * SetMaster取得
                 */
                SetMaster? setMaster = null;
                _setMasterMap.TryGetValue(vehicleDispatchHead.SetCode, out setMaster);
                /*
                 * CarMaster取得
                 */
                CarMaster? carMaster = null;
                if(body?.CarCode.HasValue == true) {
                    _carMasterMap.TryGetValue(body.CarCode.Value, out carMaster);
                }

                /*
                 * StaffMasterをList化する
                 * StaffCode1～4の順番に格納
                 */
                List<StaffMaster?> listStaffMaster = new();
                if(body != null) {
                    int?[] staffCodes = [body.StaffCode1,
                                         body.StaffCode2,
                                         body.StaffCode3,
                                         body.StaffCode4];
                    listStaffMaster = staffCodes.Select(code => {
                        if(code.HasValue && _staffMasterMap.TryGetValue(code.Value, out var staff)) {
                            return staff;
                        }
                        return null;
                    }).ToList();
                }

                /*
                 * Controlを追加する
                 */
                _board.AddSetControl(null,                                              // 新規登録なのでVehicleDispatchDetailは存在しないからNULL
                                     i,
                                     RsDateTimeOperationDate.GetDate(),
                                     vehicleDispatchHead.VehicleDispatchFlag,
                                     vehicleDispatchHead.PurposeFlag,
                                     setMaster?.NumberOfPeople ?? 0,
                                     setMaster,
                                     carMaster,
                                     listStaffMaster);
                /*
                 * Purpose == Trueの場合、
                 * SetControlを2列分配置するため、iを1つ増やす
                 */
                if(vehicleDispatchHead.PurposeFlag) {
                    i++;
                }
            }
        }

        /// <summary>
        /// VehicleDispatchDetailからUIを作成する
        /// </summary>
        /// <param name="operationDate">配車日</param>
        private void CreateControlsForVehicleDispatchDetail(DateTime operationDate) {
            /*
             * Board上のSetControlをDisposeする
             */
            _board.RemoveAllControls();
            /*
             * DBからVehicleDispatchDetailを取得する
             */
            using AppDbContext db = new();
            List<VehicleDispatchDetail> listVehicleDispatchDetail = db.VehicleDispatchDetail.AsNoTracking()
                                                                                            .Where(x => x.OperationDate == operationDate)
                                                                                            .OrderBy(x => x.CellNumber)
                                                                                            .ToList();
            if(listVehicleDispatchDetail.Count == 0) {
                MessageBox.Show($"配車日 {operationDate:yyyy/MM/dd} の配車データは存在しません。", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            /*
             * CellNumber検索用
             */
            Dictionary<int, VehicleDispatchDetail> dispatchMap = listVehicleDispatchDetail.ToDictionary(x => x.CellNumber);
            /*
             * BoardにSetControlを追加する
             */
            for(int i = Constants.MinCellNumber; i <= Constants.MaxCellNumber; i++) {
                if(!dispatchMap.TryGetValue(i, out var vehicleDispatchDetail)) {
                    continue;
                }
                /*
                 * SetMaster
                 */
                _setMasterMap.TryGetValue(vehicleDispatchDetail.SetCode ?? 0, out var setMaster);
                /*
                 * CarMaster
                 */
                CarMaster? carMaster = null;

                if(vehicleDispatchDetail.CarCode.HasValue) {
                    _carMasterMap.TryGetValue(vehicleDispatchDetail.CarCode.Value, out carMaster);
                }
                /*
                 * StaffMasterをList化する
                 */
                int?[] staffCodes = [vehicleDispatchDetail.StaffCode1,
                                     vehicleDispatchDetail.StaffCode2,
                                     vehicleDispatchDetail.StaffCode3,
                                     vehicleDispatchDetail.StaffCode4];

                List<StaffMaster?> listStaffMaster = staffCodes.Select(code => {
                    if(code.HasValue && _staffMasterMap.TryGetValue(code.Value, out var staff)) {
                        return staff;
                    }
                    return null;
                }).ToList();
                /*
                 * Controlを追加する
                 */
                _board.AddSetControl(vehicleDispatchDetail,                             // 修正登録なのでVehicleDispatchDetailは存在する
                                     i,
                                     vehicleDispatchDetail.OperationDate,
                                     vehicleDispatchDetail.VehicleDispatchFlag,
                                     vehicleDispatchDetail.PurposeFlag,
                                     setMaster?.NumberOfPeople ?? 0,
                                     setMaster,
                                     carMaster,
                                     listStaffMaster);
                /*
                 * Purpose == Trueの場合、
                 * SetControlを2列分配置するため、iを1つ増やす
                 */
                if(vehicleDispatchDetail.PurposeFlag) {
                    i++;
                }
            }
        }

        /// <summary>
        /// VehicleDispatchDetailBoxからUIを作成する
        /// </summary>
        /// <param name="operationDate">配車日</param>
        private void CreateControlsVehicleDispatchDetailBox(DateTime operationDate) {
            /*
             * DetailBox上のLabelをDisposeする
             */
            _detailBoxBase.RemoveAllLabels();
            /*
             * DBからVehicleDispatchDetailBoxを取得する
             */
            using AppDbContext db = new();
            List<VehicleDispatchDetailBox> listVehicleDispatchDetailBox = db.VehicleDispatchDetailBox.AsNoTracking()
                                                                                                     .Where(x => x.OperationDate == operationDate)
                                                                                                     .ToList();
            _detailBoxBase.SetDetailBox(_setMasterMap,
                                        _carMasterMap,
                                        _staffMasterMap,
                                        listVehicleDispatchDetailBox);
            // リサイズ
            _detailBoxBase.RefreshSize();
            _detailBoxBase.Refresh();                                                       // RefreshしとかないとControl更新の残骸が残るよ
        }

        /// <summary>
        /// VehicleDispatchDetailを作成する
        /// </summary>
        /// <param name="cellNumber">取得するSetControlナンバー</param>
        /// <returns>VehicleDispatchDetail</returns>
        private VehicleDispatchDetail CreateVehicleDispatchDetail(int cellNumber) {
            /*
             * 配車日の現在のEnabled状態を保持する
             */
            bool previousEnabled = RsDateTimeOperationDate.Enabled;
            RsDateTimeOperationDate.Enabled = false;

            try {
                SetControl setControl = _board.GetAllSetControls().First(x => x.SetControlIndex == cellNumber);
                SetLabel? setLabel = setControl.GetSetLabel();
                CarLabel? carLabel = setControl.GetCarLabel();
                StaffLabel? staffLabel1 = setControl.GetStaffLabel(0);
                StaffLabel? staffLabel2 = setControl.GetStaffLabel(1);
                StaffLabel? staffLabel3 = setControl.GetStaffLabel(2);
                StaffLabel? staffLabel4 = setControl.GetStaffLabel(3);

                return GetEntityVehicleDispatchDetail(initializeFlag: false,
                                                      setControl: setControl,
                                                      setLabel: setLabel,
                                                      carLabel: carLabel,
                                                      staffLabel1: staffLabel1,
                                                      staffLabel2: staffLabel2,
                                                      staffLabel3: staffLabel3,
                                                      staffLabel4: staffLabel4);
            } finally {
                /*
                 * 配車日のEnabled状態を元に戻す
                 */
                RsDateTimeOperationDate.Enabled = previousEnabled;
            }
        }

        /// <summary>
        /// VehicleDispatchDetailのリストを作成する
        /// </summary>
        /// <returns>List VehicleDispatchDetail</returns>
        private List<VehicleDispatchDetail> CreateVehicleDispatchDetail() {
            List<VehicleDispatchDetail> listVehicleDispatchDetail = new();
            /*
             * 配車日の現在のEnabled状態を保持する
             */
            bool previousEnabled = RsDateTimeOperationDate.Enabled;
            RsDateTimeOperationDate.Enabled = false;

            try {
                foreach(SetControl setControl in _board.GetAllSetControls()) {
                    SetLabel? setLabel = setControl.GetSetLabel();
                    CarLabel? carLabel = setControl.GetCarLabel();
                    StaffLabel? staffLabel1 = setControl.GetStaffLabel(0);
                    StaffLabel? staffLabel2 = setControl.GetStaffLabel(1);
                    StaffLabel? staffLabel3 = setControl.GetStaffLabel(2);
                    StaffLabel? staffLabel4 = setControl.GetStaffLabel(3);

                    VehicleDispatchDetail vehicleDispatchDetail = GetEntityVehicleDispatchDetail(initializeFlag: true,
                                                                                                 setControl: setControl,
                                                                                                 setLabel: setLabel,
                                                                                                 carLabel: carLabel,
                                                                                                 staffLabel1: staffLabel1,
                                                                                                 staffLabel2: staffLabel2,
                                                                                                 staffLabel3: staffLabel3,
                                                                                                 staffLabel4: staffLabel4);
                    listVehicleDispatchDetail.Add(vehicleDispatchDetail);
                }
                return listVehicleDispatchDetail;
            } finally {
                /*
                 * 配車日のEnabled状態を元に戻す
                 */
                RsDateTimeOperationDate.Enabled = previousEnabled;
            }
        }


        /// <summary>
        /// 対象の稼働日が配車対象日かを返す
        /// </summary>
        /// <param name="listSetMaster">配車先リスト</param>
        /// <param name="setCode">配車先コード</param>
        /// <param name="ymdHms">稼働日</param>
        /// <returns>true:配車 false:休車</returns>
        private bool CheckOperationFlag(int? setCode, DateTime ymdHms) {
            if(setCode is null or 0)
                return false;

            if(!_setMasterMap.TryGetValue(setCode.Value, out var setMaster))
                return false;

            return DateUtility.GetWorkingDays(ymdHms, setMaster.WorkingDays, setMaster.FiveLap);
        }

        /// <summary>
        /// スプリッタの位置を調整する
        /// </summary>
        private void AdjustSplitPosition() {
            if(WindowState != FormWindowState.Maximized)
                return;
            if(Width >= 3800) {
                RsSplitContainer1.SplitterDistance = Math.Min(3000, RsSplitContainer1.Width - 100);
            } else {
                RsSplitContainer1.SplitterDistance = Math.Min(1600, RsSplitContainer1.Width - 100);
            }
        }

        /// <summary>
        /// Drag元・Drop先からDropPatternを取得する
        /// </summary>
        /// <param name="sourceControl">Drag元Control</param>
        /// <param name="targetControl">Drop先Control</param>
        /// <returns></returns>
        private DropPattern GetDropPattern(Control sourceControl, Control targetControl) {
            return (sourceControl, targetControl) switch {
                (SetControl, SetControl) => DropPattern.SetControlToSetControl,
                (SetControl, StockBoxFlowLayoutPanel) => DropPattern.SetControlToStockBox,
                (SetControl, DetailBoxFlowLayoutPanel) => DropPattern.SetControlToDetailBox,
                (StockBoxFlowLayoutPanel, SetControl) => DropPattern.StockBoxToSetControl,
                (StockBoxFlowLayoutPanel, StockBoxFlowLayoutPanel) => DropPattern.StockBoxToStockBox,
                (StockBoxFlowLayoutPanel, DetailBoxFlowLayoutPanel) => DropPattern.StockBoxToDetailBox,
                (DetailBoxFlowLayoutPanel, SetControl) => DropPattern.DetailBoxToSetControl,
                (DetailBoxFlowLayoutPanel, StockBoxFlowLayoutPanel) => DropPattern.DetailBoxToStockBox,
                (DetailBoxFlowLayoutPanel, DetailBoxFlowLayoutPanel) => DropPattern.DetailBoxToDetailBox,
                _ => DropPattern.Unknown
            };
        }

        //----------------------------------------------------------------------------------
        //
        // Event
        //
        //----------------------------------------------------------------------------------

        protected override void OnPaint(PaintEventArgs pe) {
            base.OnPaint(pe);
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
                //----------------------------------------------------------------------------------
                //
                // VehicleDispatchBoard
                //
                //----------------------------------------------------------------------------------
                case "ToolStripMenuItemInitializeVehicleDispatchBoard":
                    DialogResult dialogResult = MessageBox.Show("配車を本番データで初期化します。本当によろしいですか？", "Message", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                    switch(dialogResult) {
                        case DialogResult.OK: {
                            DateTime operationDate = RsDateTimeOperationDate.GetDate(); // 配車日を取得する
                            try {
                                CreateControlsForVehicleDispatchHeadBody(); // VehicleDispatchHead/Bodyから画面を作成する
                                List<VehicleDispatchDetail> listVehicleDispatchDetail = CreateVehicleDispatchDetail(); // VehicleDispatchDetailを作成する

                                if(listVehicleDispatchDetail.Count == 0) { // 登録対象が存在しない場合はエラー
                                    throw new InvalidOperationException("登録対象の配車データが存在しません。");
                                }

                                using AppDbContext db = new();
                                await using var transaction = await db.Database.BeginTransactionAsync();

                                try {
                                    /*
                                     * VehicleDispatchDetail DELETE(物理削除)
                                     * 指定した配車日のレコードを全件削除する
                                     */
                                    await StageDeleteVehicleDispatchDetail(db, operationDate);
                                    /*
                                     * VehicleDispatchDetailBox DELETE(物理削除)
                                     * 指定した配車日のレコードを全件削除する
                                     */
                                    await StageDeleteVehicleDispatchDetailBox(db, operationDate);
                                    /*
                                     * DELETEをDBへ反映する
                                     */
                                    await db.SaveChangesAsync();

                                    /*
                                     * VehicleDispatchDetail INSERT
                                     * 最新の配車データを一括登録する
                                     */
                                    await db.VehicleDispatchDetail.AddRangeAsync(listVehicleDispatchDetail);
                                    /*
                                     * INSERTをDBへ反映する
                                     */
                                    await db.SaveChangesAsync();
                                    /*
                                     * トランザクションを確定する
                                     */
                                    await transaction.CommitAsync();

                                } catch {
                                    /*
                                     * エラー発生時はすべての変更を取り消す
                                     */
                                    await transaction.RollbackAsync();
                                    throw;
                                }
                                /*
                                 * COMMIT成功後にSetControlへ最新Entityを反映する
                                 */
                                foreach(SetControl setControl in _board.Controls.OfType<SetControl>()) {
                                    setControl.VehicleDispatchDetail = listVehicleDispatchDetail.FirstOrDefault(x => x.CellNumber == setControl.SetControlIndex);
                                }
                                /*
                                 * VehicleDispatchDetailBoxの画面を再作成する
                                 */
                                CreateControlsVehicleDispatchDetailBox(operationDate);
                                /*
                                 * DetailBoxBaseを強制リサイズする
                                 */
                                _detailBoxBase.Refresh();

                            } catch(Exception ex) {
                                /*
                                 * エラー発生時はDBの最新状態を再読み込みする
                                 */
                                Debug.WriteLine(ex);
                                MessageBox.Show(ex.ToString(), "配車初期化エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                ReloadVehicleDispatchBoard();
                            }

                            break;
                        }

                        case DialogResult.Cancel:
                            break;
                    }
                    break;
                case "ToolStripMenuItemExit":
                    Close();
                    break;
                //----------------------------------------------------------------------------------
                //
                // StockBoxs
                //
                //----------------------------------------------------------------------------------
                case "ToolStripMenuItemStockBoxs":
                    if(_stockBoxs is null || _stockBoxs.IsDisposed) {
                        _stockBoxs = new(_board,
                                         _detailBoxBase,
                                         _listSetMaster,
                                         _listCarMaster,
                                         _listStaffMaster);
                        _rsScreenForm.SetPosition(Screen.FromPoint(Cursor.Position), _stockBoxs);
                        /*
                         * Eventを登録する
                         */
                        _stockBoxs.StockBox_ContextMenuStripOpened += ContextMenuStripOpened!;
                        _stockBoxs.StockBox_ToolStripMenuItemClick += ToolStripMenuItemClick!;
                        _stockBoxs.StockBox_MouseClick += OnMouseClick!;
                        _stockBoxs.StockBox_MouseDoubleClick += OnMouseDoubleClick!;
                        _stockBoxs.StockBox_MouseEnter += OnMouseEnter!;
                        _stockBoxs.StockBox_MouseLeave += OnMouseLeave!;
                        _stockBoxs.StockBox_MouseDown += OnMouseDown!;
                        _stockBoxs.StockBox_MouseMove += OnMouseMove!;
                        _stockBoxs.StockBox_MouseUp += OnMouseUp!;
                        _stockBoxs.StockBox_DragEnter += OnDragEnter!;
                        _stockBoxs.StockBox_DragOver += OnDragOver!;
                        _stockBoxs.StockBox_DragDrop += OnDragDrop!;

                        _stockBoxs.Show(this);
                    } else {
                        MessageBox.Show("このプログラム（Stock-Boxs）は、既に起動しています。多重起動は禁止されています。", "多重起動メッセージ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    break;
                //----------------------------------------------------------------------------------
                //
                // SetControl
                //
                //----------------------------------------------------------------------------------
                case "ToolStripMenuItemSetControlProperty": {
                    /*
                     * クリックされたSetControlを取得する
                     */
                    if(GetSourceControl<SetControl>(sender) is SetControl setControl) {
                        /*
                         * SetControlのアクセサーを取得する
                         */
                        var properties = typeof(SetControl).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly);
                        /*
                         * SetControlのアクセサーを表示する
                         */
                        string message = string.Join("\n", properties.Select(property => {
                            object? value = property.GetValue(setControl);
                            return $"{property.Name} : {value?.ToString() ?? "NULL"}";
                        }));
                        MessageBox.Show(message, "SetControl プロパティ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    break;
                }
                //----------------------------------------------------------------------------------
                //
                // SetLabel
                //
                //----------------------------------------------------------------------------------
                case "ToolStripMenuItemSetOperationTrue": {
                    /*
                     * OperationFlagをTrueに変更する
                     */
                    await UpdateLabelProperty<SetLabel>(sender, setLabel => setLabel.OperationFlag = true);
                    break;
                }
                case "ToolStripMenuItemSetOperationFalse": {
                    /*
                     * OperationFlagをFalseに変更する
                     */
                    await UpdateLabelProperty<SetLabel>(sender, setLabel => setLabel.OperationFlag = false);
                    break;
                }
                case "ToolStripMenuItemSetWarehouseAdachi": {
                    /*
                     * 管理地を足立本社へ変更する
                     */
                    await UpdateLabelProperty<SetLabel>(sender, setLabel => setLabel.ManagedSpaceCode = 1);
                    break;
                }
                case "ToolStripMenuItemSetWarehouseMisato": {
                    /*
                     * 管理地を三郷車庫へ変更する
                     */
                    await UpdateLabelProperty<SetLabel>(sender, setLabel => setLabel.ManagedSpaceCode = 2);
                    break;
                }
                case "ToolStripMenuItemClassificationYOUJYOU": {
                    /*
                     * 雇上契約へ変更する
                     */
                    await UpdateLabelProperty<SetLabel>(sender, setLabel => setLabel.ClassificationCode = 10);
                    break;
                }
                case "ToolStripMenuItemClassificationKUKEI": {
                    /*
                     * 区契約へ変更する
                     */
                    await UpdateLabelProperty<SetLabel>(sender, setLabel => setLabel.ClassificationCode = 11);
                    break;
                }
                case "ToolStripMenuItemAddWorkerTrue": {
                    /*
                     * 作業員付き
                     */
                    await UpdateLabelProperty<SetLabel>(sender, setLabel => setLabel.AddWorkerFlag = true);
                    break;
                }
                case "ToolStripMenuItemAddWorkerFalse": {
                    /*
                     * 作業員なし
                     */
                    await UpdateLabelProperty<SetLabel>(sender, setLabel => setLabel.AddWorkerFlag = false);
                    break;
                }
                case "ToolStripMenuItemShiftFirst": {
                    /*
                     * 早番
                     */
                    await UpdateLabelProperty<SetLabel>(sender, setLabel => setLabel.ShiftCode = 1);
                    break;
                }
                case "ToolStripMenuItemShiftLater": {
                    /*
                     * 遅番
                     */
                    await UpdateLabelProperty<SetLabel>(sender, setLabel => setLabel.ShiftCode = 2);
                    break;
                }
                case "ToolStripMenuItemShiftNone": {
                    /*
                     * 番手なし
                     */
                    await UpdateLabelProperty<SetLabel>(sender, setLabel => setLabel.ShiftCode = 0);
                    break;
                }
                case "ToolStripMenuItemStandByTrue": {
                    /*
                     * 待機あり
                     */
                    await UpdateLabelProperty<SetLabel>(sender, setLabel => setLabel.StandByFlag = true);
                    break;
                }
                case "ToolStripMenuItemStandByFalse": {
                    /*
                     * 待機なし
                     */
                    await UpdateLabelProperty<SetLabel>(sender, setLabel => setLabel.StandByFlag = false);
                    break;
                }
                case "ToolStripMenuItemContactInformationTrue": {
                    /*
                     * 注意事項あり
                     */
                    await UpdateLabelProperty<SetLabel>(sender, setLabel => setLabel.ContactInformationFlag = true);
                    break;
                }
                case "ToolStripMenuItemContactInformationFalse": {
                    /*
                     * 注意事項なし
                     */
                    await UpdateLabelProperty<SetLabel>(sender, setLabel => setLabel.ContactInformationFlag = false);
                    break;
                }
                case "ToolStripMenuItemSetMemo": {
                    /*
                     * クリックされたSetLabelを取得する
                     */
                    if(GetSourceControl<SetLabel>(sender) is SetLabel setLabel) {
                        /*
                         * Memoフォームを開く
                         */
                        using Memo memoForm = new(setLabel.SetMemo);
                        if(memoForm.ShowDialog(this) == DialogResult.OK) {
                            /*
                             * メモをDBへ更新する
                             */
                            await UpdateLabelProperty<SetLabel>(setLabel, label => {
                                label.SetMemoFlag = !string.IsNullOrEmpty(memoForm.MemoText);
                                label.SetMemo = memoForm.MemoText;
                            });
                        }
                    }
                    break;
                }
                case "ToolStripMenuItemSetProperty": {
                    /*
                     * クリックされたSetLabelを取得する
                     */
                    if(GetSourceControl<SetLabel>(sender) is SetLabel setLabel) {
                        /*
                         * SetLabelのアクセサーを取得する
                         */
                        var properties = typeof(SetLabel).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly);
                        /*
                         * SetLabelのアクセサーを表示する
                         */
                        string message = string.Join("\n", properties.Select(property => {
                            object? value = property.GetValue(setLabel);
                            return $"{property.Name} : {value?.ToString() ?? "NULL"}";
                        }));
                        MessageBox.Show(message, "SetLabel プロパティ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    break;
                }
                //----------------------------------------------------------------------------------
                //
                // CarLabel
                //
                //----------------------------------------------------------------------------------
                case "ToolStripMenuItemCarVerification": {
                    /*
                     * クリックされたCarLabelを取得する
                     */
                    if(GetSourceControl<CarLabel>(sender) is CarLabel carLabel) {
                        /*
                         * CarViewフォームを開く
                         */
                        using CarView carViewForm = new(true,carLabel.CarMaster!.CarCode);
                        if(carViewForm.ShowDialog(this) == DialogResult.OK) {

                        }
                    }
                    break;
                }
                case "ToolStripMenuItemCarWarehouseAdachi": {
                    /*
                     * 管理地を足立本社へ変更する
                     */
                    await UpdateLabelProperty<CarLabel>(sender, carLabel => carLabel.CarGarageCode = 1);
                    break;
                }
                case "ToolStripMenuItemCarWarehouseMisato": {
                    /*
                     * 管理地を三郷車庫へ変更する
                     */
                    await UpdateLabelProperty<CarLabel>(sender, carLabel => carLabel.CarGarageCode = 2);
                    break;
                }
                case "ToolStripMenuItemCarProxyTrue": {
                    /*
                     * 代車に変更する
                     */
                    await UpdateLabelProperty<CarLabel>(sender, carLabel => carLabel.CarProxyFlag = true);
                    break;
                }
                case "ToolStripMenuItemCarProxyFalse": {
                    /*
                     * 代車を解除する
                     */
                    await UpdateLabelProperty<CarLabel>(sender, carLabel => carLabel.CarProxyFlag = false);
                    break;
                }
                case "ToolStripMenuItemCarMemo": {
                    /*
                     * クリックされたCarLabelを取得する
                     */
                    if(GetSourceControl<CarLabel>(sender) is CarLabel carLabel) {
                        /*
                         * Memoフォームを開く
                         */
                        using Memo memoForm = new(carLabel.CarMemo);
                        if(memoForm.ShowDialog(this) == DialogResult.OK) {
                            /*
                             * メモをDBへ更新する
                             */
                            await UpdateLabelProperty<CarLabel>(carLabel, label => {
                                label.CarMemoFlag = !string.IsNullOrEmpty(memoForm.MemoText);
                                label.CarMemo = memoForm.MemoText;
                            });
                        }
                    }
                    break;
                }
                case "ToolStripMenuItemCarProperty": {
                    /*
                     * クリックされたCarLabelを取得する
                     */
                    if(GetSourceControl<CarLabel>(sender) is CarLabel carLabel) {
                        /*
                         * CarLabelのアクセサーを取得する
                         */
                        var properties = typeof(CarLabel).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly);
                        /*
                         * CarLabelのアクセサーを表示する
                         */
                        string message = string.Join("\n", properties.Select(property => {
                            object? value = property.GetValue(carLabel);
                            return $"{property.Name} : {value?.ToString() ?? "NULL"}";
                        }));
                        MessageBox.Show(message, "CarLabel プロパティ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    break;
                }
                //----------------------------------------------------------------------------------
                //
                // StaffLabel
                //
                //----------------------------------------------------------------------------------
                case "ToolStripMenuItemStaffLicense": {
                    /*
                     * クリックされたStaffLabelを取得する
                     */
                    if(GetSourceControl<StaffLabel>(sender) is StaffLabel staffLabel) {
                        /*
                         * Memoフォームを開く
                         */
                        using LicenseCardView licenseCardView = new(false, staffLabel.StaffMaster!.StaffCode);
                        if(licenseCardView.ShowDialog(this) == DialogResult.OK) {

                        }
                    }
                    break;
                }
                case "ToolStripMenuItemStaffProxyTrue": {
                    /*
                     * 代番に変更する
                     */
                    await UpdateLabelProperty<StaffLabel>(sender, staffLabel => staffLabel.StaffProxyFlag = true);
                    break;
                }
                case "ToolStripMenuItemStaffProxyFalse": {
                    /*
                     * 代番を解除する
                     */
                    await UpdateLabelProperty<StaffLabel>(sender, staffLabel => staffLabel.StaffProxyFlag = false);
                    break;
                }
                case "ToolStripMenuItemStaffOccupation10": {
                    /*
                     * 運転手(運転手料金)に変更する
                     */
                    await UpdateLabelProperty<StaffLabel>(sender, staffLabel => staffLabel.StaffOccupation = 10);
                    break;
                }
                case "ToolStripMenuItemStaffOccupation11": {
                    /*
                     * 作業員(作業員料金)に変更する
                     */
                    await UpdateLabelProperty<StaffLabel>(sender, staffLabel => staffLabel.StaffOccupation = 11);
                    break;
                }
                case "ToolStripMenuItemStaffTelephoneMarkTrue": {
                    /*
                     * 電話連絡・出勤確認 処理済
                     */
                    await UpdateLabelProperty<StaffLabel>(sender, staffLabel => staffLabel.StaffRollCallFlag = true);
                    break;
                }
                case "ToolStripMenuItemStaffTelephoneMarkFalse": {
                    /*
                     * 電話連絡・出勤確認　未処理
                     */
                    await UpdateLabelProperty<StaffLabel>(sender, staffLabel => staffLabel.StaffRollCallFlag = false);
                    break;
                }
                case "ToolStripMenuItemStaffMemo": {
                    /*
                     * クリックされたStaffLabelを取得する
                     */
                    if(GetSourceControl<StaffLabel>(sender) is StaffLabel staffLabel) {
                        /*
                         * Memoフォームを開く
                         */
                        using Memo memoForm = new(staffLabel.StaffMemo);
                        if(memoForm.ShowDialog(this) == DialogResult.OK) {
                            /*
                             * メモをDBへ更新する
                             */
                            await UpdateLabelProperty<StaffLabel>(staffLabel, label => {
                                label.StaffMemoFlag = !string.IsNullOrEmpty(memoForm.MemoText);
                                label.StaffMemo = memoForm.MemoText;
                            });
                        }
                    }
                    break;
                }
                case "ToolStripMenuItemStaffProperty": {
                    /*
                     * クリックされたStaffLabelを取得する
                     */
                    if(GetSourceControl<StaffLabel>(sender) is StaffLabel staffLabel) {
                        /*
                         * StaffLabelのアクセサーを取得する
                         */
                        var properties = typeof(StaffLabel).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly);
                        /*
                         * StaffLabelのアクセサーを表示する
                         */
                        string message = string.Join("\n", properties.Select(property => {
                            object? value = property.GetValue(staffLabel);
                            return $"{property.Name} : {value?.ToString() ?? "NULL"}";
                        }));
                        MessageBox.Show(message, "StaffLabel プロパティ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    break;
                }
            }
        }

        /// <summary>
        /// マウスクリック処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void OnMouseClick(object sender, MouseEventArgs e) {
            /*
             * SetControl上のClick以外は受け付けない
             */
            if(sender is not Control control ||
               (GetParentControl<SetControl>(control) is null && control is not SetControl)) {
                MessageBox.Show($"ここではClick操作は禁止されています \n Parent: {(sender as Control)?.Parent?.GetType().Name ?? "Null"}", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            switch(sender) {
                case SetLabel setLabel:
                    MessageBox.Show("SetLabel-OnMouseClick");
                    break;
                case CarLabel carLabel:
                    MessageBox.Show("CarLabel-OnMouseClick");
                    break;
                case StaffLabel staffLabel:
                    /*
                     * 出勤時の点呼処理
                     * Shift＋左クリックされた場合
                     */
                    if(e.Button == MouseButtons.Left && Control.ModifierKeys == Keys.Shift) {
                        /*
                         * StaffRollCallFlagがTrueの場合は確認する
                         */
                        if(staffLabel.StaffRollCallFlag == true) {
                            switch(MessageBox.Show("出勤時の点呼を取り消しますか？", "点呼取消確認", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)) {
                                case DialogResult.Yes:
                                    /*
                                     * StaffRollCallFlagをFalseに変更してDB保存する
                                     */
                                    await UpdateLabelProperty<StaffLabel>(sender, staffLabel => staffLabel.StaffRollCallFlag = false);
                                    break;
                                case DialogResult.No:
                                    //「いいえ」の場合は変更しない
                                    break;
                            }
                        } else {
                            /*
                             * StaffRollCallFlagをTrueに変更してDB保存する
                             */
                            await UpdateLabelProperty<StaffLabel>(sender, staffLabel => staffLabel.StaffRollCallFlag = true);
                        }
                    }
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void OnMouseDoubleClick(object sender, MouseEventArgs e) {
            /*
             * SetControl上のClick以外は受け付けない
             */
            if(sender is not Control control ||
               (GetParentControl<SetControl>(control) is null && control is not SetControl)) {
                MessageBox.Show($"ここではDoubleClick操作は禁止されています \n Parent: {(sender as Control)?.Parent?.GetType().Name ?? "Null"}", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            switch(sender) {
                case SetLabel setLabel: {
                    /*
                     * 休車中の場合は帰庫点呼できない
                     */
                    if(setLabel.OperationFlag == false) {
                        MessageBox.Show("休車中です。点呼を実施できません。", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    /*
                     * SetMasterの存在確認
                     */
                    if(setLabel.SetMaster is not SetMaster setMaster) {
                        MessageBox.Show("配車先マスターが取得できません。", "帰庫点呼", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    /*
                     * 親SetControlを取得する
                     */
                    SetControl setControl = GetParentControl<SetControl>(setLabel) ?? throw new InvalidOperationException("SetControlが取得できません。");
                    /*
                     * VehicleDispatchDetailを取得する
                     */
                    VehicleDispatchDetail vehicleDispatchDetail = setControl.VehicleDispatchDetail ?? throw new InvalidOperationException("VehicleDispatchDetailが取得できません。");
                    /*
                     * LastRollCallフォームを開く
                     */
                    using LastRollCall lastRollCall = new(setMaster, vehicleDispatchDetail);
                    if(lastRollCall.ShowDialog(this) == DialogResult.OK) {
                        /*
                         * SetLabelに帰庫点呼情報を反映する
                         */
                        setLabel.LastRollCallFlag = vehicleDispatchDetail.LastRollCallFlag;
                        setLabel.LastRollCallYmdHms = vehicleDispatchDetail.LastRollCallYmdHms;
                        /*
                         * 再描画
                         */
                        setLabel.Invalidate();
                    }

                    break;
                }

                case CarLabel carLabel: {
                    MessageBox.Show("CarLabel-OnMouseDoubleClick");
                    break;
                }

                case StaffLabel staffLabel: {
                    MessageBox.Show("StaffLabel-OnMouseDoubleClick");
                    break;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseDown(object sender, MouseEventArgs e) {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseEnter(object sender, EventArgs e) {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseLeave(object sender, EventArgs e) {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseMove(object sender, MouseEventArgs e) {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseUp(object sender, MouseEventArgs e) {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnDragEnter(object sender, DragEventArgs e) {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnDragOver(object sender, DragEventArgs e) {

        }

        /// <summary>
        /// DragDrop
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e">CustumDragDropEventArgs カスタムイベント</param>
        private async void OnDragDrop(object sender, CustumDragDropEventArgs e) {
            DropPattern dropPattern = GetDropPattern(e.SourceControl, e.TargetControl);
            Debug.WriteLine(dropPattern);
            /*
             * 未対応のDropPatternを確認する
             */
            if(dropPattern == DropPattern.Unknown) {
                MessageBox.Show(
                    $"未対応のDropPatternです。新しいDropPatternを追加してください。\r\n" +
                    $"Source={e.SourceControl.GetType().Name}\r\n" +
                    $"Target={e.TargetControl.GetType().Name}");
                return;
            }
            /*
             * 
             * DB更新後にSetControlへ反映するEntityを保持する
             * 
             */
            List<(SetControl Control, VehicleDispatchDetail DisplayEntity, VehicleDispatchDetail DbEntity)> updatedControls = new();

            using AppDbContext db = new();
            try {
                /*
                 * トランザクション開始
                 */
                await using var transaction = await db.Database.BeginTransactionAsync();
                try {
                    switch(dropPattern) {
                        case DropPattern.SetControlToSetControl: {
                            /*
                             * VehicleDispatchDetail(DragParent) UPDATE
                             * ドラッグ元のSetControlを更新する
                             */
                            SetControl beforeSetControl = (SetControl)e.SourceControl;
                            VehicleDispatchDetail sourceEntity = CreateVehicleDispatchDetail(beforeSetControl.SetControlIndex);
                            VehicleDispatchDetail sourceDbEntity = await StageVehicleDispatchDetail(db, sourceEntity);
                            updatedControls.Add((beforeSetControl, sourceEntity, sourceDbEntity));
                            /*
                             * VehicleDispatchDetail(DropParent) UPDATE
                             * ドロップ先のSetControlを更新する
                             */
                            SetControl targetSetControl = (SetControl)e.TargetControl;
                            if(!ReferenceEquals(beforeSetControl, targetSetControl)) {                                                          // ReferenceEquals→ 同一インスタンスかどうかを判定する
                                VehicleDispatchDetail targetEntity = CreateVehicleDispatchDetail(targetSetControl.SetControlIndex);
                                VehicleDispatchDetail targetDbEntity = await StageVehicleDispatchDetail(db, targetEntity);
                                updatedControls.Add((targetSetControl, targetEntity, targetDbEntity));
                            }
                            break;
                        }

                        case DropPattern.SetControlToStockBox: {
                            /*
                             * VehicleDispatchDetail(DragParent) UPDATE
                             * ドラッグ元のSetControlを更新する
                             */
                            SetControl beforeSetControl = (SetControl)e.SourceControl;
                            VehicleDispatchDetail sourceEntity = CreateVehicleDispatchDetail(beforeSetControl.SetControlIndex);
                            VehicleDispatchDetail sourceDbEntity = await StageVehicleDispatchDetail(db, sourceEntity);
                            updatedControls.Add((beforeSetControl, sourceEntity, sourceDbEntity));
                            break;
                        }

                        case DropPattern.SetControlToDetailBox: {
                            /*
                             * VehicleDispatchDetail(DragParent) UPDATE
                             * ドラッグ元のSetControlを更新する
                             */
                            SetControl beforeSetControl = (SetControl)e.SourceControl;
                            VehicleDispatchDetail sourceEntity = CreateVehicleDispatchDetail(beforeSetControl.SetControlIndex);
                            VehicleDispatchDetail sourceDbEntity = await StageVehicleDispatchDetail(db, sourceEntity);
                            updatedControls.Add((beforeSetControl, sourceEntity, sourceDbEntity));
                            /*
                             * VehicleDispatchDetailBox INSERT
                             * IDは新規作成する
                             */
                            await StageVehicleDispatchDetailBox(db, CreateEntityVehicleDispatchBox(e));
                            break;
                        }

                        case DropPattern.StockBoxToSetControl: {
                            /*
                             * VehicleDispatchDetail(DropParent) UPDATE
                             * ドロップ先のSetControlを更新する
                             */
                            SetControl afterSetControl = (SetControl)e.TargetControl;
                            VehicleDispatchDetail targetEntity = CreateVehicleDispatchDetail(afterSetControl.SetControlIndex);
                            VehicleDispatchDetail targetDbEntity = await StageVehicleDispatchDetail(db, targetEntity);
                            updatedControls.Add((afterSetControl, targetEntity, targetDbEntity));
                            break;
                        }

                        case DropPattern.StockBoxToStockBox:
                            /*
                             * DB更新なし
                             */
                            break;

                        case DropPattern.StockBoxToDetailBox:
                            /*
                             * VehicleDispatchDetailBox INSERT
                             * IDは新規作成する
                             */
                            await StageVehicleDispatchDetailBox(db, CreateEntityVehicleDispatchBox(e));
                            break;

                        case DropPattern.DetailBoxToSetControl: {
                            /*
                             * VehicleDispatchDetailBox DELETE(物理削除)
                             */
                            await StageDeleteVehicleDispatchDetailBox(db, CreateEntityVehicleDispatchBox(e));
                            /*
                             * VehicleDispatchDetail(DropParent) UPDATE
                             * ドロップ先のSetControlを更新する
                             */
                            SetControl afterSetControl = (SetControl)e.TargetControl;
                            VehicleDispatchDetail targetEntity = CreateVehicleDispatchDetail(afterSetControl.SetControlIndex);
                            VehicleDispatchDetail targetDbEntity = await StageVehicleDispatchDetail(db, targetEntity);
                            updatedControls.Add((afterSetControl, targetEntity, targetDbEntity));
                            break;
                        }

                        case DropPattern.DetailBoxToStockBox:
                            /*
                             * VehicleDispatchDetailBox DELETE(物理削除)
                             */
                            await StageDeleteVehicleDispatchDetailBox(db, CreateEntityVehicleDispatchBox(e));
                            break;

                        case DropPattern.DetailBoxToDetailBox:
                            /*
                             * VehicleDispatchDetailBox UPDATE
                             * IDは既存のものを使用する
                             */
                            await StageVehicleDispatchDetailBox(db, CreateEntityVehicleDispatchBox(e));
                            break;
                    }
                    /*
                     * すべての変更をDBへ反映する
                     */
                    int affectedCount = await db.SaveChangesAsync();
                    /*
                     * トランザクションを確定する
                     */
                    await transaction.CommitAsync();
                    /*
                     * 更新結果をデバッグ出力する
                     */
                    Debug.WriteLine($"DropPattern: {dropPattern}");
                    Debug.WriteLine($"保存されたEntity数: {affectedCount}");
                    Debug.WriteLine("COMMIT成功");
                } catch {
                    /*
                     * エラー発生時はすべての変更を取り消す
                     */
                    await transaction.RollbackAsync();
                    throw;
                }
                /*
                 * COMMIT成功後にSetControlへ最新Entityを反映する
                 */
                foreach(var item in updatedControls) {
                    /*
                     * DBで生成された最新のRowVersionを取得する
                     */
                    item.DisplayEntity.RowVersion = item.DbEntity.RowVersion!.ToArray();
                    /*
                     * 最新のEntityをSetControlに保持する
                     */
                    item.Control.VehicleDispatchDetail = item.DisplayEntity;
                }
            } catch(DbUpdateConcurrencyException ex) {
                /*
                 * RowVersion競合
                 */
                Debug.WriteLine(ex);
                MessageBox.Show("他のユーザーによって配車データが更新されています。\r\n" + "最新の配車データを再読み込みします。", "同時更新エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ReloadVehicleDispatchBoard();                                                                                                   // 最新の配車データを再読み込みする

            } catch(Exception ex) {
                /*
                 * その他のエラー
                 */
                Debug.WriteLine(ex);
                MessageBox.Show(ex.ToString(), "DB更新エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ReloadVehicleDispatchBoard();                                                                                                   // DBと画面の不整合を防ぐため再読み込みする
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        protected override void OnSizeChanged(EventArgs e) {
            base.OnSizeChanged(e);
            AdjustSplitPosition();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void VehicleDispatchBoard_FormClosing(object sender, FormClosingEventArgs e) {
            DialogResult dialogResult = MessageBox.Show("アプリケーションを終了します。よろしいですか？", "Message", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            switch(dialogResult) {
                case DialogResult.OK:
                    e.Cancel = false;
                    Dispose();
                    break;
                case DialogResult.Cancel:
                    e.Cancel = true;
                    break;
            }
        }

        //----------------------------------------------------------------------------------
        //
        // Entity
        //
        //----------------------------------------------------------------------------------
        /// <summary>
        /// Entity VehicleDispatchDetailを取得する
        /// </summary>
        /// <param name="initializeFlag">初期化フラグ true:初期化する場合, false:初期化しない場合</param>
        /// <param name="setControl">SetControlは必ず存在する(0～159)</param>
        /// <param name="setLabel"></param>
        /// <param name="carLabel"></param>
        /// <param name="staffLabel1">運転手</param>
        /// <param name="staffLabel2">作業員１</param>
        /// <param name="staffLabel3">作業員２</param>
        /// <param name="staffLabel4">作業員３</param>
        /// <returns></returns>
        private VehicleDispatchDetail GetEntityVehicleDispatchDetail(bool initializeFlag,
                                                                     SetControl setControl,
                                                                     SetLabel? setLabel,
                                                                     CarLabel? carLabel,
                                                                     StaffLabel? staffLabel1,
                                                                     StaffLabel? staffLabel2,
                                                                     StaffLabel? staffLabel3,
                                                                     StaffLabel? staffLabel4) {
            SetMaster? setMaster = setLabel?.SetMaster;
            CarMaster? carMaster = carLabel?.CarMaster;
            StaffMaster? staffMaster1 = staffLabel1?.StaffMaster;
            StaffMaster? staffMaster2 = staffLabel2?.StaffMaster;
            StaffMaster? staffMaster3 = staffLabel3?.StaffMaster;
            StaffMaster? staffMaster4 = staffLabel4?.StaffMaster;

            VehicleDispatchDetail entity = new();
            switch(initializeFlag) {
                /*
                 * 配車の新規作時に使用
                 */
                case true:
                    entity.Id = Guid.NewGuid().ToString("N");                                                                                   // Recordの新規作成。32桁の16進数文字列 N(ハイフンなし)
                    entity.CellNumber = setControl.SetControlIndex;
                    entity.OperationDate = RsDateTimeOperationDate.GetDate();
                    entity.OperationFlag = CheckOperationFlag(setMaster?.SetCode, RsDateTimeOperationDate.GetDate());
                    entity.VehicleDispatchFlag = setLabel is not null;                                                                          // 2026/12/20 VehicleDispatchFlag → SetLabelが true:存在する false:存在しない
                    entity.PurposeFlag = setControl.PurposeFlag;
                    /*
                     * SetLabel
                     * Head/Bodyから初期化するので必ずSetMasterが存在する
                     */
                    entity.SetCode = setMaster?.SetCode;
                    entity.ManagedSpaceCode = setMaster?.ManagedSpaceCode;
                    entity.ClassificationCode = setMaster?.ClassificationCode;
                    entity.LastRollCallFlag = false;
                    entity.LastRollCallYmdHms = new DateTime(1900, 01, 01);
                    entity.SetMemoFlag = !string.IsNullOrEmpty(setMaster?.Remarks);
                    entity.SetMemo = setMaster?.Remarks ?? string.Empty;
                    entity.ShiftCode = 0;
                    entity.StandByFlag = false;
                    entity.AddWorkerFlag = setMaster?.AddWorkerFlag;
                    entity.ContactInfomationFlag = false;
                    entity.FaxTransmissionFlag = false;
                    /*
                     * CarLabel
                     */
                    if(carMaster is not null) {
                        entity.CarCode = carMaster.CarCode;
                        entity.CarGarageCode = carMaster.GarageCode;
                        entity.CarProxyFlag = false;
                        entity.CarMemoFlag = !string.IsNullOrEmpty(carMaster.Remarks);                                                         // RemarksがNullまたは空文字の場合はfalseで初期化する
                        entity.CarMemo = carMaster.Remarks;
                    } else {
                        entity.CarCode = null;
                        entity.CarGarageCode = null;
                        entity.CarProxyFlag = null;
                        entity.CarMemoFlag = null;
                        entity.CarMemo = null;
                    }
                    /*
                     * StaffLabel1
                     */
                    if(staffLabel1 is not null && staffMaster1 is not null) {
                        entity.StaffCode1 = staffMaster1.StaffCode;
                        entity.StaffOccupation1 = staffMaster1.Occupation;
                        entity.StaffProxyFlag1 = false;
                        entity.StaffRollCallFlag1 = false;
                        entity.StaffRollCallYmdHms1 = new DateTime(1900, 01, 01);
                        entity.StaffMemoFlag1 = !string.IsNullOrEmpty(staffMaster1.Remarks);                                                    // RemarksがNullまたは空文字の場合はfalseで初期化する
                        entity.StaffMemo1 = staffMaster1.Remarks;
                    } else {
                        entity.StaffCode1 = null;
                        entity.StaffOccupation1 = null;
                        entity.StaffProxyFlag1 = null;
                        entity.StaffRollCallFlag1 = null;
                        entity.StaffRollCallYmdHms1 = null;
                        entity.StaffMemoFlag1 = null;
                        entity.StaffMemo1 = null;
                    }
                    /*
                     * StaffLabel2
                     */
                    if(staffLabel2 is not null && staffMaster2 is not null) {
                        entity.StaffCode2 = staffMaster2.StaffCode;
                        entity.StaffOccupation2 = staffMaster2.Occupation;
                        entity.StaffProxyFlag2 = false;
                        entity.StaffRollCallFlag2 = false;
                        entity.StaffRollCallYmdHms2 = new DateTime(1900, 01, 01);
                        entity.StaffMemoFlag2 = !string.IsNullOrEmpty(staffMaster2.Remarks);                                                    // RemarksがNullまたは空文字の場合はfalseで初期化する
                        entity.StaffMemo2 = staffMaster2.Remarks;
                    } else {
                        entity.StaffCode2 = null;
                        entity.StaffOccupation2 = null;
                        entity.StaffProxyFlag2 = null;
                        entity.StaffRollCallFlag2 = null;
                        entity.StaffRollCallYmdHms2 = null;
                        entity.StaffMemoFlag2 = null;
                        entity.StaffMemo2 = null;
                    }
                    /*
                     * StaffLabel3
                     */
                    if(staffLabel3 is not null && staffMaster3 is not null) {
                        entity.StaffCode3 = staffMaster3.StaffCode;
                        entity.StaffOccupation3 = staffMaster3.Occupation;
                        entity.StaffProxyFlag3 = false;
                        entity.StaffRollCallFlag3 = false;
                        entity.StaffRollCallYmdHms3 = new DateTime(1900, 01, 01);
                        entity.StaffMemoFlag3 = !string.IsNullOrEmpty(staffMaster3.Remarks);                                                    // RemarksがNullまたは空文字の場合はfalseで初期化する
                        entity.StaffMemo3 = staffMaster3.Remarks;
                    } else {
                        entity.StaffCode3 = null;
                        entity.StaffOccupation3 = null;
                        entity.StaffProxyFlag3 = null;
                        entity.StaffRollCallFlag3 = null;
                        entity.StaffRollCallYmdHms3 = null;
                        entity.StaffMemoFlag3 = null;
                        entity.StaffMemo3 = null;
                    }
                    /*
                     * StaffLabel4
                     */
                    if(staffLabel4 is not null && staffMaster4 is not null) {
                        entity.StaffCode4 = staffMaster4.StaffCode;
                        entity.StaffOccupation4 = staffMaster4.Occupation;
                        entity.StaffProxyFlag4 = false;
                        entity.StaffRollCallFlag4 = false;
                        entity.StaffRollCallYmdHms4 = new DateTime(1900, 01, 01);
                        entity.StaffMemoFlag4 = !string.IsNullOrEmpty(staffMaster4.Remarks);                                                    // RemarksがNullまたは空文字の場合はfalseで初期化する
                        entity.StaffMemo4 = staffMaster4.Remarks;
                    } else {
                        entity.StaffCode4 = null;
                        entity.StaffOccupation4 = null;
                        entity.StaffProxyFlag4 = null;
                        entity.StaffRollCallFlag4 = null;
                        entity.StaffRollCallYmdHms4 = null;
                        entity.StaffMemoFlag4 = null;
                        entity.StaffMemo4 = null;
                    }
                    entity.InsertPcName = Environment.MachineName;
                    entity.InsertYmdHms = DateTime.Now;
                    entity.UpdatePcName = null;
                    entity.UpdateYmdHms = null;
                    entity.DeletePcName = null;
                    entity.DeleteYmdHms = null;
                    entity.DeleteFlag = false;
                    break;
                /*
                 * VehicleDispatchDetailのレコードを更新する際に使用
                 */
                case false:
                    entity.Id = setControl.VehicleDispatchDetail?.Id;
                    entity.CellNumber = setControl.SetControlIndex;
                    entity.OperationDate = setControl.VehicleDispatchDetail!.OperationDate;
                    entity.OperationFlag = setLabel?.OperationFlag ?? false;
                    entity.VehicleDispatchFlag = setLabel is not null;                                                                          // 2026-12-20 VehicleDispatchFlag → SetLabelが true:存在する false:存在しない
                    entity.PurposeFlag = setControl.VehicleDispatchDetail!.PurposeFlag;
                    /*
                     * SetLabel
                     */
                    if(setLabel is not null && setMaster is not null) {
                        entity.SetCode = setMaster.SetCode;
                        entity.ManagedSpaceCode = setLabel.ManagedSpaceCode;
                        entity.ClassificationCode = setLabel.ClassificationCode;
                        entity.LastRollCallFlag = setLabel.LastRollCallFlag;
                        entity.LastRollCallYmdHms = setLabel.LastRollCallYmdHms;
                        entity.SetMemoFlag = setLabel.SetMemoFlag;
                        entity.SetMemo = setLabel.SetMemo;
                        entity.ShiftCode = setLabel.ShiftCode;
                        entity.StandByFlag = setLabel.StandByFlag;
                        entity.AddWorkerFlag = setLabel.AddWorkerFlag;
                        entity.ContactInfomationFlag = setLabel.ContactInformationFlag;
                        entity.FaxTransmissionFlag = setLabel.FaxTransmissionFlag;
                    } else {
                        entity.SetCode = null;
                        entity.ManagedSpaceCode = null;
                        entity.ClassificationCode = null;
                        entity.LastRollCallFlag = null;
                        entity.LastRollCallYmdHms = null;
                        entity.SetMemoFlag = null;
                        entity.SetMemo = null;
                        entity.ShiftCode = null;
                        entity.StandByFlag = null;
                        entity.AddWorkerFlag = null;
                        entity.ContactInfomationFlag = null;
                        entity.FaxTransmissionFlag = null;
                    }
                    /*
                     * CarLabel
                     */
                    if(carLabel is not null && carMaster is not null) {
                        entity.CarCode = carMaster.CarCode;
                        entity.CarGarageCode = carLabel.CarGarageCode;
                        entity.CarProxyFlag = carLabel.CarProxyFlag;
                        entity.CarMemoFlag = carLabel.CarMemoFlag;
                        entity.CarMemo = carLabel.CarMemo;
                    } else {
                        entity.CarCode = null;
                        entity.CarGarageCode = null;
                        entity.CarProxyFlag = null;
                        entity.CarMemoFlag = null;
                        entity.CarMemo = null;
                    }
                    /*
                     * StaffLabel
                     */
                    if(staffLabel1 is not null && staffMaster1 is not null) {
                        entity.StaffCode1 = staffMaster1.StaffCode;
                        entity.StaffOccupation1 = staffLabel1.StaffOccupation;
                        entity.StaffProxyFlag1 = staffLabel1.StaffProxyFlag;
                        entity.StaffRollCallFlag1 = staffLabel1?.StaffRollCallFlag;
                        entity.StaffRollCallYmdHms1 = staffLabel1?.StaffRollCallYmdHms;
                        entity.StaffMemoFlag1 = staffLabel1?.StaffMemoFlag;
                        entity.StaffMemo1 = staffLabel1?.StaffMemo;
                    } else {
                        entity.StaffCode1 = null;
                        entity.StaffOccupation1 = null;
                        entity.StaffProxyFlag1 = null;
                        entity.StaffRollCallFlag1 = null;
                        entity.StaffRollCallYmdHms1 = null;
                        entity.StaffMemoFlag1 = null;
                        entity.StaffMemo1 = null;
                    }
                    /*
                     * StaffLabe2
                     */
                    if(staffLabel2 is not null && staffMaster2 is not null) {
                        entity.StaffCode2 = staffMaster2?.StaffCode;
                        entity.StaffOccupation2 = staffLabel2?.StaffOccupation;
                        entity.StaffProxyFlag2 = staffLabel2?.StaffProxyFlag;
                        entity.StaffRollCallFlag2 = staffLabel2?.StaffRollCallFlag;
                        entity.StaffRollCallYmdHms2 = staffLabel2?.StaffRollCallYmdHms;
                        entity.StaffMemoFlag2 = staffLabel2?.StaffMemoFlag;
                        entity.StaffMemo2 = staffLabel2?.StaffMemo;
                    } else {
                        entity.StaffCode2 = null;
                        entity.StaffOccupation2 = null;
                        entity.StaffProxyFlag2 = null;
                        entity.StaffRollCallFlag2 = null;
                        entity.StaffRollCallYmdHms2 = null;
                        entity.StaffMemoFlag2 = null;
                        entity.StaffMemo2 = null;
                    }
                    /*
                     * StaffLabe3
                     */
                    if(staffLabel3 is not null && staffMaster3 is not null) {
                        entity.StaffCode3 = staffMaster3?.StaffCode;
                        entity.StaffOccupation3 = staffLabel3?.StaffOccupation;
                        entity.StaffProxyFlag3 = staffLabel3?.StaffProxyFlag;
                        entity.StaffRollCallFlag3 = staffLabel3?.StaffRollCallFlag;
                        entity.StaffRollCallYmdHms3 = staffLabel3?.StaffRollCallYmdHms;
                        entity.StaffMemoFlag3 = staffLabel3?.StaffMemoFlag;
                        entity.StaffMemo3 = staffLabel3?.StaffMemo;
                    } else {
                        entity.StaffCode3 = null;
                        entity.StaffOccupation3 = null;
                        entity.StaffProxyFlag3 = null;
                        entity.StaffRollCallFlag3 = null;
                        entity.StaffRollCallYmdHms3 = null;
                        entity.StaffMemoFlag3 = null;
                        entity.StaffMemo3 = null;
                    }
                    /*
                     * StaffLabe4
                     */
                    if(staffLabel4 is not null && staffMaster4 is not null) {
                        entity.StaffCode4 = staffMaster4?.StaffCode;
                        entity.StaffOccupation4 = staffLabel4?.StaffOccupation;
                        entity.StaffProxyFlag4 = staffLabel4?.StaffProxyFlag;
                        entity.StaffRollCallFlag4 = staffLabel4?.StaffRollCallFlag;
                        entity.StaffRollCallYmdHms4 = staffLabel4?.StaffRollCallYmdHms;
                        entity.StaffMemoFlag4 = staffLabel4?.StaffMemoFlag;
                        entity.StaffMemo4 = staffLabel4?.StaffMemo;
                    } else {
                        entity.StaffCode4 = null;
                        entity.StaffOccupation4 = null;
                        entity.StaffProxyFlag4 = null;
                        entity.StaffRollCallFlag4 = null;
                        entity.StaffRollCallYmdHms4 = null;
                        entity.StaffMemoFlag4 = null;
                        entity.StaffMemo4 = null;
                    }
                    entity.InsertPcName = setControl.VehicleDispatchDetail!.InsertPcName;
                    entity.InsertYmdHms = setControl.VehicleDispatchDetail!.InsertYmdHms;
                    entity.UpdatePcName = Environment.MachineName;
                    entity.UpdateYmdHms = DateTime.Now;
                    entity.DeletePcName = null;
                    entity.DeleteYmdHms = null;
                    entity.DeleteFlag = false;
                    entity.RowVersion = setControl.VehicleDispatchDetail.RowVersion.ToArray();                                                 // RowVersionはSetControlのものを使用する
                    break;
            }
            return entity;
        }

        /// <summary>
        /// Entity VehicleDispatchDetailBoxを作成する
        /// </summary>
        /// <param name="custumDragDropEventArgs"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private VehicleDispatchDetailBox CreateEntityVehicleDispatchBox(CustumDragDropEventArgs custumDragDropEventArgs) {

            VehicleDispatchDetailBox vehicleDispatchDetailBox = new();
            vehicleDispatchDetailBox.Id = null;                                                     // ここではNullにしておく。DB保存時に新規ID作成か既存IDを流用する
            /*
             * TargetControlがDetailBoxFlowLayoutPanelの場合は、ClassificationCodeを取得する
             * その他は0を設定する
             */
            vehicleDispatchDetailBox.ClassificationCode = custumDragDropEventArgs.TargetControl switch {
                DetailBoxFlowLayoutPanel detailBoxFlowLayoutPanel => detailBoxFlowLayoutPanel.ClassificationCode,
                _ => 0
            };
            vehicleDispatchDetailBox.OperationDate = RsDateTimeOperationDate.GetDate();             // 配車日
            vehicleDispatchDetailBox.Type = custumDragDropEventArgs.DragControl.GetType().Name;     // SetLabel/CarLabel/StaffLabel
            vehicleDispatchDetailBox.Code = custumDragDropEventArgs.DragControl switch {
                SetLabel setLabel => setLabel.SetMaster!.SetCode,
                CarLabel carLabel => carLabel.CarMaster!.CarCode,
                StaffLabel staffLabel => staffLabel.StaffMaster!.StaffCode,
                _ => throw new NotImplementedException()                                            // SetLabel/CarLabel/StaffLabel以外のControlがDragされることは想定していない例外
            };
            vehicleDispatchDetailBox.MemoFlag = custumDragDropEventArgs.DragControl switch {
                SetLabel setLabel => setLabel.SetMemoFlag,
                CarLabel carLabel => carLabel.CarMemoFlag,
                StaffLabel staffLabel => staffLabel.StaffMemoFlag,
                _ => throw new NotImplementedException()                                            // SetLabel/CarLabel/StaffLabel以外のControlがDragされることは想定していない例外
            };
            vehicleDispatchDetailBox.Memo = custumDragDropEventArgs.DragControl switch {
                SetLabel setLabel => setLabel.SetMemo,
                CarLabel carLabel => carLabel.CarMemo,
                StaffLabel staffLabel => staffLabel.StaffMemo,
                _ => throw new NotImplementedException()                                            // SetLabel/CarLabel/StaffLabel以外のControlがDragされることは想定していない例外
            };
            vehicleDispatchDetailBox.InsertYmdHms = DateTime.Now;                                   // サーバー時間にしたい
            vehicleDispatchDetailBox.InsertPcName = Environment.MachineName;
            vehicleDispatchDetailBox.UpdatePcName = null;
            vehicleDispatchDetailBox.UpdateYmdHms = null;
            vehicleDispatchDetailBox.DeletePcName = null;
            vehicleDispatchDetailBox.DeleteYmdHms = null;
            vehicleDispatchDetailBox.DeleteFlag = false;
            return vehicleDispatchDetailBox;
        }

        /// <summary>
        /// 配車画面をDBの最新状態へ更新する
        /// </summary>
        private void ReloadVehicleDispatchBoard() {
            /*
             * 配車日を取得する
             */
            DateTime operationDate = RsDateTimeOperationDate.GetDate();
            /*
             * VehicleDispatchDetailを再取得して画面を作成する
             */
            CreateControlsForVehicleDispatchDetail(operationDate);
            /*
             * VehicleDispatchDetailBoxを再取得して画面を作成する
             */
            CreateControlsVehicleDispatchDetailBox(operationDate);
        }

        //----------------------------------------------------------------------------------
        //
        // DB
        //
        //----------------------------------------------------------------------------------

        /// <summary>
        /// SetControlのVehicleDispatchDetailを更新する
        /// </summary>
        /// <param name="setControl">更新対象SetControl</param>
        private async Task SaveSetControlVehicleDispatchDetail(SetControl setControl) {
            /*
             * 画面上の最新状態からVehicleDispatchDetailを作成する
             */
            VehicleDispatchDetail displayEntity = CreateVehicleDispatchDetail(setControl.SetControlIndex);
            /*
             * DB更新
             */
            using AppDbContext db = new();
            VehicleDispatchDetail dbEntity = await StageVehicleDispatchDetail(db, displayEntity);
            /*
             * DBへ反映する
             */
            await db.SaveChangesAsync();

            /*
             * DBで生成された最新のRowVersionを取得する
             */
            displayEntity.RowVersion = dbEntity.RowVersion!.ToArray();

            /*
             * 最新のEntityをSetControlに保持する
             */
            setControl.VehicleDispatchDetail = displayEntity;
        }

        /// <summary>
        /// VehicleDispatchDetail DELETE(物理削除)
        /// OperationDateのレコードを全件削除する
        /// トランザクション用
        /// </summary>
        /// <param name="db">共有DbContext</param>
        /// <param name="operationDate">配車日</param>
        private async Task StageDeleteVehicleDispatchDetail(AppDbContext db, DateTime operationDate) {
            /*
             * 対象データを取得する
             */
            List<VehicleDispatchDetail> entities = await db.VehicleDispatchDetail.Where(x => x.OperationDate == operationDate).ToListAsync();
            /*
             * データが存在する場合のみ全件削除する
             */
            if(entities.Count > 0) {
                db.VehicleDispatchDetail.RemoveRange(entities);
            }
        }

        /// <summary>
        /// VehicleDispatchDetail UPDATE
        /// トランザクション用
        /// </summary>
        /// <param name="db">共有DbContext</param>
        /// <param name="displayVehicleDispatchDetail">画面上のEntity</param>
        /// <returns>DB更新対象のEntity</returns>
        private async Task<VehicleDispatchDetail> StageVehicleDispatchDetail(AppDbContext db, VehicleDispatchDetail displayVehicleDispatchDetail) {
            /*
             * RowVersionの確認
             */
            if(displayVehicleDispatchDetail.RowVersion == null || displayVehicleDispatchDetail.RowVersion.Length != 8) {
                throw new InvalidOperationException("RowVersionが取得されていません。");
            }
            /*
             * OperationDate と CellNumber で対象レコードを取得する
             */
            VehicleDispatchDetail existing = await db.VehicleDispatchDetail.SingleAsync(x => x.OperationDate == displayVehicleDispatchDetail.OperationDate &&
                                                                                             x.CellNumber == displayVehicleDispatchDetail.CellNumber);
            /*
             * 更新対象のエンティティを取得する
             */
            var entry = db.Entry(existing);
            /*
             * 画面から渡された値を設定する
             */
            entry.CurrentValues.SetValues(displayVehicleDispatchDetail);
            /*
             * 更新対象のRowVersionを設定する
             */
            entry.Property(x => x.RowVersion).OriginalValue = displayVehicleDispatchDetail.RowVersion.ToArray();
            /*
             * RowVersionは更新対象から除外する
             */
            entry.Property(x => x.RowVersion).IsModified = false;
            return existing;
        }

        /// <summary>
        /// VehicleDispatchDetailBox INSERT・UPDATE
        /// トランザクション用
        /// </summary>
        /// <param name="db">共有DbContext</param>
        /// <param name="vehicleDispatchDetailBox"></param>
        private async Task StageVehicleDispatchDetailBox(AppDbContext db, VehicleDispatchDetailBox vehicleDispatchDetailBox) {
            /*
             * SQL Serverの現在日時を取得する
             */
            DateTime serverNow = await SqlServerDateTime.GetNowAsync(db);
            /*
             * 対象データを取得する
             */
            VehicleDispatchDetailBox? entity = await db.VehicleDispatchDetailBox.FirstOrDefaultAsync(x => x.OperationDate == vehicleDispatchDetailBox.OperationDate &&
                                                                                                          x.Type == vehicleDispatchDetailBox.Type &&
                                                                                                          x.Code == vehicleDispatchDetailBox.Code);
            if(entity == null) {
                /*
                 * データが存在しない場合は新規登録する
                 */
                vehicleDispatchDetailBox.Id = Guid.NewGuid().ToString("N");
                vehicleDispatchDetailBox.InsertPcName = Environment.MachineName;
                vehicleDispatchDetailBox.InsertYmdHms = serverNow;
                await db.VehicleDispatchDetailBox.AddAsync(vehicleDispatchDetailBox);
            } else {
                /*
                 * データが存在する場合は内容を更新する
                 */
                vehicleDispatchDetailBox.Id = entity.Id;
                vehicleDispatchDetailBox.InsertPcName = entity.InsertPcName;
                vehicleDispatchDetailBox.InsertYmdHms = entity.InsertYmdHms;
                vehicleDispatchDetailBox.UpdatePcName = Environment.MachineName;
                vehicleDispatchDetailBox.UpdateYmdHms = serverNow;
                db.Entry(entity).CurrentValues.SetValues(vehicleDispatchDetailBox);
            }
        }

        /// <summary>
        /// VehicleDispatchDetailBox DELETE(物理削除)
        /// トランザクション用
        /// </summary>
        /// <param name="db">共有DbContext</param>
        /// <param name="vehicleDispatchDetailBox"></param>
        private async Task StageDeleteVehicleDispatchDetailBox(AppDbContext db, VehicleDispatchDetailBox vehicleDispatchDetailBox) {
            /*
             * 対象データを取得する
             */
            VehicleDispatchDetailBox? entity = await db.VehicleDispatchDetailBox.FirstOrDefaultAsync(x => x.OperationDate == vehicleDispatchDetailBox.OperationDate &&
                                                                                                          x.Type == vehicleDispatchDetailBox.Type &&
                                                                                                          x.Code == vehicleDispatchDetailBox.Code);
            /*
             * データが存在する場合のみ削除する
             */
            if(entity is not null) {
                db.VehicleDispatchDetailBox.Remove(entity);
            }
        }

        /// <summary>
        /// VehicleDispatchDetailBox DELETE(物理削除)
        /// OperationDateのレコードを全件削除する
        /// トランザクション用
        /// </summary>
        /// <param name="db">共有DbContext</param>
        /// <param name="operationDate">配車日</param>
        private async Task StageDeleteVehicleDispatchDetailBox(AppDbContext db, DateTime operationDate) {
            /*
             * 対象データを取得する
             */
            List<VehicleDispatchDetailBox> entities = await db.VehicleDispatchDetailBox.Where(x => x.OperationDate == operationDate).ToListAsync();
            /*
             * データが存在する場合のみ全件削除する
             */
            if(entities.Count > 0) {
                db.VehicleDispatchDetailBox.RemoveRange(entities);
            }
        }

        /// <summary>
        /// ContextMenuStripから対象Controlを取得する
        /// </summary>
        /// <typeparam name="T">取得するControlの型</typeparam>
        /// <param name="sender">ToolStripMenuItem</param>
        /// <returns>対象Control/Null</returns>
        private static T? GetSourceControl<T>(object? sender) where T : Control {
            /*
             * ToolStripMenuItemを取得する
             */
            if(sender is not ToolStripMenuItem menuItem) {
                return null;
            }
            /*
             * 所属するToolStripを取得する
             */
            ToolStrip? toolStrip = menuItem.GetCurrentParent();
            /*
             * サブメニューを含めてContextMenuStripを検索する
             */
            while(toolStrip is ToolStripDropDown dropDown) {
                /*
                 * ContextMenuStripが見つかった場合
                 */
                if(dropDown is ContextMenuStrip contextMenuStrip) {
                    return contextMenuStrip.SourceControl as T;
                }
                /*
                 * 親のToolStripMenuItemを取得する
                 */
                toolStrip = dropDown.OwnerItem?.GetCurrentParent();
            }
            return null;
        }

        /// <summary>
        /// 親Controlから指定した型のControlを取得する
        /// </summary>
        /// <typeparam name="T">取得するControlの型</typeparam>
        /// <param name="control">検索元Control</param>
        /// <returns>対象Control/Null</returns>
        private static T? GetParentControl<T>(Control control) where T : Control {
            /*
             * 親Controlを取得する
             */
            Control? parent = control.Parent;
            /*
             * 親Controlを順番に検索する
             */
            while(parent is not null) {
                /*
                 * 指定した型のControlが見つかった場合
                 */
                if(parent is T target) {
                    return target;
                }
                /*
                 * さらに上位の親Controlを取得する
                 */
                parent = parent.Parent;
            }
            /*
             * 対象Controlが見つからなかった場合
             */
            return null;
        }

        /// <summary>
        /// Labelのプロパティを変更し、VehicleDispatchDetailを更新する
        /// </summary>
        /// <typeparam name="T">対象Labelの型</typeparam>
        /// <param name="sender">ToolStripMenuItem</param>
        /// <param name="updateAction">プロパティ変更処理</param>
        private async Task UpdateLabelProperty<T>(object sender, Action<T> updateAction) where T : Control {
            /*
             * ContextMenuStripまたは直接クリックされたLabelを取得する
             */
            T? label = sender switch {
                T control => control,
                ToolStripMenuItem => GetSourceControl<T>(sender),
                _ => null
            };

            if(label is null)
                return;

            try {
                /*
                 * 親SetControlを取得する
                 */
                SetControl setControl = GetParentControl<SetControl>(label) ?? throw new InvalidOperationException("SetControlが取得できません。");
                /*
                 * Labelのプロパティを変更する
                 */
                updateAction(label);
                /*
                 * VehicleDispatchDetail UPDATE
                 */
                await SaveSetControlVehicleDispatchDetail(setControl);
                /*
                 * Labelを再描画する
                 */
                label.Invalidate();

            } catch(DbUpdateConcurrencyException ex) {
                /*
                 * RowVersion競合
                 */
                Debug.WriteLine(ex);
                MessageBox.Show("他のユーザーによって配車データが更新されています。\r\n最新の配車データを再読み込みします。", "同時更新エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ReloadVehicleDispatchBoard();

            } catch(Exception ex) {
                /*
                 * その他のエラー
                 */
                Debug.WriteLine(ex);
                MessageBox.Show(ex.ToString(), "DB更新エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ReloadVehicleDispatchBoard();
            }
        }
    }
}
