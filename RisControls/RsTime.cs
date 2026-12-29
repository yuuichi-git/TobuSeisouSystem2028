/*
 * 2026-12-27
 * 時刻入力用 MaskedTextBox カスタムコントロール RsTime
 */
namespace RisControls {
    public partial class RsTime : MaskedTextBox {
        public RsTime() {
            /*
             * InitializeControl
             */
            InitializeComponent();
            ImeMode = ImeMode.Off;                                                                      // IME をオフに設定
            Mask = "00:00";                                                                             // マスクを "00:00" に設定
            TextMaskFormat = MaskFormat.IncludeLiterals;                                                // 入力値を 23:59 の形式で取得
            PromptChar = '_';                                                                           // プロンプト文字をアンダースコアに設定
            TextAlign = HorizontalAlignment.Right;                                                      // 右寄せ
            RejectInputOnFirstFailure = true;                                                           // 入力不正時にそれ以降の入力を拒否
            ValidatingType = typeof(DateTime);                                                          // DateTime 型での検証を行う
        }

        /// <summary>
        /// 入力値の検証
        /// HH:mm形式の時刻のみ許可する
        /// </summary>
        protected override void OnValidating(System.ComponentModel.CancelEventArgs e) {
            base.OnValidating(e);

            /*
             * HH:mm形式で厳密に検証
             */
            if(!DateTime.TryParseExact(Text,
                                       "HH:mm",
                                       System.Globalization.CultureInfo.InvariantCulture,
                                       System.Globalization.DateTimeStyles.None,
                                       out _)) {
                MessageBox.Show("正しい時間を入力してください（例：23:59）", "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.Cancel = true;
            }
        }

        /// <summary>
        /// KeyDown イベント
        /// Enterキーで次のコントロールへ移動する
        /// </summary>
        protected override void OnKeyDown(KeyEventArgs e) {
            if(e.KeyCode == Keys.Enter) {
                /*
                 * Enterキーによるフォーカス移動
                 */
                if(Parent is not null) {
                    Parent.SelectNextControl(this, true, true, true, true);
                }
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            base.OnKeyDown(e);
        }

        /// <summary>
        /// フォーカス取得時の処理
        /// 入力文字列をすべて選択する
        /// </summary>
        protected override void OnGotFocus(EventArgs e) {
            base.OnGotFocus(e);
            /*
             * フォーカス処理完了後に文字列を全選択
             */
            BeginInvoke((Action)(() => {
                if(!IsDisposed && !Disposing && Focused) {
                    SelectAll();
                }
            }));
        }

        /// <summary>
        /// 時刻を設定する
        /// DateTimeがNullの場合は空欄にする
        /// </summary>
        /// <param name="dateTime">設定する日時</param>
        public void SetTime(DateTime? dateTime) {
            /*
             * Nullの場合は空欄にする
             */
            if(dateTime is null) {
                Clear();
                return;
            }
            /*
             * HH:mm形式で設定する
             */
            Text = dateTime.Value.ToString("HH:mm");
        }
    }
}
