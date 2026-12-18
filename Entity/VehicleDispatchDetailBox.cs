using Microsoft.EntityFrameworkCore;

namespace Entity {
    /// <summary>
    /// EntityFramework用のキー定義
    /// </summary>
    [PrimaryKey(nameof(OperationDate), nameof(Code))]

    public class VehicleDispatchDetailBox {
        private string? _id = string.Empty;
        private int _classificationCode = 0;
        private DateTime _operationDate = new DateTime(1900, 01, 01);
        private string _type = string.Empty;
        private int _code = 0;
        private bool? _memoFlag = false;
        private string? _memo = string.Empty;
        private string _insertPcName = string.Empty;
        private DateTime _insertYmdHms = new DateTime(1900, 01, 01);
        private string? _updatePcName = null;
        private DateTime? _updateYmdHms = null;
        private string? _deletePcName = null;
        private DateTime? _deleteYmdHms = null;
        private bool _deleteFlag = false;

        public string? Id {
            get => _id;
            set => _id = value;
        }
        /// <summary>
        /// 分類コード
        /// </summary>
        public int ClassificationCode {
            get => _classificationCode;
            set => _classificationCode = value;
        }
        /// <summary>
        /// 配車日
        /// </summary>
        public DateTime OperationDate {
            get => _operationDate;
            set => _operationDate = value;
        }
        /// <summary>
        /// Labelの種類
        /// SetLabel/CarLabel/StaffLabel
        /// </summary>
        public string Type {
            get => _type;
            set => _type = value;
        }
        /// <summary>
        /// 各コード
        /// SetCode/CarCode/StaffCode
        /// </summary>
        public int Code {
            get => _code;
            set => _code = value;
        }
        /// <summary>
        /// メモフラグ
        /// true:メモが存在する false:メモが存在しない
        /// </summary>
        public bool? MemoFlag {
            get => _memoFlag;
            set => _memoFlag = value;
        }
        /// <summary>
        /// メモ
        /// </summary>
        public string? Memo {
            get => _memo;
            set => _memo = value;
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
    }
}
