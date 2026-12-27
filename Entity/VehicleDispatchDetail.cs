/*
 * 2023-12-31
 */
using System.ComponentModel.DataAnnotations;

using Microsoft.EntityFrameworkCore;

namespace Entity {
    /// <summary>
    /// EntityFramework用のキー定義
    /// </summary>
    [PrimaryKey(nameof(CellNumber), nameof(OperationDate))]
    
    public class VehicleDispatchDetail {
        private string? _id = null;
        private int _cellNumber = 0;
        private DateTime _operationDate = new DateTime(1900, 01, 01);
        private bool _operationFlag = false;
        private bool _vehicleDispatchFlag = false;
        private bool _purposeFlag = false;
        private int? _setCode = null;
        private int? _managedSpaceCode = null;
        private int? _classificationCode = null;
        private bool? _lastRollCallFlag = null;
        private DateTime? _lastRollCallYmdHms = null;
        private bool? _setMemoFlag = null;
        private string? _setMemo = null;
        private int? _shiftCode = null;
        private bool? _standByFlag = null;
        private bool? _addWorkerFlag = null;
        private bool? _contactInfomationFlag = null;
        private bool? _faxTransmissionFlag = null;
        private int? _carCode = null;
        private int? _carGarageCode = null;
        private bool? _carProxyFlag = null;
        private bool? _carMemoFlag = null;
        private string? _carMemo = null;
        private int? _staffCode1 = null;
        private int? _staffOccupation1 = null;
        private bool? _staffProxyFlag1 = null;
        private bool? _staffRollCallFlag1 = null;
        private DateTime? _staffRollCallYmdHms1 = null;
        private bool? _staffMemoFlag1 = null;
        private string? _staffMemo1 = null;
        private int? _staffCode2 = null;
        private int? _staffOccupation2 = null;
        private bool? _staffProxyFlag2 = null;
        private bool? _staffRollCallFlag2 = null;
        private DateTime? _staffRollCallYmdHms2 = null;
        private bool? _staffMemoFlag2 = null;
        private string? _staffMemo2 = null;
        private int? _staffCode3 = null;
        private int? _staffOccupation3 = null;
        private bool? _staffProxyFlag3 = null;
        private bool? _staffRollCallFlag3 = null;
        private DateTime? _staffRollCallYmdHms3 = null;
        private bool? _staffMemoFlag3 = null;
        private string? _staffMemo3 = null;
        private int? _staffCode4 = null;
        private int? _staffOccupation4 = null;
        private bool? _staffProxyFlag4 = null;
        private bool? _staffRollCallFlag4 = null;
        private DateTime? _staffRollCallYmdHms4 = null;
        private bool? _staffMemoFlag4 = null;
        private string? _staffMemo4 = null;
        private string _insertPcName = string.Empty;
        private DateTime _insertYmdHms = new DateTime(1900, 01, 01);
        private string? _updatePcName = null;
        private DateTime? _updateYmdHms = null;
        private string? _deletePcName = null;
        private DateTime? _deleteYmdHms = null;
        private bool _deleteFlag = false;
        private byte[] _rowVersion = [];

