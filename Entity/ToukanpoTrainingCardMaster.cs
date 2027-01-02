/*
 * 2027-01-02
 */
using Microsoft.EntityFrameworkCore;

namespace Entity {
    /// <summary>
    /// EntityFramework用のキー定義
    /// </summary>
    [PrimaryKey(nameof(StaffCode))]

    public class ToukanpoTrainingCardMaster {
        private int _staffCode;
        private int? _unionCode;
        private string _name;
        private string? _nameKana;
        private string? _companyName;
        private string? _cardName;
        private DateTime? _certificationDate;
        private byte[]? _picture;
        private string? _memo;
        private string _insertPcName;
        private DateTime _insertYmdHms;
        private string? _updatePcName;
        private DateTime? _updateYmdHms;
        private string? _deletePcName;
        private DateTime? _deleteYmdHms;
        private bool _deleteFlag;

        /// <summary>
        /// 
        /// </summary>
        public ToukanpoTrainingCardMaster() {
            _staffCode = 0;
            _unionCode = null;
            _name = string.Empty;
            _nameKana = null;
            _companyName = null;
            _cardName = null;
            _certificationDate = null;
            _picture = null;
            _memo = null;
            _insertPcName = string.Empty;
            _insertYmdHms = new DateTime(1900, 01, 01);
            _updatePcName = null;
            _updateYmdHms = null;
            _deletePcName = null;
            _deleteYmdHms = null;
            _deleteFlag = false;
        }   

        public int StaffCode {
            get => _staffCode;
            set => _staffCode = value;
        }
        public int? UnionCode {
            get => _unionCode;
            set => _unionCode = value;
        }
        public string Name {
            get => _name;
            set => _name = value;
        }
        public string? NameKana {
            get => _nameKana;
            set => _nameKana = value;
        }
        public string? CompanyName {
            get => _companyName;
            set => _companyName = value;
        }
        public string? CardName {
            get => _cardName;
            set => _cardName = value;
        }
        public DateTime? CertificationDate {
            get => _certificationDate;
            set => _certificationDate = value;
        }
        public byte[]? Picture {
            get => _picture;
            set => _picture = value;
        }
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
