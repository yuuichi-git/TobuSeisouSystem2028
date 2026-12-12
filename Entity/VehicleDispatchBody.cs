/*
 * 2026-10-26
 */
using Microsoft.EntityFrameworkCore;

namespace Entity {
    /// <summary>
    /// EntityFramework用のキー定義
    /// </summary>
    [PrimaryKey(nameof(Id))]

    public class VehicleDispatchBody {
        private string _id = string.Empty;
        private int _setCode = 0;
        private string _dayOfWeek = string.Empty;
        private int? _carCode = null;
        private int? _staffCode1 = null;
        private int? _staffCode2 = null;
        private int? _staffCode3 = null;
        private int? _staffCode4 = null;
        private int _FinancialYear = 1900;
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
        /// 配車先コード
        /// リレーションのキーとなるため、NULLには出来ない
        /// </summary>
        public int SetCode {
            get => _setCode;
            set => _setCode = value;
        }
        /// <summary>
        /// 配車曜日
        /// </summary>
        public string DayOfWeek {
            get => _dayOfWeek;
            set => _dayOfWeek = value;
        }
        /// <summary>
        /// 車両コード
        /// </summary>
        public int? CarCode {
            get => _carCode;
            set => _carCode = value;
        }
        /// <summary>
        /// 従事者コード１
        /// </summary>
        public int? StaffCode1 {
            get => _staffCode1;
            set => _staffCode1 = value;
        }
        /// <summary>
        /// 従事者コード２
        /// </summary>
        public int? StaffCode2 {
            get => _staffCode2;
            set => _staffCode2 = value;
        }
        /// <summary>
        /// 従事者コード３
        /// </summary>
        public int? StaffCode3 {
            get => _staffCode3;
            set => _staffCode3 = value;
        }
        /// <summary>
        /// 従事者コード４
        /// </summary>
        public int? StaffCode4 {
            get => _staffCode4;
            set => _staffCode4 = value;
        }
        /// <summary>
        /// 会計年度
        /// リレーションのキーとなるため、NULLには出来ない
        /// </summary>
        public int FinancialYear {
            get => _FinancialYear;
            set => _FinancialYear = value;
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
