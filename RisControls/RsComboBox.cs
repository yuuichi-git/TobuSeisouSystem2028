/*
 * 2026-10-09
 */
namespace RisControls {
    public partial class RsComboBox : ComboBox {
        public RsComboBox() {
            InitializeComponent();
        }

        protected override void OnPaint(PaintEventArgs pe) {
            base.OnPaint(pe);
        }

        /// <summary>
        /// 画面表示(Text)をクリア
        /// </summary>
        public void DisplayClear() {
            SelectedIndex = -1;
        }

        /// <summary>
        /// 画面表示(Items)をクリア
        /// </summary>
        public void DisplayEmpty() {
            SelectedIndex = -1;
            Text = string.Empty;
        }

        /// <summary>
        /// Itemsを設定（汎用）
        /// </summary>
        public void SetItems<T>(List<T> list, Func<T, string> nameSelector) {
            ArgumentNullException.ThrowIfNull(list);
            ArgumentNullException.ThrowIfNull(nameSelector);

            DisplayMember = nameof(ComboBoxItem<object>.Name);
            ValueMember = nameof(ComboBoxItem<object>.Value);

            Items.Clear();

            foreach(T item in list) {
                Items.Add(new ComboBoxItem<T>(
                    nameSelector(item),
                    item
                ));
            }
        }

        /// <summary>
        /// ComboBox格納データ
        /// </summary>
        public class ComboBoxItem<T> {
            public ComboBoxItem(string name, T value) {
                Name = name;
                Value = value;
            }

            public string Name {
                get; set;
            }

            public T Value {
                get; set;
            }
        }
    }
}