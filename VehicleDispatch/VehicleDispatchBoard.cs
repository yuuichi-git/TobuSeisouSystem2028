/*
 * 2026-10-14
 */
using System.Diagnostics;

using Common;

using Dao;

using Entity;

using Microsoft.EntityFrameworkCore;

using RisControls;

using StockBoxs;

using Vo;

namespace VehicleDispatch {

    public partial class VehicleDispatchBoard : Form {
        private readonly Board _board;
        /*
         * 参照
         */
        private Form _parentForm;
        private RsScreenForm _rsScreenForm = new();
        private DetailBoxBase _detailBoxBase = new();
        private StockBox? _stockBoxs = null;
        /*
         * Entity
         */
        private List<SetMaster> _listSetMaster;
        private List<CarMaster> _listCarMaster;
        private List<StaffMaster> _listStaffMaster;
        /*
         * Vo
         */
        private InitializeVo _initializeVo;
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
        public VehicleDispatchBoard(InitializeVo initializeVo, Form parentForm) {
            /*
             * Entity
             */
            _listSetMaster = new();
            _listCarMaster = new();
            _listStaffMaster = new();

            _initializeVo = initializeVo;
            _parentForm = parentForm;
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
                    CreateVehicleDispatchDetail(RsDateTimeOperationDate.GetDate());
                    CreateVehicleDispatchDetailBox(RsDateTimeOperationDate.GetDate());
                }
                break;
            }
        }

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
        private void CreateVehicleDispatchHeadBody() {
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
            string dayOfWeek = RsDateTimeOperationDate.GetDate().DayOfWeek switch{
                DayOfWeek.Sunday    => "日",
                DayOfWeek.Monday    => "月",
                DayOfWeek.Tuesday   => "火",
                DayOfWeek.Wednesday => "水",
                DayOfWeek.Thursday  => "木",
                DayOfWeek.Friday    => "金",
                DayOfWeek.Saturday  => "土",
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
                        if(code.HasValue &&
                           _staffMasterMap.TryGetValue(code.Value, out var staff)) {
                            return staff;
                        }
                        return null;
                    }).ToList();
                }

                /*
                 * Controlを追加する
                 */
                _board.AddSetControl(i,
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
        private void CreateVehicleDispatchDetail(DateTime operationDate) {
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
                    if (code.HasValue && _staffMasterMap.TryGetValue(code.Value, out var staff)){
                        return staff;
                    }
                    return null;
                }).ToList();
                /*
                 * Controlを追加する
                 */
                _board.AddSetControl(i,
                                     vehicleDispatchDetail.VehicleDispatchFlag,
                                     vehicleDispatchDetail.PurposeFlag,
                                     setMaster?.NumberOfPeople ?? 0,
                                     setMaster,
                                     carMaster,
                                     listStaffMaster
                );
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
        private void CreateVehicleDispatchDetailBox(DateTime operationDate) {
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


        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private List<VehicleDispatchDetail> CreateListVehicleDispatchDetail() {
            List<VehicleDispatchDetail> listVehicleDispatchDetail = new();
            // 配車日の変更を禁止
            RsDateTimeOperationDate.Enabled = false;

            foreach(SetControl setControl in _board.GetAllSetControls()) {
                SetLabel? setLabel = setControl.GetSetLabel();
                CarLabel? carLabel = setControl.GetCarLabel();
                StaffLabel? staffLabel1 = setControl.GetStaffLabel(0);
                StaffLabel? staffLabel2 = setControl.GetStaffLabel(1);
                StaffLabel? staffLabel3 = setControl.GetStaffLabel(2);
                StaffLabel? staffLabel4 = setControl.GetStaffLabel(3);
                VehicleDispatchDetail vehicleDispatchDetail = CreateVehicleDispatchDetail(setControl, setLabel, carLabel, staffLabel1, staffLabel2, staffLabel3, staffLabel4);
                listVehicleDispatchDetail.Add(vehicleDispatchDetail);
            }

            // 配車日の変更を許可
            RsDateTimeOperationDate.Enabled = true;
            return listVehicleDispatchDetail;
        }

        /// <summary>
        /// VehicleDispatchDetailを作成する
        /// </summary>
        /// <param name="setControl">SetControlは必ず存在する(0～159)</param>
        /// <param name="setLabel"></param>
        /// <param name="carLabel"></param>
        /// <param name="staffLabel1">運転手</param>
        /// <param name="staffLabel2">作業員１</param>
        /// <param name="staffLabel3">作業員２</param>
        /// <param name="staffLabel4">作業員３</param>
        /// <returns></returns>
        private VehicleDispatchDetail CreateVehicleDispatchDetail(SetControl setControl, SetLabel? setLabel, CarLabel? carLabel, StaffLabel? staffLabel1, StaffLabel? staffLabel2, StaffLabel? staffLabel3, StaffLabel? staffLabel4) {
            VehicleDispatchDetail vehicleDispatchDetail = new();
            vehicleDispatchDetail.Id = Guid.NewGuid().ToString("N");    // 32桁の16進数文字列 N(ハイフンなし)
            vehicleDispatchDetail.CellNumber = setControl.SetControlIndex;
            vehicleDispatchDetail.OperationDate = RsDateTimeOperationDate.GetDate();
            vehicleDispatchDetail.OperationFlag = CheckOperationFlag(setControl.GetSetLabel()?.SetMaster.SetCode ?? 0, RsDateTimeOperationDate.GetDate());
            vehicleDispatchDetail.VehicleDispatchFlag = setControl.VehicleDispatchFlag;
            vehicleDispatchDetail.PurposeFlag = setControl.PurposeFlag;
            /*
             * SetLabel
             */
            vehicleDispatchDetail.SetCode = setLabel?.SetMaster.SetCode;
            vehicleDispatchDetail.ManagedSpaceCode = setLabel?.SetMaster.ManagedSpaceCode;
            vehicleDispatchDetail.ClassificationCode = setLabel?.SetMaster.ClassificationCode;
            vehicleDispatchDetail.LastRollCallFlag = setLabel?.LastRollCallFlag;
            vehicleDispatchDetail.LastRollCallYmdHms = setLabel?.LastRollCallYmdHms;
            vehicleDispatchDetail.SetMemoFlag = setLabel?.SetMemoFlag;
            vehicleDispatchDetail.SetMemo = setLabel?.SetMemo;
            vehicleDispatchDetail.ShiftCode = setLabel?.ShiftCode;
            vehicleDispatchDetail.StandByFlag = setLabel?.StandByFlag;
            vehicleDispatchDetail.AddWorkerFlag = setLabel?.AddWorkerFlag;
            vehicleDispatchDetail.ContactInfomationFlag = setLabel?.ContactInfomationFlag;
            vehicleDispatchDetail.FaxTransmissionFlag = setLabel?.FaxTransmissionFlag;
            /*
             * CarLabel
             */
            vehicleDispatchDetail.CarCode = carLabel?.CarMaster.CarCode;
            vehicleDispatchDetail.CarGarageCode = carLabel?.CarGarageCode;
            vehicleDispatchDetail.CarProxyFlag = carLabel?.CarProxyFlag;
            vehicleDispatchDetail.CarMemoFlag = carLabel?.CarMemoFlag;
            vehicleDispatchDetail.CarMemo = carLabel?.CarMemo;
            /*
             * StaffLabel
             */
            vehicleDispatchDetail.StaffCode1 = staffLabel1?.StaffMaster.StaffCode;
            vehicleDispatchDetail.StaffOccupation1 = staffLabel1?.StaffOccupation;
            vehicleDispatchDetail.StaffProxyFlag1 = staffLabel1?.StaffProxyFlag;
            vehicleDispatchDetail.StaffRollCallFlag1 = staffLabel1?.StaffRollCallFlag;
            vehicleDispatchDetail.StaffRollCallYmdHms1 = staffLabel1?.StaffRollCallYmdHms;
            vehicleDispatchDetail.StaffMemoFlag1 = staffLabel1?.StaffMemoFlag;
            vehicleDispatchDetail.StaffMemo1 = staffLabel1?.StaffMemo;

            vehicleDispatchDetail.StaffCode2 = staffLabel2?.StaffMaster.StaffCode;
            vehicleDispatchDetail.StaffOccupation2 = staffLabel2?.StaffOccupation;
            vehicleDispatchDetail.StaffProxyFlag2 = staffLabel2?.StaffProxyFlag;
            vehicleDispatchDetail.StaffRollCallFlag2 = staffLabel2?.StaffRollCallFlag;
            vehicleDispatchDetail.StaffRollCallYmdHms2 = staffLabel2?.StaffRollCallYmdHms;
            vehicleDispatchDetail.StaffMemoFlag2 = staffLabel2?.StaffMemoFlag;
            vehicleDispatchDetail.StaffMemo2 = staffLabel2?.StaffMemo;

            vehicleDispatchDetail.StaffCode3 = staffLabel3?.StaffMaster.StaffCode;
            vehicleDispatchDetail.StaffOccupation3 = staffLabel3?.StaffOccupation;
            vehicleDispatchDetail.StaffProxyFlag3 = staffLabel3?.StaffProxyFlag;
            vehicleDispatchDetail.StaffRollCallFlag3 = staffLabel3?.StaffRollCallFlag;
            vehicleDispatchDetail.StaffRollCallYmdHms3 = staffLabel3?.StaffRollCallYmdHms;
            vehicleDispatchDetail.StaffMemoFlag3 = staffLabel3?.StaffMemoFlag;
            vehicleDispatchDetail.StaffMemo3 = staffLabel3?.StaffMemo;

            vehicleDispatchDetail.StaffCode4 = staffLabel4?.StaffMaster.StaffCode;
            vehicleDispatchDetail.StaffOccupation4 = staffLabel4?.StaffOccupation;
            vehicleDispatchDetail.StaffProxyFlag4 = staffLabel4?.StaffProxyFlag;
            vehicleDispatchDetail.StaffRollCallFlag4 = staffLabel4?.StaffRollCallFlag;
            vehicleDispatchDetail.StaffRollCallYmdHms4 = staffLabel4?.StaffRollCallYmdHms;
            vehicleDispatchDetail.StaffMemoFlag4 = staffLabel4?.StaffMemoFlag;
            vehicleDispatchDetail.StaffMemo4 = staffLabel4?.StaffMemo;

            vehicleDispatchDetail.InsertPcName = Environment.MachineName;
            vehicleDispatchDetail.InsertYmdHms = DateTime.Now;
            vehicleDispatchDetail.UpdatePcName = null;
            vehicleDispatchDetail.UpdateYmdHms = null;
            vehicleDispatchDetail.DeletePcName = null;
            vehicleDispatchDetail.DeleteYmdHms = null;
            vehicleDispatchDetail.DeleteFlag = false;

            return vehicleDispatchDetail;
        }

        /// <summary>
        /// 対象の稼働日が配車対象日かを返す
        /// </summary>
        /// <param name="listSetMaster">配車先リスト</param>
        /// <param name="setCode">配車先コード</param>
        /// <param name="ymdHms">稼働日</param>
        /// <returns>true:配車 false:休車</returns>
        private bool CheckOperationFlag(int setCode, DateTime ymdHms) {
            if(setCode == 0)
                return false;

            if(!_setMasterMap.TryGetValue(setCode, out var setMaster))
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
        /// 
        /// </summary>
        /// <param name="listVehicleDispatchDetail"></param>
        /// <returns></returns>
        private async Task SaveVehicleDispatchDetail(List<VehicleDispatchDetail> listVehicleDispatchDetail) {
            using AppDbContext db = new();
            await using var tran = await db.Database.BeginTransactionAsync();
            try {
                DateTime operationDate = listVehicleDispatchDetail.First().OperationDate;
                var oldData = await db.VehicleDispatchDetail.Where(x => x.OperationDate == operationDate).ToListAsync();
                db.VehicleDispatchDetail.RemoveRange(oldData);
                await db.VehicleDispatchDetail.AddRangeAsync(listVehicleDispatchDetail);
                await db.SaveChangesAsync();
                await tran.CommitAsync();
            } catch {
                await tran.RollbackAsync();
                throw;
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
                /*
                 * ファイル
                 */
                case "ToolStripMenuItemInitializeVehicleDispatchBoard":
                    DialogResult dialogResult = MessageBox.Show("配車を本番データで初期化します。本当によろしいですか？", "Message", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                    switch(dialogResult) {
                        case DialogResult.OK:
                            CreateVehicleDispatchHeadBody();
                            List<VehicleDispatchDetail> listVehicleDispatchDetail = CreateListVehicleDispatchDetail();
                            await SaveVehicleDispatchDetail(listVehicleDispatchDetail);
                            break;
                        case DialogResult.Cancel:
                            break;
                    }
                    break;
                case "ToolStripMenuItemExit":
                    Close();
                    break;
                /*
                 * 表示
                 */
                case "ToolStripMenuItemStockBoxs":
                    if(_stockBoxs is null || _stockBoxs.IsDisposed) {
                        _stockBoxs = new(_board, _listSetMaster, _listCarMaster, _listStaffMaster);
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
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseClick(object sender, MouseEventArgs e) {
            switch(sender) {
                case SetControl setControl:
                    MessageBox.Show("SetControl-OnMouseClick");
                    break;
                case SetLabel setLabel:
                    MessageBox.Show("SetLabel-OnMouseClick");
                    break;
                case CarLabel carLabel:
                    MessageBox.Show("CarLabel-OnMouseClick");
                    break;
                case StaffLabel staffLabel:
                    MessageBox.Show("StaffLabel-OnMouseClick");
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseDoubleClick(object sender, MouseEventArgs e) {
            switch(sender) {
                case SetControl setControl:
                    MessageBox.Show("SetControl-OnMouseDoubleClick");
                    break;
                case SetLabel setLabel:
                    MessageBox.Show("SetLabel-OnMouseDoubleClick");
                    break;
                case CarLabel carLabel:
                    MessageBox.Show("CarLabel-OnMouseDoubleClick");
                    break;
                case StaffLabel staffLabel:
                    MessageBox.Show("StaffLabel-OnMouseDoubleClick");
                    break;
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
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e">BoardDragDropEventArgs カスタムイベント</param>
        private void OnDragDrop(object sender, CustumDragDropEventArgs e) {
            DropPattern dropPattern = GetDropPattern(e.SourceControl, e.TargetControl);
            Debug.WriteLine(dropPattern);

            switch(dropPattern) {
                case DropPattern.SetControlToSetControl:

                    break;

                case DropPattern.SetControlToStockBox:

                    break;

                case DropPattern.SetControlToDetailBox:

                    break;

                case DropPattern.StockBoxToSetControl:

                    break;

                case DropPattern.StockBoxToStockBox:

                    break;

                case DropPattern.StockBoxToDetailBox:

                    break;

                case DropPattern.DetailBoxToSetControl:

                    break;

                case DropPattern.DetailBoxToStockBox:

                    break;

                case DropPattern.DetailBoxToDetailBox:

                    break;

                default:
                    MessageBox.Show(
                        $"未対応のDropPatternです。\r\n" +
                        $"Source={e.SourceControl.GetType().Name}\r\n" +
                        $"Target={e.TargetControl.GetType().Name}");
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Panel2_SizeChanged(object sender, EventArgs e) {
            _detailBoxBase.Size = ((Panel)sender).Size;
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
    }
}
