/*
 * 2026-12-25
 */
using System.ComponentModel;

using RisControls;

namespace VehicleDispatch {
    public partial class Memo : Form {
        /*
         * 編集したメモ
         */
        private string _memoText = string.Empty;

        /// <summary>
        /// コンストラクター
        /// </summary>
        /// <param name="memo"></param>
        public Memo(string? memo) {
            InitializeComponent();
            RsTextBoxMemo.Text = memo;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Memo_Shown(object sender, EventArgs e) {
            /*
             * Focus
             */
            BeginInvoke(new Action(() => {
                RsTextBoxMemo.Focus();
            }));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Button_Click(object sender, EventArgs e) {
            switch(((RsButton)sender).Name) {
                case "RsButtonUpdate":
                    MemoText = RsTextBoxMemo.Text;
                    DialogResult = DialogResult.OK;
                    Close();
                    break;
                case "RsButtonTimeStamp":
                    string newLine = RsTextBoxMemo.Text.Length > 0 ? Environment.NewLine : string.Empty;
                    RsTextBoxMemo.AppendText($"{newLine}{DateTime.Now:yyyy年MM月dd日 HH時mm分ss秒：}");
                    break;
                case "RsButtonClear":
                    RsTextBoxMemo.SetEmpty();
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Memo_FormClosing(object sender, FormClosingEventArgs e) {

        }

        //----------------------------------------------------------------------------------
        //
        // アクセサー
        //
        //----------------------------------------------------------------------------------
        /// <summary>
        /// メモ
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public string MemoText {
            get => _memoText;
            set {
                _memoText = value;
            }
        }
    }
}
