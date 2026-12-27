/*
 * 2026-12-25
 */
using System.ComponentModel;
using System.Drawing.Printing;

using Dao;

using Microsoft.EntityFrameworkCore;

using RisControls;

namespace License {
    public partial class LicenseCardView : Form {
        private readonly int _staffCode;
        private readonly RsPdfView _rsPdfViewFront;
        private readonly RsPdfView _rsPdfViewBack;
        /*
         * アクセサー
         */
        private bool _toolStripMenuItemFlag;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="staffCode">社員コード</param>
        public LicenseCardView(bool toolStripMenuItemFlag, int staffCode) {
            /*
             * アクセサー
             */
            ToolStripMenuItemFlag = toolStripMenuItemFlag;
            _staffCode = staffCode;
            /*
             * InitializeControls
             */
            InitializeComponent();
            /*
             * MenuStrip
             */
            List<string> listString = new() {"ToolStripMenuItemFile",                   // ファイル
                                             "ToolStripMenuItemExit",                   // 終了
                                             "ToolStripMenuItemPrint",                  // 印刷
                                             "ToolStripMenuItemPrintA4",
                                             "ToolStripMenuItemHelp"};                  // ヘルプ
            RsMenuStrip1.ChangeEnable(listString);
            RsMenuStrip1.Event_RsMenuStrip_ToolStripMenuItemClick += ToolStripMenuItemClick!;

            /*
             * PdfView作成
             */
            _rsPdfViewFront = new(ToolStripMenuItemFlag);
            _rsPdfViewFront.BorderStyle = BorderStyle.Fixed3D;

            _rsPdfViewBack = new(ToolStripMenuItemFlag);
            _rsPdfViewBack.BorderStyle = BorderStyle.Fixed3D;

            RsStatusStrip1.SetDetailText("初期化に成功しました");
        }

        /// <summary>
        /// フォームロード
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void LicenseCardView_Load(object sender, EventArgs e) {
            /*
             * 表示域の作成
             */
            RsTableLayoutPanelBase.Controls.Add(_rsPdfViewFront, 0, 1);
            RsTableLayoutPanelBase.Controls.Add(_rsPdfViewBack, 0, 2);
            /*
             * LicenseMasterから免許証データを取得して表示
             */
            await LoadLicenseCardAsync();
        }

