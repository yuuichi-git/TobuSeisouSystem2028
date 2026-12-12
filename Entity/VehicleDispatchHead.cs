/*
 * 2026-10-26
 */
using Microsoft.EntityFrameworkCore;

namespace Entity {
    /// <summary>
    /// EntityFramework用のキー定義
    /// </summary>
    [PrimaryKey(nameof(Id))]

    public class VehicleDispatchHead {
        private string _id = string.Empty;
        private int _cellNumber = 0;
        private bool _vehicleDispatchFlag = false;
        private bool _purposeFlag = false;
        private int _setCode = 0;
        private int _financialYear = 1900;
        private string _insertPcName = string.Empty;
        private DateTime _insertYmdHms = new(1900, 01, 01);
        private string? _updatePcName = null;
        private DateTime? _updateYmdHms = null;
        private string? _deletePcName = null;
        private DateTime? _deleteYmdHms = null;
        private bool _deleteFlag = false;

        /// <summary>
        /// 一意に識別する文字列を取得または設定します。
        /// </summary>
        public string Id {
            get => _id;
            set => _id = value;
        }
        /// <summary>
        /// 配車板上のCellの位置
        /// </summary>
        public int CellNumber {
            get => _cellNumber;
            set => _cellNumber = value;
        }
        /// <summary>
        /// 配車フラグ
        /// true:配車の割当てが有る false:割当てが無い
        /// </summary>
        public bool VehicleDispatchFlag {
            get => _vehicleDispatchFlag;
            set => _vehicleDispatchFlag = value;
        }
        /// <summary>
        /// SetControlの形状
        /// true:２列 false:１列
        /// </summary>
        public bool PurposeFlag {
            get => _purposeFlag;
            set => _purposeFlag = value;
        }
        /// <summary>
        /// 配車先コード
        /// リレーションのキーとなるため、NULLには出来ない
        /// </summary>
        public int SetCode {
            get => _setCode;
            set => _setCode = value;
        }
        /// <summary>
        /// 配車年度
        /// リレーションのキーとなるため、NULLには出来ない
        /// </summary>
        public int FinancialYear {
            get => _financialYear;
            set => _financialYear = value;
        }
        public string InsertPcName {
            get => _insertPcName;
            set => _insertPcName = value;
        }
        public DateTime InsertYmdHms {
            get => _insertYmdHms;
            set => _insertYmdHms = value;
        }
        public string? UpdatePcName {
            get => _updatePcName;
            set => _updatePcName = value;
        }
        public DateTime? UpdateYmdHms {
            get => _updateYmdHms;
            set => _updateYmdHms = value;
        }
        public string? DeletePcName {
            get => _deletePcName;
            set => _deletePcName = value;
        }
        public DateTime? DeleteYmdHms {
            get => _deleteYmdHms;
            set => _deleteYmdHms = value;
        }
        public bool DeleteFlag {
            get => _deleteFlag;
            set => _deleteFlag = value;
        }

        /// <summary>
        /// ListVehicleDispatchBodyを保持するプロパティ
        /// Listにしている理由は日曜～土曜の曜日ごとに車両を割り当てるため
        /// </summary>
        public virtual List<VehicleDispatchBody> ListVehicleDispatchBody {
            get; set;
        } = new();
    }
}
