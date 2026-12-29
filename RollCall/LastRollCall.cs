/*
 * 2026-12-27
 */
using System.Diagnostics;
using System.Globalization;

using Dao;

using Entity;

using Microsoft.EntityFrameworkCore;

namespace RollCall {

    public partial class LastRollCall : Form {
        /*
         * Entity
         */
        private SetMaster _setMaster;
        private VehicleDispatchDetail _vehicleDispatchDetail;
        /*
         * 帰庫点呼の保存済みEntity
         * nullの場合は新規登録
         */
        private LastRollCallMaster? _lastRollCallMaster;
        /*
         * 更新処理中
         */
        private bool _isUpdating = false;
        /// <summary>
        /// 帰庫点呼記録が削除されたか
        /// </summary>
        public bool IsDeleted {
            get; private set;
        }

        /// <summary>
        /// コンストラクター
        /// </summary>
        /// <param name="setMaster">配車先マスター</param>
        /// <param name="vehicleDispatchDetail">配車明細</param>
        public LastRollCall(SetMaster setMaster, VehicleDispatchDetail vehicleDispatchDetail) {
            /*
             * Entity
             */
            _setMaster = setMaster ?? throw new ArgumentNullException(nameof(setMaster));
            _vehicleDispatchDetail = vehicleDispatchDetail ?? throw new ArgumentNullException(nameof(vehicleDispatchDetail));
            /*
             * InitializeControls
             */
            InitializeComponent();
        }

