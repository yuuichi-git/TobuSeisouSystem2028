/*
 * 2026-12-25
 */
using System.ComponentModel;
using System.Drawing.Drawing2D;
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
                    PrintA4();
                    break;
                /* 終了 */
                case "ToolStripMenuItemExit":
                    Close();
                    break;
            }
        }

        /// <summary>
        /// 免許証の表面・裏面をA4縦に印刷する
        /// </summary>
        private void PrintA4() {
            try {
                /*
                 * 表面のBitmapを取得
                 */
                using Bitmap? bitmapFront = _rsPdfViewFront.GetPageImage(0, 300);
                /*
                 * 裏面のBitmapを取得
                 */
                using Bitmap? bitmapBack = _rsPdfViewBack.GetPageImage(0, 300);
                /*
                 * 画像の存在確認
                 */
                if(bitmapFront is null || bitmapBack is null) {
                    MessageBox.Show(
                        "免許証画像を取得できません。",
                        "印刷エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }
                /*
                 * 画像の余白を除去
                 */
                using Bitmap trimmedFront = RsPdfView.TrimWhiteMargin(bitmapFront);
                using Bitmap trimmedBack = RsPdfView.TrimWhiteMargin(bitmapBack);
                /*
                 * 免許証の実寸(mm)
                 */
                const float cardWidthMm = 85.6f;
                const float cardHeightMm = 54.0f;
                /*
                 * 印刷位置(mm)
                 */
                const float gapMm = 5.0f;
                /*
                 * 印刷ドキュメント
                 */
                using PrintDocument printDocument = new();
                /*
                 * A4用紙
                 */
                printDocument.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169);
                /*
                 * 縦向き
                 */
                printDocument.DefaultPageSettings.Landscape = false;
                /*
                 * 余白10mm
                 */
                int margin = (int)Math.Round(10.0 / 25.4 * 100.0);
                printDocument.DefaultPageSettings.Margins = new Margins(margin, margin, margin, margin);
                /*
                 * 用紙余白を原点にする
                 */
                printDocument.OriginAtMargins = true;
                /*
                 * 印刷処理
                 */
                printDocument.PrintPage += (sender, e) => {
                    if(e.Graphics is null) {
                        e.HasMorePages = false;
                        return;
                    }
                    /*
                     * 描画単位をmmに設定
                     */
                    e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                    /*
                     * 高品質描画
                     */
                    e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    /*
                     * 表面の印刷領域
                     */
                    RectangleF frontBounds = new(0, 0, cardWidthMm, cardHeightMm);
                    /*
                     * 裏面の印刷領域
                     */
                    RectangleF backBounds = new(0, cardHeightMm + gapMm, cardWidthMm, cardHeightMm);
                    /*
                     * 表面を印刷
                     */
                    DrawImageFit(e.Graphics, trimmedFront, frontBounds);
                    /*
                     * 裏面を印刷
                     */
                    DrawImageFit(e.Graphics, trimmedBack, backBounds);
                    /*
                     * 1ページで終了
                     */
                    e.HasMorePages = false;
                };

                /*
                 * 印刷ダイアログ
                 */
                using PrintDialog printDialog = new() {
                    Document = printDocument,
                    UseEXDialog = true
                };
                /*
                 * キャンセルされた場合
                 */
                if(printDialog.ShowDialog(this) != DialogResult.OK)
                    return;
                /*
                 * 印刷実行
                 */
                printDocument.Print();

            } catch(Exception ex) {
                MessageBox.Show($"印刷中にエラーが発生しました。\r\n{ex.Message}", "印刷エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 画像の縦横比を維持して指定領域内に描画する
        /// </summary>
        /// <param name="graphics">描画先</param>
        /// <param name="image">描画画像</param>
        /// <param name="bounds">描画領域(mm)</param>
        private static void DrawImageFit(
            Graphics graphics,
            Image image,
            RectangleF bounds
        ) {

            /*
             * 縦横比を計算
             */
            float imageRatio = (float)image.Width / image.Height;
            float boundsRatio = bounds.Width / bounds.Height;

            float width;
            float height;

            /*
             * 描画サイズを決定
             */
            if(imageRatio > boundsRatio) {
                width = bounds.Width;
                height = width / imageRatio;
            } else {
                height = bounds.Height;
                width = height * imageRatio;
            }

            /*
             * 中央配置
             */
            float x = bounds.X + ((bounds.Width - width) / 2);
            float y = bounds.Y + ((bounds.Height - height) / 2);

            /*
             * 描画
             */
            graphics.DrawImage(
                image,
                new RectangleF(x, y, width, height)
            );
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