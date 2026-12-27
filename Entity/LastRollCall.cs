/*
 * 2026-12-27
 */
using System.ComponentModel.DataAnnotations;

using Microsoft.EntityFrameworkCore;

namespace Entity {
    /// <summary>
    /// EntityFramework用のキー定義
    /// </summary>
    [PrimaryKey(nameof(SetCode), nameof(OperationDate))]

    public class LastRollCallMaster {
        private int _setCode = 0;
        private DateTime _operationDate = new DateTime(1900, 01, 01);
        private DateTime? _firstRollCallYmdHms = null;
        private int? _lastPlantCount = null;
        private string? _lastPlantName = null;
        private DateTime? _lastPlantYmdHms = null;
        private DateTime? _lastRollCallYmdHms = null;
        private TimeSpan? _continuousDrivingTime = null;
        private decimal? _firstOdoMeter = null;
        private decimal? _lastOdoMeter = null;
        private decimal? _oilAmount = null;
        private string _insertPcName = string.Empty;
        private DateTime _insertYmdHms = new DateTime(1900, 01, 01);
        private string? _updatePcName = null;
        private DateTime? _updateYmdHms = null;
        private string? _deletePcName = null;
        private DateTime? _deleteYmdHms = null;
        private bool _deleteFlag = false;
        private byte[] _rowVersion = [];

        /// <summary>
        /// 配車先コード
        /// </summary>
        public int SetCode {
            get => _setCode;
            set => _setCode = value;
        }
        /// <summary>
        /// 点呼日(配車日)
        /// </summary>
        public DateTime OperationDate {
            get => _operationDate;
            set => _operationDate = value;
        }
        /// <summary>
        /// 出庫時日時
        /// </summary>
        public DateTime? FirstRollCallYmdHms {
            get => _firstRollCallYmdHms;
            set => _firstRollCallYmdHms = value;
        }
        /// <summary>
        /// 搬入回数
        /// </summary>
        public int? LastPlantCount {
            get => _lastPlantCount;
            set => _lastPlantCount = value;
        }
        /// <summary>
        /// 最終運搬場所
        /// </summary>
        public string? LastPlantName {
            get => _lastPlantName;
            set => _lastPlantName = value;
        }
        /// <summary>
        /// 最終運搬日時
        /// </summary>
        public DateTime? LastPlantYmdHms {
            get => _lastPlantYmdHms;
            set => _lastPlantYmdHms = value;
        }
        /// <summary>
        /// 帰社日時
        /// </summary>
        public DateTime? LastRollCallYmdHms {
            get => _lastRollCallYmdHms;
            set => _lastRollCallYmdHms = value;
        }
        /// <summary>
        /// 連続走行時間
        /// </summary>
        public TimeSpan? ContinuousDrivingTime {
            get => _continuousDrivingTime;
            set => _continuousDrivingTime = value;
        }
        /// <summary>
        /// 出庫時メーター
        /// </summary>
        public decimal? FirstOdoMeter {
            get => _firstOdoMeter;
            set => _firstOdoMeter = value;
        }
        /// <summary>
        /// 帰庫時メーター
        /// </summary>
        public decimal? LastOdoMeter {
            get => _lastOdoMeter;
            set => _lastOdoMeter = value;
        }
        /// <summary>
        /// 給油量
        /// </summary>
        public decimal? OilAmount {
            get => _oilAmount;
            set => _oilAmount = value;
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
        /// 楽観的同時実行制御用のRowVersion
        /// </summary>
        [Timestamp]
        public byte[] RowVersion {
            get => _rowVersion;
            set => _rowVersion = value;
        }
    }
}
