/*
 * 2026-10-07
 */
using Microsoft.EntityFrameworkCore;

namespace Entity {
    /// <summary>
    /// EntityFramework用のキー定義
    /// </summary>
    [PrimaryKey(nameof(Code))]

    public class ClassificationMaster {
        private int _code = 0;
        private string _name = string.Empty;
        private int _locationCode = 0;
        private string _insertPcName = string.Empty;
        private DateTime _insertYmdHms = new DateTime(1900, 1, 1);
        private string? _updatePcName;
        private DateTime? _updateYmdHms;
        private string? _deletePcName;
        private DateTime? _deleteYmdHms;
        private bool _deleteFlag = false;

        /// <summary>
        /// 分類コード
        /// </summary>
        public int Code {
            get => _code;
            set => _code = value;
        }
        /// <summary>
        /// 分類名
        /// </summary>
        public string Name {
            get => _name;
            set => _name = value;
        }
        /// <summary>
        /// 使用場所
        /// 1:VehicleDispatch 2:DetailBox
        /// </summary>
        public int LocationCode {
            get => _locationCode;
            set => _locationCode = value;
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