        /// <summary>
        /// フォーム表示時
        /// </summary>
        private async void LastRollCall_Shown(object sender, EventArgs e) {
            try {
                /*
                 * 配車先名を表示する
                 */
                RsLabelSetName.Text = _setMaster.SetName;
                /*
                 * 出庫点呼の実施確認
                 */
                if(_vehicleDispatchDetail.StaffRollCallFlag1 != true) {

                    MessageBox.Show(
                        "出庫点呼が実施されていないため、帰庫点呼はできません。",
                        "帰庫点呼",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    BeginInvoke(new Action(Close));
                    return;
                }
                /*
                 * 帰庫点呼の保存済みデータを表示する
                 */
                await LoadLastRollCallAsync();
                /*
                 * Focus
                 */
                BeginInvoke(new Action(() => {
                    RsDateTimeOperationDate.Focus();
                }));

            } catch(Exception ex) {
                Debug.WriteLine(ex);
                MessageBox.Show($"帰庫点呼データの取得に失敗しました。\n{ex.Message}", "帰庫点呼", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        /// <summary>
        /// 帰庫点呼の保存済みデータを取得して表示する
        /// </summary>
        private async Task LoadLastRollCallAsync() {
            /*
             * データベース
             */
            using AppDbContext db = new();
            /*
             * 帰庫点呼の対象レコードを取得する
             */
            _lastRollCallMaster = await db.LastRollCallMaster.AsNoTracking()
                                                             .FirstOrDefaultAsync(x => x.SetCode == _setMaster.SetCode &&
                                                                                       x.OperationDate == _vehicleDispatchDetail.OperationDate &&
                                                                                       x.DeleteFlag == false);
            /*
             * 出庫時日時
             */
            RsDateTimeOperationDate.SetValue(_vehicleDispatchDetail.OperationDate);
            /*
             * 出庫時刻
             */
            RsTimeFirstRollCallHms.SetTime(_vehicleDispatchDetail.StaffRollCallYmdHms1);
            /*
             * レコードが存在する場合
             */
            if(_lastRollCallMaster is not null) {
                /*
                 * 搬入回数
                 */
                RsNumericUpDownLastPlantCount.Value = Math.Clamp(_lastRollCallMaster.LastPlantCount ?? 0, RsNumericUpDownLastPlantCount.Minimum, RsNumericUpDownLastPlantCount.Maximum);
                /*
                 * 最終搬入場所
                 */
                RsTextBoxLastPlantName.Text = _lastRollCallMaster.LastPlantName ?? string.Empty;
                /*
                 * 最終搬入時刻
                 */
                RsTimeLastPlantHms.SetTime(_lastRollCallMaster.LastPlantYmdHms);
                /*
                 * 帰庫時刻
                 */
                RsTimeLastRollCallHms.SetTime(_lastRollCallMaster.LastRollCallYmdHms);
                /*
                 * 連続運転時間
                 */
                RsTimeContinuousDrivingTime.SetTime(_lastRollCallMaster.ContinuousDrivingTime is TimeSpan time ? DateTime.Today.Add(time) : null);
                /*
                 * 出庫時メーター
                 */
                RsNumericUpDownFirstOdoMeter.Value = Math.Clamp(_lastRollCallMaster.FirstOdoMeter ?? 0m, RsNumericUpDownFirstOdoMeter.Minimum, RsNumericUpDownFirstOdoMeter.Maximum);
                /*
                 * 帰庫時メーター
                 */
                RsNumericUpDownLastOdoMeter.Value = Math.Clamp(_lastRollCallMaster.LastOdoMeter ?? 0m, RsNumericUpDownLastOdoMeter.Minimum, RsNumericUpDownLastOdoMeter.Maximum);
                /*
                 * 給油量
                 */
                RsNumericUpDownOilAmount.Value = Math.Clamp(_lastRollCallMaster.OilAmount ?? 0m, RsNumericUpDownOilAmount.Minimum, RsNumericUpDownOilAmount.Maximum);

            } else {
                /*
                 * 搬入回数
                 */
                RsNumericUpDownLastPlantCount.Value = 0m;
                /*
                 * 最終搬入場所
                 */
                RsTextBoxLastPlantName.Text = string.Empty;
                /*
                 * 最終搬入時刻
                 */
                RsTimeLastPlantHms.SetTime(null);
                /*
                 * 帰庫時刻
                 */
                RsTimeLastRollCallHms.SetTime(null);
                /*
                 * 連続運転時間
                 */
                RsTimeContinuousDrivingTime.SetTime(null);
                /*
                 * 出庫時メーター
                 */
                RsNumericUpDownFirstOdoMeter.Value = 0m;
                /*
                 * 帰庫時メーター
                 */
                RsNumericUpDownLastOdoMeter.Value = 0m;
                /*
                 * 給油量
                 */
                RsNumericUpDownOilAmount.Value = 0m;
            }
        }

        /// <summary>
        /// 帰庫点呼の登録・更新・削除
        /// LastRollCallMasterとVehicleDispatchDetailを同一トランザクションで更新する
        /// </summary>
        private async void RsButtonUpdate_Click(object sender, EventArgs e) {
            /*
             * 二重実行防止
             */
            if(_isUpdating)
                return;

            _isUpdating = true;
            RsButtonUpdate.Enabled = false;

            try {
                /*
                 * 削除状態を取得する
                 */
                bool deleteFlag = RsCheckBoxDelete.Checked;
                /*
                 * 削除しない場合のみ入力内容をEntityに変換する
                 */
                LastRollCallMaster? entity = null;
                if(!deleteFlag) {
                    if(!TryCreateLastRollCallMaster(
                        out LastRollCallMaster createdEntity)) {
                        return;
                    }
                    entity = createdEntity;
                }
                /*
                 * RowVersionの存在確認
                 */
                if(_vehicleDispatchDetail.RowVersion is not { Length: 8 }) {
                    throw new InvalidOperationException(
                        "VehicleDispatchDetailのRowVersionが取得されていません。");
                }
                /*
                 * データベース
                 */
                using AppDbContext db = new();
                /*
                 * トランザクション開始
                 */
                await using var transaction = await db.Database.BeginTransactionAsync();
                VehicleDispatchDetail dispatchEntity;
                try {
                    /*
                     * SQL Serverの現在日時を取得する
                     */
                    DateTime serverNow = await SqlServerDateTime.GetNowAsync(db);
                    /*
                     * 帰庫点呼記録を削除する場合
                     */
                    if(deleteFlag) {
                        /*
                         * 既存レコードの存在確認
                         */
                        if(_lastRollCallMaster is null) {
                            throw new InvalidOperationException("削除対象の帰庫点呼記録が存在しません。");
                        }
                        /*
                         * RowVersionの存在確認
                         */
                        if(_lastRollCallMaster.RowVersion is not { Length: 8 }) {
                            throw new InvalidOperationException("LastRollCallMasterのRowVersionが取得されていません。");
                        }
                        /*
                         * EntityをDbContextに関連付ける
                         */
                        db.LastRollCallMaster.Attach(_lastRollCallMaster);
                        /*
                         * 表示時点のRowVersionを設定する
                         */
                        db.Entry(_lastRollCallMaster).Property(x => x.RowVersion).OriginalValue = _lastRollCallMaster.RowVersion.ToArray();
                        /*
                         * 物理削除
                         */
                        db.LastRollCallMaster.Remove(_lastRollCallMaster);

                    } else {
                        /*
                         * 新規登録
                         */
                        if(_lastRollCallMaster is null) {
                            /*
                             * 登録情報
                             */
                            entity!.InsertPcName = Environment.MachineName;
                            entity.InsertYmdHms = serverNow;
                            entity.DeleteFlag = false;
                            /*
                             * 登録
                             */
                            db.LastRollCallMaster.Add(entity);

                        } else {
                            /*
                             * RowVersionの存在確認
                             */
                            if(_lastRollCallMaster.RowVersion is not { Length: 8 }) {
                                throw new InvalidOperationException("LastRollCallMasterのRowVersionが取得されていません。");
                            }
                            /*
                             * 既存レコードを更新する
                             */
                            entity!.InsertPcName = _lastRollCallMaster.InsertPcName;
                            entity.InsertYmdHms = _lastRollCallMaster.InsertYmdHms;
                            entity.UpdatePcName = Environment.MachineName;
                            entity.UpdateYmdHms = serverNow;
                            entity.DeleteFlag = false;
                            /*
                             * EntityをDbContextに関連付ける
                             */
                            db.LastRollCallMaster.Attach(entity);
                            /*
                             * 更新対象のプロパティを指定する
                             */
                            var entry = db.Entry(entity);
                            entry.Property(x => x.FirstRollCallYmdHms).IsModified = true;
                            entry.Property(x => x.LastPlantCount).IsModified = true;
                            entry.Property(x => x.LastPlantName).IsModified = true;
                            entry.Property(x => x.LastPlantYmdHms).IsModified = true;
                            entry.Property(x => x.LastRollCallYmdHms).IsModified = true;
                            entry.Property(x => x.ContinuousDrivingTime).IsModified = true;
                            entry.Property(x => x.FirstOdoMeter).IsModified = true;
                            entry.Property(x => x.LastOdoMeter).IsModified = true;
                            entry.Property(x => x.OilAmount).IsModified = true;
                            entry.Property(x => x.UpdatePcName).IsModified = true;
                            entry.Property(x => x.UpdateYmdHms).IsModified = true;
                            /*
                             * 表示時点のRowVersionを設定する
                             */
                            entry.Property(x => x.RowVersion).OriginalValue = _lastRollCallMaster.RowVersion.ToArray();
                        }
                    }

                    /*
                     * VehicleDispatchDetailを取得する
                     */
                    dispatchEntity = await db.VehicleDispatchDetail.SingleAsync(x => x.Id == _vehicleDispatchDetail.Id &&
                                                                                     x.OperationDate == _vehicleDispatchDetail.OperationDate &&
                                                                                     x.CellNumber == _vehicleDispatchDetail.CellNumber);
                    /*
                     * 出庫点呼の実施確認
                     */
                    if(dispatchEntity.StaffRollCallFlag1 != true) {
                        throw new InvalidOperationException("出庫点呼が実施されていないため、帰庫点呼を保存できません。");
                    }
                    /*
                     * RowVersionによる競合検出
                     */
                    var dispatchEntry = db.Entry(dispatchEntity);
                    dispatchEntry.Property(x => x.RowVersion).OriginalValue = _vehicleDispatchDetail.RowVersion.ToArray();
                    /*
                     * 帰庫点呼情報を更新する
                     */
                    if(deleteFlag) {
                        /*
                         * 帰庫点呼記録を削除した場合
                         */
                        dispatchEntity.LastRollCallFlag = false;
                        dispatchEntity.LastRollCallYmdHms = new DateTime(1900, 01, 01);

                    } else {
                        /*
                         * 帰庫点呼記録を登録・更新した場合
                         */
                        dispatchEntity.LastRollCallFlag = true;
                        dispatchEntity.LastRollCallYmdHms = serverNow;
                    }
                    /*
                     * 更新情報
                     */
                    dispatchEntity.UpdatePcName = Environment.MachineName;
                    dispatchEntity.UpdateYmdHms = serverNow;
                    /*
                     * 変更対象を明示する
                     */
                    dispatchEntry.Property(x => x.LastRollCallFlag).IsModified = true;
                    dispatchEntry.Property(x => x.LastRollCallYmdHms).IsModified = true;
                    dispatchEntry.Property(x => x.UpdatePcName).IsModified = true;
                    dispatchEntry.Property(x => x.UpdateYmdHms).IsModified = true;
                    /*
                     * DBへ反映する
                     */
                    await db.SaveChangesAsync();
                    /*
                     * トランザクション確定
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
                 * COMMIT成功後に最新のVehicleDispatchDetailを反映する
                 * コンストラクターで受け取ったEntityを更新する
                 */
                _vehicleDispatchDetail.LastRollCallFlag = dispatchEntity.LastRollCallFlag;
                _vehicleDispatchDetail.LastRollCallYmdHms = dispatchEntity.LastRollCallYmdHms;
                _vehicleDispatchDetail.UpdatePcName = dispatchEntity.UpdatePcName;
                _vehicleDispatchDetail.UpdateYmdHms = dispatchEntity.UpdateYmdHms;
                _vehicleDispatchDetail.RowVersion = dispatchEntity.RowVersion.ToArray();
                /*
                 * 処理結果
                 */
                IsDeleted = deleteFlag;
                /*
                 * 削除成功後のEntityを初期化する
                 */
                if(deleteFlag) {
                    _lastRollCallMaster = null;
                }
                /*
                 * Formを閉じる
                 */
                DialogResult = DialogResult.OK;
                Close();

            } catch(DbUpdateConcurrencyException ex) {
                Debug.WriteLine(ex);
                MessageBox.Show(
                    "他のユーザーによって帰庫点呼または配車データが変更されています。\n" +
                    "最新のデータを読み込み直してください。",
                    "更新競合",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

            } catch(DbUpdateException ex) {
                Debug.WriteLine(ex);
                if(ex.InnerException is Microsoft.Data.SqlClient.SqlException sqlEx && sqlEx.Number is 2601 or 2627) {
                    MessageBox.Show("同じ配車先・点呼日のレコードが既に登録されています。\n" + "最新のデータを読み込み直してください。", "登録競合", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                } else {
                    MessageBox.Show($"保存に失敗しました。\n{ex.Message}", "帰庫点呼", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            } catch(Exception ex) {
                Debug.WriteLine(ex);
                MessageBox.Show($"保存に失敗しました。\n{ex.Message}", "帰庫点呼", MessageBoxButtons.OK, MessageBoxIcon.Error);

            } finally {
                /*
                 * 更新状態を解除する
                 */
                _isUpdating = false;
                if(!IsDisposed) {
                    RsButtonUpdate.Enabled = true;
                }
            }
        }

        /// <summary>
        /// 入力内容から帰庫点呼Entityを生成する
        /// </summary>
        private bool TryCreateLastRollCallMaster(out LastRollCallMaster entity) {
            entity = new LastRollCallMaster();
            /*
             * 点呼日
             */
            DateTime operationDate = _vehicleDispatchDetail.OperationDate.Date;
            /*
             * 最終搬入時刻
             */
            if(!TryGetDateTime(RsTimeLastPlantHms.Text, operationDate, out DateTime? lastPlantYmdHms)) {
                MessageBox.Show("最終搬入時刻が正しくありません。");
                return false;
            }
            /*
             * 帰庫時刻
             */
            if(!TryGetDateTime(RsTimeLastRollCallHms.Text, operationDate, out DateTime? lastRollCallYmdHms)) {
                MessageBox.Show("帰庫時刻が正しくありません。");
                return false;
            }
            /*
             * 連続運転時間
             */
            if(!TryGetDuration(RsTimeContinuousDrivingTime.Text, out TimeSpan? continuousDrivingTime)) {
                MessageBox.Show("連続運転時間が正しくありません。");
                return false;
            }
            /*
             * Entity
             */
            entity.SetCode = _setMaster.SetCode;
            entity.OperationDate = operationDate;
            /*
             * 出庫時日時
             */
            entity.FirstRollCallYmdHms = _vehicleDispatchDetail.StaffRollCallYmdHms1;
            /*
             * 搬入回数
             */
            entity.LastPlantCount = decimal.ToInt32(RsNumericUpDownLastPlantCount.Value);
            /*
             * 最終搬入場所
             */
            entity.LastPlantName = string.IsNullOrWhiteSpace(RsTextBoxLastPlantName.Text) ? null : RsTextBoxLastPlantName.Text.Trim();
            /*
             * 最終搬入日時
             */
            entity.LastPlantYmdHms = lastPlantYmdHms;
            /*
             * 帰庫日時
             */
            entity.LastRollCallYmdHms = lastRollCallYmdHms;
            /*
             * 連続運転時間
             */
            entity.ContinuousDrivingTime = continuousDrivingTime;
            /*
             * 出庫時メーター
             */
            entity.FirstOdoMeter = RsNumericUpDownFirstOdoMeter.Value;
            /*
             * 帰庫時メーター
             */
            entity.LastOdoMeter = RsNumericUpDownLastOdoMeter.Value;
            /*
             * 給油量
             */
            entity.OilAmount = RsNumericUpDownOilAmount.Value;
            return true;
        }

        /// <summary>
        /// HH:mmをDateTime?に変換する
        /// </summary>
        private static bool TryGetDateTime(string? text, DateTime operationDate, out DateTime? result) {
            result = null;
            /*
             * 未入力
             */
            if(string.IsNullOrWhiteSpace(text))
                return true;
            /*
             * 時刻の変換
             */
            if(!TimeSpan.TryParseExact(text.Trim(), @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan time)) {
                return false;
            }
            /*
             * 日付と時刻を結合する
             */
            result = operationDate.Date.Add(time);
            return true;
        }

        /// <summary>
        /// HH:mmをTimeSpan?に変換する
        /// </summary>
        private static bool TryGetDuration(string? text, out TimeSpan? result) {
            result = null;
            /*
             * 未入力
             */
            if(string.IsNullOrWhiteSpace(text))
                return true;
            /*
             * 経過時間の変換
             */
            if(!TimeSpan.TryParseExact(text.Trim(), @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan time)) {
                return false;
            }
            result = time;
            return true;
        }
    }
}