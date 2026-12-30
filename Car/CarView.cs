/*
 * 2026-12-30
 */
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;

using Dao;

using Entity;

using Microsoft.EntityFrameworkCore;

using RisControls;

namespace Car {
    public partial class CarView : Form {
        private int _carCode;
        private RsPdfView _rsPdfViewVehicleCertificate;
        private RsPdfView _rsPdfViewVehicleCertificateDetails;
        private RsPdfView _rsPdfViewCALIOld;
        private RsPdfView _rsPdfViewCALINew;
        /*
         * アクセサー
         */
        private bool _toolStripMenuItemFlag;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="toolStripMenuItemFlag"></param>
        /// <param name="carCode"></param>
        public CarView(bool toolStripMenuItemFlag, int carCode) {
            /*
             * アクセサー
             */
            ToolStripMenuItemFlag = toolStripMenuItemFlag;
            _carCode = carCode;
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
                                             "ToolStripMenuItemPrintA4CarDetail",
                                             "ToolStripMenuItemHelp"};                  // ヘルプ
            RsMenuStrip1.ChangeEnable(listString);
            RsMenuStrip1.Event_RsMenuStrip_ToolStripMenuItemClick += ToolStripMenuItemClick!;

            /*
             * PdfView作成
             */
            _rsPdfViewVehicleCertificate = new(ToolStripMenuItemFlag);
            _rsPdfViewVehicleCertificate.BorderStyle = BorderStyle.Fixed3D;

            _rsPdfViewVehicleCertificateDetails = new(ToolStripMenuItemFlag);
            _rsPdfViewVehicleCertificateDetails.BorderStyle = BorderStyle.Fixed3D;

            _rsPdfViewCALIOld = new(ToolStripMenuItemFlag);
            _rsPdfViewCALIOld.BorderStyle = BorderStyle.Fixed3D;

            _rsPdfViewCALINew = new(ToolStripMenuItemFlag);
            _rsPdfViewCALINew.BorderStyle = BorderStyle.Fixed3D;

            RsStatusStrip1.SetDetailText("初期化に成功しました");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void CarView_Load(object sender, EventArgs e) {
            /*
             * 表示域の作成
             */
            TabPage1.Controls.Add(_rsPdfViewVehicleCertificate);
            TabPage2.Controls.Add(_rsPdfViewVehicleCertificateDetails);
            TabPage3.Controls.Add(_rsPdfViewCALIOld);
            TabPage4.Controls.Add(_rsPdfViewCALINew);
            /*
             * CarMasterから免許証データを取得して表示
             */
            await LoadCarMasterAsync();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task LoadCarMasterAsync() {
            try {
                using AppDbContext db = new();
                /*
                 * 免許証画像だけを取得
                 */
                CarMaster? carMaster = await db.CarMaster
                                               .AsNoTracking()
                                               .Where(x => x.CarCode == _carCode)
                                               .FirstOrDefaultAsync();
                if(carMaster is null) {
                    MessageBox.Show("車両データがありません。");
                    return;
                }
                /*
                 * 車検証を表示
                 */
                if(carMaster.VehicleInspectionCertificatePicture is { Length: > 0 }) {
                    _rsPdfViewVehicleCertificate.SetPdfViewToBytes(carMaster.VehicleInspectionCertificatePicture);
                }
                /*
                 * 自動車検査証記録事項を表示
                 */
                if(carMaster.RecordDetailsPicture is { Length: > 0 }) {
                    _rsPdfViewVehicleCertificateDetails.SetPdfViewToBytes(carMaster.RecordDetailsPicture);
                }
                /*
                 * 自賠責旧を表示
                 */
                if(carMaster.CompulsoryAutomobileLiabilityInsuranceOld is { Length: > 0 }) {
                    _rsPdfViewCALIOld.SetPdfViewToBytes(carMaster.CompulsoryAutomobileLiabilityInsuranceOld);
                }
                /*
                 * 自賠責新を表示
                 */
                if(carMaster.CompulsoryAutomobileLiabilityInsuranceNew is { Length: > 0 }) {
                    _rsPdfViewCALINew.SetPdfViewToBytes(carMaster.CompulsoryAutomobileLiabilityInsuranceNew);
                }

            } catch(Exception ex) {
                MessageBox.Show($"車両データの取得に失敗しました。\n{ex.Message}");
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
                case "ToolStripMenuItemPrintA4CarDetail":
                    PrintA4();
                    break;
                /* 終了 */
                case "ToolStripMenuItemExit":
                    Close();
                    break;
            }
        }

        private void PrintA4() {
            try {
                /*
                 * 車検証のBitmapを取得
                 */
                using Bitmap? bitmapViewVehicleCertificate = _rsPdfViewVehicleCertificate.GetPageImage(0, 300);
                /*
                 * 自動車検査証記録事項のBitmapを取得
                 */
                using Bitmap? bitmapVehicleCertificateDetails = _rsPdfViewVehicleCertificateDetails.GetPageImage(0, 300);
                /*
                 * 画像の存在確認
                 */
                if(bitmapViewVehicleCertificate is null || bitmapVehicleCertificateDetails is null) {
                    MessageBox.Show("車検証等を取得できません。", "印刷エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                /*
                 * 車検証の余白を除去
                 */
                using Bitmap trimmedFront = RsPdfView.TrimWhiteMargin(bitmapViewVehicleCertificate);
                /*
                 * 車検証の実寸(mm)
                 */
                const float cardWidthMm = 85.6f;
                const float cardHeightMm = 54.0f;
                /*
                 * 印刷位置(mm)
                 */
                const float marginTopMm = 10.0f;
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
                 * 余白なし
                 */
                printDocument.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
                /*
                 * 用紙余白を原点にする
                 */
                printDocument.OriginAtMargins = true;
                /*
                 * カラー印刷
                 */
                printDocument.DefaultPageSettings.Color = true;
                /*
                 * ページ番号
                 */
                int pageNumber = 0;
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
                    e.Graphics.SmoothingMode = SmoothingMode.HighQuality;
                    /*
                     * 表面：車検証
                     */
                    if(pageNumber == 0) {
                        /*
                         * A4用紙の上部中央に配置
                         */
                        RectangleF frontBounds = new((210.0f - cardWidthMm) / 2.0f, marginTopMm, cardWidthMm, cardHeightMm);
                        /*
                         * 車検証を印刷
                         */
                        DrawImageFit(e.Graphics, trimmedFront, frontBounds);
                        /*
                         * 裏面へ
                         */
                        pageNumber++;
                        e.HasMorePages = true;
                    } else {
                        /*
                         * 裏面：自動車検査証記録事項
                         */
                        RectangleF backBounds = new(0, 0, 210.0f, 297.0f);
                        /*
                         * A4全面に印刷
                         */
                        DrawImageFit(e.Graphics, bitmapVehicleCertificateDetails, backBounds);
                        /*
                         * 印刷終了
                         */
                        e.HasMorePages = false;
                    }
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
                 * 両面印刷の確認
                 */
                if(!printDocument.PrinterSettings.CanDuplex) {
                    MessageBox.Show("選択されたプリンターは両面印刷に対応していません。", "印刷エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                /*
                 * 長辺とじ両面印刷
                 */
                printDocument.PrinterSettings.Duplex = Duplex.Vertical;
                /*
                 * カラー印刷
                 */
                printDocument.PrinterSettings.DefaultPageSettings.Color = true;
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