        /// <summary>
        /// 一意に識別する文字列を取得または設定します。
        /// </summary>
        public string? Id {
            get => _id;
            set => _id = value;
        }
        /// <summary>
        /// 配車表№
        /// 0～199の番号
        /// </summary>
        public int CellNumber {
            get => _cellNumber;
            set => _cellNumber = value;
        }
        /// <summary>
        /// 稼働日
        /// </summary>
        public DateTime OperationDate {
            get => _operationDate;
            set => _operationDate = value;
        }
        /// <summary>
        /// 稼働フラグ
        /// true:稼働日 false:休車
        /// </summary>
        public bool OperationFlag {
            get => _operationFlag;
            set => _operationFlag = value;
        }
        /// <summary>
        /// 配車フラグ
        /// true:配車されている false:配車されていない
        /// </summary>
        public bool VehicleDispatchFlag {
            get => _vehicleDispatchFlag;
            set => _vehicleDispatchFlag = value;
        }
        /// <summary>
        /// H_SetControlの形状
        /// true:2列 false:1列
        /// </summary>
        public bool PurposeFlag {
            get => _purposeFlag;
            set => _purposeFlag = value;
        }
        /// <summary>
        /// 配車先コード
        /// </summary>
        public int? SetCode {
            get => _setCode;
            set => _setCode = value;
        }
        /// <summary>
        /// 管理地
        /// 0:該当なし 1:足立 2:三郷
        /// </summary>
        public int? ManagedSpaceCode {
            get => _managedSpaceCode;
            set => _managedSpaceCode = value;
        }
        /// <summary>
        /// 分類コード
        /// 10:雇上 11:区契 12:臨時 20:清掃工場 30:社内 40:水物 50:一般 51:社用車 90:事務所・整備 91:指名休暇 96:バイト欠勤 97:労供欠勤 98:有給休暇 99:指定なし
        /// </summary>
        public int? ClassificationCode {
            get => _classificationCode;
            set => _classificationCode = value;
        }
        /// <summary>
        /// 帰庫点呼フラグ
        /// true:帰庫点呼記録済 false:未点呼
        /// </summary>
        public bool? LastRollCallFlag {
            get => _lastRollCallFlag;
            set => _lastRollCallFlag = value;
        }
        /// <summary>
        /// 帰庫点呼日時
        /// </summary>
        public DateTime? LastRollCallYmdHms {
            get => _lastRollCallYmdHms;
            set => _lastRollCallYmdHms = value;
        }
        /// <summary>
        /// メモフラグ
        /// true:メモが存在する false:メモが存在しない
        /// </summary>
        public bool? SetMemoFlag {
            get => _setMemoFlag;
            set => _setMemoFlag = value;
        }
        /// <summary>
        /// メモ
        /// </summary>
        public string? SetMemo {
            get => _setMemo;
            set => _setMemo = value;
        }
        /// <summary>
        /// 番手コード
        /// 0:指定なし 1:早番 2:遅番
        /// </summary>
        public int? ShiftCode {
            get => _shiftCode;
            set => _shiftCode = value;
        }
        /// <summary>
        /// 待機フラグ
        /// true:待機 false:通常
        /// </summary>
        public bool? StandByFlag {
            get => _standByFlag;
            set => _standByFlag = value;
        }
        /// <summary>
        /// 作業員付きフラグ
        /// true:作業員付き false:作業員なし
        /// </summary>
        public bool? AddWorkerFlag {
            get => _addWorkerFlag;
            set => _addWorkerFlag = value;
        }
        /// <summary>
        /// 連絡事項印フラグ
        /// true:連絡事項あり false:連絡事項なし
        /// </summary>
        public bool? ContactInfomationFlag {
            get => _contactInfomationFlag;
            set => _contactInfomationFlag = value;
        }
        /// <summary>
        /// FAX送信フラグ
        /// true:Fax送信 false:なし
        /// </summary>
        public bool? FaxTransmissionFlag {
            get => _faxTransmissionFlag;
            set => _faxTransmissionFlag = value;
        }
        /// <summary>
        /// 車両コード
        /// </summary>
        public int? CarCode {
            get => _carCode;
            set => _carCode = value;
        }
        /// <summary>
        /// 車庫地コード
        /// 0:該当なし 1:足立車庫 2:三郷車庫 3:２丁目事務所 4:リサイクルセンター 5:産廃車庫
        /// </summary>
        public int? CarGarageCode {
            get => _carGarageCode;
            set => _carGarageCode = value;
        }
        /// <summary>
        /// 代車フラグ
        /// true:代車 false:本番車
        /// </summary>
        public bool? CarProxyFlag {
            get => _carProxyFlag;
            set => _carProxyFlag = value;
        }
        /// <summary>
        /// メモフラグ
        /// true:メモが存在する false:メモが存在しない
        /// </summary>
        public bool? CarMemoFlag {
            get => _carMemoFlag;
            set => _carMemoFlag = value;
        }
        /// <summary>
        /// メモ
        /// </summary>
        public string? CarMemo {
            get => _carMemo;
            set => _carMemo = value;
        }
        /// <summary>
        /// 従事者コード1
        /// </summary>
        public int? StaffCode1 {
            get => _staffCode1;
            set => _staffCode1 = value;
        }
        /// <summary>
        /// 職種コード1
        /// 10:運転手 11:作業員 12:自転車駐輪場 13:リサイクルセンター 20:事務職 99:指定なし
        /// </summary>
        public int? StaffOccupation1 {
            get => _staffOccupation1;
            set => _staffOccupation1 = value;
        }
        /// <summary>
        /// 代番フラグ1
        /// true:代番 false:本番
        /// </summary>
        public bool? StaffProxyFlag1 {
            get => _staffProxyFlag1;
            set => _staffProxyFlag1 = value;
        }
        /// <summary>
        /// 点呼フラグ1
        /// true:点呼実施 false:点呼未実施
        /// </summary>
        public bool? StaffRollCallFlag1 {
            get => _staffRollCallFlag1;
            set => _staffRollCallFlag1 = value;
        }
        /// <summary>
        /// 点呼日時1
        /// </summary>
        public DateTime? StaffRollCallYmdHms1 {
            get => _staffRollCallYmdHms1;
            set => _staffRollCallYmdHms1 = value;
        }
        /// <summary>
        /// メモフラグ1
        /// true:メモが存在する false:メモが存在しない
        /// </summary>
        public bool? StaffMemoFlag1 {
            get => _staffMemoFlag1;
            set => _staffMemoFlag1 = value;
        }
        /// <summary>
        /// メモ1
        /// </summary>
        public string? StaffMemo1 {
            get => _staffMemo1;
            set => _staffMemo1 = value;
        }
        /// <summary>
        /// 従事者コード2
        /// </summary>
        public int? StaffCode2 {
            get => _staffCode2;
            set => _staffCode2 = value;
        }
        /// <summary>
        /// 職種コード2
        /// 10:運転手 11:作業員 12:自転車駐輪場 13:リサイクルセンター 20:事務職 99:指定なし
        /// </summary>
        public int? StaffOccupation2 {
            get => _staffOccupation2;
            set => _staffOccupation2 = value;
        }
        /// <summary>
        /// 代番フラグ2
        /// true:代番 false:本番
        /// </summary>
        public bool? StaffProxyFlag2 {
            get => _staffProxyFlag2;
            set => _staffProxyFlag2 = value;
        }
        /// <summary>
        /// 点呼フラグ2
        /// true:点呼実施 false:点呼未実施
        /// </summary>
        public bool? StaffRollCallFlag2 {
            get => _staffRollCallFlag2;
            set => _staffRollCallFlag2 = value;
        }
        /// <summary>
        /// 点呼日時2
        /// </summary>
        public DateTime? StaffRollCallYmdHms2 {
            get => _staffRollCallYmdHms2;
            set => _staffRollCallYmdHms2 = value;
        }
        /// <summary>
        /// メモフラグ2
        /// true:メモが存在する false:メモが存在しない
        /// </summary>
        public bool? StaffMemoFlag2 {
            get => _staffMemoFlag2;
            set => _staffMemoFlag2 = value;
        }
        /// <summary>
        /// メモ2
        /// </summary>
        public string? StaffMemo2 {
            get => _staffMemo2;
            set => _staffMemo2 = value;
        }
        /// <summary>
        /// 従事者コード3
        /// </summary>
        public int? StaffCode3 {
            get => _staffCode3;
            set => _staffCode3 = value;
        }
        /// <summary>
        /// 職種コード3
        /// 10:運転手 11:作業員 12:自転車駐輪場 13:リサイクルセンター 20:事務職 99:指定なし
        /// </summary>
        public int? StaffOccupation3 {
            get => _staffOccupation3;
            set => _staffOccupation3 = value;
        }
        /// <summary>
        /// 代番フラグ3
        /// true:代番 false:本番
        /// </summary>
        public bool? StaffProxyFlag3 {
            get => _staffProxyFlag3;
            set => _staffProxyFlag3 = value;
        }
        /// <summary>
        /// 点呼フラグ3
        /// true:点呼実施 false:点呼未実施
        /// </summary>
        public bool? StaffRollCallFlag3 {
            get => _staffRollCallFlag3;
            set => _staffRollCallFlag3 = value;
        }
        /// <summary>
        /// 点呼日時3
        /// </summary>
        public DateTime? StaffRollCallYmdHms3 {
            get => _staffRollCallYmdHms3;
            set => _staffRollCallYmdHms3 = value;
        }
        /// <summary>
        /// メモフラグ3
        /// true:メモが存在する false:メモが存在しない
        /// </summary>
        public bool? StaffMemoFlag3 {
            get => _staffMemoFlag3;
            set => _staffMemoFlag3 = value;
        }
        /// <summary>
        /// メモ3
        /// </summary>
        public string? StaffMemo3 {
            get => _staffMemo3;
            set => _staffMemo3 = value;
        }
        /// <summary>
        /// 従事者コード4
        /// </summary>
        public int? StaffCode4 {
            get => _staffCode4;
            set => _staffCode4 = value;
        }
        /// <summary>
        /// 職種コード4
        /// 10:運転手 11:作業員 12:自転車駐輪場 13:リサイクルセンター 20:事務職 99:指定なし
        /// </summary>
        public int? StaffOccupation4 {
            get => _staffOccupation4;
            set => _staffOccupation4 = value;
        }
        /// <summary>
        /// 代番フラグ4
        /// true:代番 false:本番
        /// </summary>
        public bool? StaffProxyFlag4 {
            get => _staffProxyFlag4;
            set => _staffProxyFlag4 = value;
        }
        /// <summary>
        /// 点呼フラグ4
        /// true:点呼実施 false:点呼未実施
        /// </summary>
        public bool? StaffRollCallFlag4 {
            get => _staffRollCallFlag4;
            set => _staffRollCallFlag4 = value;
        }
        /// <summary>
        /// 点呼日時4
        /// </summary>
        public DateTime? StaffRollCallYmdHms4 {
            get => _staffRollCallYmdHms4;
            set => _staffRollCallYmdHms4 = value;
        }
        /// <summary>
        /// メモフラグ4
        /// true:メモが存在する false:メモが存在しない
        /// </summary>
        public bool? StaffMemoFlag4 {
            get => _staffMemoFlag4;
            set => _staffMemoFlag4 = value;
        }
        /// <summary>
        /// メモ4
        /// </summary>
        public string? StaffMemo4 {
            get => _staffMemo4;
            set => _staffMemo4 = value;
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
