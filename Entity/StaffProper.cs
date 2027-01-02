/*
 * 2026-10-26
 */
using Microsoft.EntityFrameworkCore;

namespace Entity {
    /// <summary>
    /// EntityFramework用のキー定義
    /// </summary>
    [PrimaryKey(nameof(StaffCode), nameof(ProperKind), nameof(ProperDate))]

    public class StaffProperMaster {
        private int _staffCode;
        private string _properKind;
        private DateTime _properDate;
        private string? _properNote;
        private string? _pdfId;
        private string _insertPcName;
        private DateTime _insertYmdHms;
        private string? _updatePcName;
        private DateTime? _updateYmdHms;
        private string? _deletePcName;
        private DateTime? _deleteYmdHms;
        private bool _deleteFlag;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public StaffProperMaster() {
            _staffCode = 0;
            _properKind = string.Empty;
            _properDate = new DateTime(1900,01,01);
            _properNote = null;
            _pdfId = null;
            _insertPcName = string.Empty;
            _insertYmdHms = new DateTime(1900, 01, 01);
            _updatePcName = null;
            _updateYmdHms = null;
            _deletePcName = null;
            _deleteYmdHms = null;
            _deleteFlag = false;
        }
        /// <summary>
        /// 従業員コード
        /// </summary>
        public int StaffCode {
            get => _staffCode;
            set => _staffCode = value;
        }
        /// <summary>
        /// 診断の種類
        /// </summary>
        public string ProperKind {
            get => _properKind;
            set => _properKind = value;
        }
        /// <summary>
        /// 診断日
        /// </summary>
        public DateTime ProperDate {
            get => _properDate;
            set => _properDate = value;
        }
        /// <summary>
        /// 備考
        /// </summary>
        public string? ProperNote {
            get => _properNote;
            set => _properNote = value;
        }
        /// <summary>
        /// PDFファイルのID
        /// </summary>
        public string? PdfId {
            get => _pdfId;
            set => _pdfId = value;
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