        /// <summary>
        /// LicenseMasterから免許証データを取得して表示する
        /// </summary>
        /// <returns></returns>
        private async Task LoadLicenseCardAsync() {
            try {
                using AppDbContext db = new();
                /*
                 * 免許証画像だけを取得
                 */
                var licenseMaster = await db.LicenseMaster
                                            .AsNoTracking()
                                            .Where(x => x.StaffCode == _staffCode)
                                            .FirstOrDefaultAsync();
                if(licenseMaster is null) {
                    MessageBox.Show("免許証データがありません。");
                    return;
                }
                /*
                 * 免許証表面を表示
                 */
                if(licenseMaster.PictureHead is { Length: > 0 }) {
                    _rsPdfViewFront.SetPdfViewToBytes(licenseMaster.PictureHead);
                }
                /*
                 * 免許証裏面を表示
                 */
                if(licenseMaster.PictureTail is { Length: > 0 }) {
                    _rsPdfViewBack.SetPdfViewToBytes(licenseMaster.PictureTail);
                }

            } catch(Exception ex) {
                MessageBox.Show($"免許証データの取得に失敗しました。\n{ex.Message}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ToolStripMenuItemClick(object sender, EventArgs e) {
            switch(((ToolStripMenuItem)sender).Name) {
                /* A4印刷 */
                case "ToolStripMenuItemPrintA4":
                    PrintA4(_rsPdfViewFront, _rsPdfViewBack);
                    break;
                /* 終了 */
                case "ToolStripMenuItemExit":
                    Close();
                    break;
            }
        }

        /// <summary>
        /// 2つのViewをA4用紙に上下に並べて実寸大で印刷する
        /// </summary>
        /// <param name="viewTop">上側に印刷するView</param>
        /// <param name="viewBottom">下側に印刷するView</param>
        private void PrintA4(Control viewTop, Control viewBottom) {
            try {
                /* Viewのサイズを確認 */
                if(viewTop.Width <= 0 || viewTop.Height <= 0 ||
                   viewBottom.Width <= 0 || viewBottom.Height <= 0) {

                    MessageBox.Show("印刷対象のViewのサイズが正しくありません。", "印刷エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                /* ViewをBitmapに変換 */
                using Bitmap bitmapTop = new(viewTop.Width, viewTop.Height);
                using Bitmap bitmapBottom = new(viewBottom.Width, viewBottom.Height);
                viewTop.DrawToBitmap(bitmapTop, new Rectangle(0, 0, viewTop.Width, viewTop.Height));
                viewBottom.DrawToBitmap(bitmapBottom, new Rectangle(0, 0, viewBottom.Width, viewBottom.Height));

                using PrintDocument printDocument = new();
                /* A4用紙を設定 */
                printDocument.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169);
                /* 縦向き */
                printDocument.DefaultPageSettings.Landscape = false;
                /* 印刷余白（約12.7mm） */
                printDocument.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);
                /* 画面表示の基準DPI */
                const float screenDpi = 96f;
                /* View間の余白（10mm） */
                const float gapMm = 10f;
                /* 1/100インチ単位に変換 */
                float scale = 100f / screenDpi;
                int topWidth = (int)Math.Round(bitmapTop.Width * scale);
                int topHeight = (int)Math.Round(bitmapTop.Height * scale);
                int bottomWidth = (int)Math.Round(bitmapBottom.Width * scale);
                int bottomHeight = (int)Math.Round(bitmapBottom.Height * scale);
                int gap = (int)Math.Round(gapMm / 25.4f * 100f);
                /* 印刷内容 */
                printDocument.PrintPage += (sender, e) => {
                    if(e.Graphics is null) {
                        e.HasMorePages = false;
                        return;
                    }
                    Rectangle bounds = e.MarginBounds;
                    /* A4用紙に収まるか確認 */
                    if(topWidth > bounds.Width || bottomWidth > bounds.Width || topHeight + gap + bottomHeight > bounds.Height) {
                        MessageBox.Show("実寸大ではA4用紙に収まりません。", "印刷エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        e.Cancel = true;
                        return;
                    }
                    /* 上側Viewの位置 */
                    int topX = bounds.Left + ((bounds.Width - topWidth) / 2);
                    int topY = bounds.Top;
                    /* 下側Viewの位置 */
                    int bottomX = bounds.Left + ((bounds.Width - bottomWidth) / 2);
                    int bottomY = topY + topHeight + gap;
                    /* 高品質描画 */
                    e.Graphics.InterpolationMode =
                        System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    /* 上側Viewを実寸大で印刷 */
                    e.Graphics.DrawImage(
                        bitmapTop,
                        new Rectangle(topX, topY, topWidth, topHeight)
                    );
                    /* 下側Viewを実寸大で印刷 */
                    e.Graphics.DrawImage(
                        bitmapBottom,
                        new Rectangle(bottomX, bottomY, bottomWidth, bottomHeight)
                    );
                    /* 1ページで終了 */
                    e.HasMorePages = false;
                };
                /* 印刷ダイアログ */
                using PrintDialog printDialog = new() {
                    Document = printDocument,
                    UseEXDialog = true
                };
                /* キャンセルされた場合 */
                if(printDialog.ShowDialog(this) != DialogResult.OK) {
                    return;
                }
                /* 印刷実行 */
                printDocument.Print();

            } catch(Exception ex) {
                MessageBox.Show($"印刷中にエラーが発生しました。\n{ex.Message}", "印刷エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //----------------------------------------------------------------------------------
        //
        // アクセサー
        //
        //----------------------------------------------------------------------------------

        /// <summary>
        /// 
        /// </summary>
        [Category("RisSoft")]
        [Browsable(false)]
        [Description("")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ToolStripMenuItemFlag {
            get => _toolStripMenuItemFlag;
            set => _toolStripMenuItemFlag = value;
        }
    }
}