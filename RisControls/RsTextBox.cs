/*
 * 2026-10-05
 */
namespace RisControls {
    public partial class RsTextBox : TextBox {
        public RsTextBox() {
            InitializeComponent();
        }

        /// <summary>
        /// ]Emptyをセットする
        /// </summary>
        public void SetEmpty() {
            Text = string.Empty;
        }

        protected override void OnPaint(PaintEventArgs pe) {
            base.OnPaint(pe);
        }
    }
}
