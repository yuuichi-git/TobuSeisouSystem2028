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
        /// 免許証の表面・裏面をA4縦に実寸印刷する
        /// </summary>
        private void PrintA4() {
            try {
                /*
                 * RsPdfViewから表面のBitmapを取得する
                 */
                using Bitmap? bitmapFront = _rsPdfViewFront.GetPageImage(0, 300);
                /*
                 * RsPdfViewから裏面のBitmapを取得する
                 */
                using Bitmap? bitmapBack = _rsPdfViewBack.GetPageImage(0, 300);
                /*
                 * 画像の存在確認
                 */
                if(bitmapFront is null || bitmapBack is null) {
                    MessageBox.Show("免許証画像を取得できません。", "印刷エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                /*
                 * 画像の余白を除去する
                 */
                using Bitmap trimmedFront = TrimWhiteMargin(bitmapFront);
                using Bitmap trimmedBack = TrimWhiteMargin(bitmapBack);
                /*
                 * 免許証の実寸(mm)
                 */
                const float cardWidthMm = 85.6f;
                const float cardHeightMm = 54.0f;
                /*
                 * 印刷位置(mm)
                 */
                const float marginMm = 10.0f;
                const float gapMm = 5.0f;
                /*
                 * 印刷ドキュメント
                 */
                using PrintDocument printDocument = new();
                /*
                 * A4用紙を設定する
                 */
                printDocument.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169);
                /*
                 * 縦向き
                 */
                printDocument.DefaultPageSettings.Landscape = false;
                /*
                 * 印刷余白
                 * 1/100インチ単位に変換する
                 */
                int margin = (int)Math.Round(marginMm / 25.4f * 100f);
                printDocument.DefaultPageSettings.Margins = new Margins(margin, margin, margin, margin);
                /*
                 * 用紙余白を原点にする
                 */
                printDocument.OriginAtMargins = true;
                /*
                 * 印刷内容
                 */
                printDocument.PrintPage += (sender, e) => {
                    if(e.Graphics is null) {
                        e.HasMorePages = false;
                        return;
                    }
                    /*
                     * 描画単位をmmに設定する
                     */
                    e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                    /*
                     * 高品質描画
                     */
                    e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    /*
                     * 表面の印刷位置
                     */
                    RectangleF frontBounds = new(0, 0, cardWidthMm, cardHeightMm);
                    /*
                     * 裏面の印刷位置
                     */
                    RectangleF backBounds = new(0, cardHeightMm + gapMm, cardWidthMm, cardHeightMm);
                    /*
                     * 表面を実寸大で印刷する
                     */
                    e.Graphics.DrawImage(trimmedFront, frontBounds);
                    /*
                     * 裏面を実寸大で印刷する
                     */
                    e.Graphics.DrawImage(trimmedBack, backBounds);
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
                if(printDialog.ShowDialog(this) != DialogResult.OK) {
                    return;
                }
                /*
                 * 印刷実行
                 */
                printDocument.Print();

            } catch(Exception ex) {
                MessageBox.Show($"印刷中にエラーが発生しました。\n{ex.Message}", "印刷エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Bitmapの周囲にある白い余白を除去する
        /// </summary>
        /// <param name="source">元画像</param>
        /// <returns>余白を除去したBitmap</returns>
        private static Bitmap TrimWhiteMargin(Bitmap source) {
            /*
             * 白色判定のしきい値
             */
            const int threshold = 245;
            /*
             * 検出範囲
             */
            int left = source.Width;
            int top = source.Height;
            int right = -1;
            int bottom = -1;
            /*
             * 白以外のピクセルを検索する
             */
            for(int y = 0; y < source.Height; y++) {
                for(int x = 0; x < source.Width; x++) {
                    Color color = source.GetPixel(x, y);
                    /*
                     * 白色以外の場合
                     */
                    if(color.R < threshold || color.G < threshold || color.B < threshold) {
                        left = Math.Min(left, x);
                        top = Math.Min(top, y);
                        right = Math.Max(right, x);
                        bottom = Math.Max(bottom, y);
                    }
                }
            }
            /*
             * 白以外のピクセルが存在しない場合
             */
            if(right < left || bottom < top) {
                return (Bitmap)source.Clone();
            }
            /*
             * 切り抜き範囲
             */
            Rectangle cropRectangle = new(left, top, right - left + 1, bottom - top + 1);
            /*
             * 余白を除去したBitmapを返す
             */
            return source.Clone(cropRectangle, source.PixelFormat);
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