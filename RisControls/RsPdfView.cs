/*
 * 2026-12-25
 * PdfiumViewer.Core // PDF を表示するためのライブラリ PdfiumViewer のコアライブラリー .NET 6.0 以降で動作 1.1.0
 * HiraokaHyperTools.PdfiumViewer.Native.Windows // PdfiumViewer のネイティブライブラリー Windows 用 0.1.5637
 * SixLabors.ImageSharp 4.1.4
 */
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Text;

using PdfiumViewer;

namespace RisControls {
    public partial class RsPdfView : PdfViewer {
        private ContextMenuStrip _contextMenuStrip = new();
        private PdfDocument? _pdfDocument;
        private MemoryStream? _memoryStream;
        /*
         * アクセサー
         */
        private bool _toolStripMenuItemFlag;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="toolStripMenuItemFlag">true:ToolStripMenuItemを表示する false:ToolStripMenuItemを表示しない</param>
        public RsPdfView(bool toolStripMenuItemFlag) {
            /*
             * アクセサー
             */
            _toolStripMenuItemFlag = toolStripMenuItemFlag;
            /*
             * InitializeControls
             */
            InitializeComponent();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RsPdfView_Load(object sender, EventArgs e) {
            /*
             * プロパティ
             */
            Dock = DockStyle.Fill;

            switch(ToolStripMenuItemFlag) {
                case true:
                    ShowToolbar = true;
                    /*
                     * ContextMenuStripを新規作成
                     */
                    ToolStripMenuItem toolStripMenuItemOpen = new();                                // ToolStripMenuItemを追加
                    toolStripMenuItemOpen.Name = "ToolStripMenuItemOpen";
                    toolStripMenuItemOpen.Text = "Open(PDF)";
                    _contextMenuStrip.Items.Add(toolStripMenuItemOpen);

                    ToolStripMenuItem toolStripMenuItemPaste = new();                               // ToolStripMenuItemを追加
                    toolStripMenuItemPaste.Name = "ToolStripMenuItemPaste";
                    toolStripMenuItemPaste.Text = "Paste(ClipBoard)";
                    _contextMenuStrip.Items.Add(toolStripMenuItemPaste);

                    ToolStripMenuItem toolStripMenuItemDelete = new();                              // ToolStripMenuItemを追加
                    toolStripMenuItemDelete.Name = "ToolStripMenuItemDelete";
                    toolStripMenuItemDelete.Text = "Delete";
                    _contextMenuStrip.Items.Add(toolStripMenuItemDelete);

                    _contextMenuStrip.ItemClicked += RsContextMenuStrip_ItemClicked!;               // ItemClickedイベントを登録
                    ContextMenuStrip = _contextMenuStrip;
                    break;

                case false:
                    ShowToolbar = false;
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RsContextMenuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e) {
            byte[]? pdfBytes = null;

            switch(e.ClickedItem!.Name) {
                case "ToolStripMenuItemOpen":
                    _contextMenuStrip.Close();
                    /*
                     * PDFファイルを開いてbyte[]を取得
                     */
                    pdfBytes = ConvertPdfToBytes();
                    if(pdfBytes is null)
                        return;
                    /*
                     * 取得したPDFをRsPdfViewに表示
                     */
                    SetPdfViewToBytes(pdfBytes);

                    break;

                case "ToolStripMenuItemPaste":
                    _contextMenuStrip.Close();

                    /*
                     * クリップボードに画像が存在するか確認
                     */
                    if(!Clipboard.ContainsImage())
                        return;
                    /*
                     * クリップボードから画像を取得
                     */
                    using(Image? image = Clipboard.GetImage()) {
                        if(image is null)
                            return;
                        /*
                         * 画像をPDFのbyte[]に変換
                         */
                        pdfBytes = ConvertImageToPdfBytes(image);
                        /*
                         * 取得したPDFをRsPdfViewに表示
                         */
                        SetPdfViewToBytes(pdfBytes);
                    }
                    break;

                case "ToolStripMenuItemDelete":
                    Clear();
                    break;
            }
        }

        /// <summary>
        /// OpenFileDialogで選択されたPDFファイルをbyte[]として返す
        /// </summary>
        /// <returns>PDFファイルのbyte[]。キャンセルまたはエラーの場合はnull</returns>
        public byte[]? ConvertPdfToBytes() {
            using OpenFileDialog openFileDialog = new();
            openFileDialog.Title = "PDFファイルを選択してください";
            openFileDialog.Filter = "PDFファイル (*.pdf)|*.pdf";
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            openFileDialog.CheckFileExists = true;
            /*
             * PDFファイルを選択
             */
            if(openFileDialog.ShowDialog() != DialogResult.OK)
                return null;
            /*
             * PDFファイルをbyte[]に変換
             */
            try {
                return File.ReadAllBytes(openFileDialog.FileName);
            } catch(Exception ex) {
                Debug.WriteLine($"ConvertPdfToBytes: {ex}");
                return null;
            }
        }

        /// <summary>
        /// Bitmap を 1 ページの PDF に埋め込み、PDF の byte[] を返す
        /// （画像をそのまま PDF ページとして保存する）
        /// </summary>
        public byte[] ConvertImageToPdfBytes(Bitmap bitmap) {
            ArgumentNullException.ThrowIfNull(bitmap);
            /*
             * PDF生成処理を共通化
             */
            return CreateImagePdfBytes(bitmap);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="image"></param>
        /// <returns></returns>
        private byte[] ConvertImageToPdfBytes(Image image) {
            ArgumentNullException.ThrowIfNull(image);
            /*
             * PDF生成処理を共通化
             */
            return CreateImagePdfBytes(image);
        }

        /// <summary>
        /// Imageを1ページのPDFに変換してbyte[]で返す
        /// </summary>
        /// <param name="image">変換対象の画像</param>
        /// <returns>PDFデータ</returns>
        private byte[] CreateImagePdfBytes(Image image) {
            ArgumentNullException.ThrowIfNull(image);
            /*
             * 画像サイズをPDFのポイントに変換
             * 1インチ = 72ポイント
             */
            double horizontalDpi = image.HorizontalResolution;
            double verticalDpi = image.VerticalResolution;

            if(!double.IsFinite(horizontalDpi) || horizontalDpi <= 0)
                horizontalDpi = 96;

            if(!double.IsFinite(verticalDpi) || verticalDpi <= 0)
                verticalDpi = 96;

            double width = image.Width * 72.0 / horizontalDpi;
            double height = image.Height * 72.0 / verticalDpi;

            if(image.Width <= 0 || image.Height <= 0 ||
               !double.IsFinite(width) || !double.IsFinite(height) ||
               width <= 0 || height <= 0)
                throw new ArgumentException("画像サイズが不正です。", nameof(image));

            /*
             * JPEG形式の画像データを作成
             * 透過画像は白背景に合成する
             */
            using Bitmap bitmap = new(image.Width, image.Height);

            using(Graphics graphics = Graphics.FromImage(bitmap)) {
                graphics.Clear(Color.White);
                graphics.DrawImage(image, 0, 0, image.Width, image.Height);
            }

            using MemoryStream imageStream = new();

            /*
             * JPEGエンコーダーを取得
             */
            System.Drawing.Imaging.ImageCodecInfo? encoder = System.Drawing.Imaging.ImageCodecInfo.GetImageEncoders().FirstOrDefault(x => x.MimeType == "image/jpeg");
            if(encoder is null) {
                throw new InvalidOperationException(
                    "JPEGエンコーダーが見つかりません。"
                );
            }
            /*
             * JPEG品質を95に設定
             */
            using System.Drawing.Imaging.EncoderParameters parameters = new(1);
            parameters.Param[0] = new System.Drawing.Imaging.EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 95L);
            bitmap.Save(imageStream, encoder, parameters);
            byte[] imageBytes = imageStream.ToArray();
            /*
             * PDF出力用のMemoryStream
             */
            using MemoryStream pdfStream = new();
            /*
             * PDF構造を書き込む共通処理
             */
            void WriteText(string text) {
                byte[] bytes = Encoding.ASCII.GetBytes(text);
                pdfStream.Write(bytes, 0, bytes.Length);
            }
            /*
             * PDFの数値を小数点付きで書き込む
             */
            string PdfNumber(double value) {
                return value.ToString("0.######", CultureInfo.InvariantCulture);
            }
            /*
             * PDFの各オブジェクトの開始位置を記録
             */
            long[] offsets = new long[6];
            void BeginObject(int number) {
                offsets[number] = pdfStream.Position;
                WriteText($"{number} 0 obj\n");
            }
            void EndObject() {
                WriteText("\nendobj\n");
            }
            /*
             * PDFヘッダー
             */
            WriteText("%PDF-1.4\n");
            /*
             * 1. PDFドキュメント
             */
            BeginObject(1);
            WriteText("<< /Type /Catalog /Pages 2 0 R >>");
            EndObject();
            /*
             * 2. ページ一覧
             */
            BeginObject(2);
            WriteText("<< /Type /Pages /Kids [3 0 R] /Count 1 >>");
            EndObject();
            /*
             * 3. PDFページ
             */
            BeginObject(3);
            WriteText(
                $"<< /Type /Page " +
                $"/Parent 2 0 R " +
                $"/MediaBox [0 0 {PdfNumber(width)} {PdfNumber(height)}] " +
                $"/Resources << /XObject << /Im0 4 0 R >> >> " +
                $"/Contents 5 0 R >>"
            );
            EndObject();
            /*
             * 4. JPEG画像をPDFに埋め込む
             */
            BeginObject(4);
            WriteText(
                $"<< /Type /XObject " +
                $"/Subtype /Image " +
                $"/Width {image.Width} " +
                $"/Height {image.Height} " +
                $"/ColorSpace /DeviceRGB " +
                $"/BitsPerComponent 8 " +
                $"/Filter /DCTDecode " +
                $"/Length {imageBytes.Length} >>\n" +
                $"stream\n"
            );
            pdfStream.Write(imageBytes, 0, imageBytes.Length);
            WriteText("\nendstream");
            EndObject();
            /*
             * 5. PDFページに画像を描画する
             */
            string content = $"q\n" + $"{PdfNumber(width)} 0 0 {PdfNumber(height)} 0 0 cm\n" + $"/Im0 Do\n" + $"Q\n";
            byte[] contentBytes = Encoding.ASCII.GetBytes(content);
            BeginObject(5);
            WriteText($"<< /Length {contentBytes.Length} >>\n" + $"stream\n");
            pdfStream.Write(contentBytes, 0, contentBytes.Length);
            WriteText("endstream");
            EndObject();
            /*
             * PDFのオブジェクト位置情報を作成
             */
            long xrefPosition = pdfStream.Position;
            WriteText("xref\n0 6\n");
            WriteText("0000000000 65535 f \n");
            for(int i = 1; i <= 5; i++) {
                WriteText(
                    $"{offsets[i]:D10} 00000 n \n"
                );
            }
            /*
             * PDFの終了情報
             */
            WriteText(
                "trailer\n" +
                "<< /Size 6 /Root 1 0 R >>\n" +
                "startxref\n" +
                $"{xrefPosition}\n" +
                "%%EOF\n"
            );
            /*
             * PDFのbyte[]を返す
             */
            return pdfStream.ToArray();
        }

        /// <summary>
        /// 表示中の PDF を Image(Bitmap) として返す
        /// </summary>
        /// <param name="page">ページ番号（0から）</param>
        /// <param name="dpi">出力DPI（72～600、印刷用途なら300推奨）</param>
        /// <returns>Bitmap (Image)</returns>
        public Bitmap? GetPageImage(int page = 0, int dpi = 200) {
            /*
             * PDFが存在しない場合
             */
            if(this.PdfDocument is null) {
                return null;
            }
            /*
             * ページ番号の確認
             */
            if(page < 0 || page >= this.PdfDocument.PageCount) {
                return null;
            }
            /*
             * DPIの確認
             */
            if(dpi < 72 || dpi > 600) {
                Debug.WriteLine($"GetPageImage: DPIが範囲外です。DPI={dpi}");
                return null;
            }
            try {
                /*
                 * ページサイズを取得
                 */
                var size = this.PdfDocument.PageSizes[page];
                /*
                 * 実寸に合わせたピクセル数を計算
                 */
                double widthValue = size.Width * dpi / 72.0;
                double heightValue = size.Height * dpi / 72.0;
                /*
                 * Bitmapサイズの確認
                 */
                if(!double.IsFinite(widthValue) || !double.IsFinite(heightValue) || widthValue < 1 || heightValue < 1 || widthValue > int.MaxValue || heightValue > int.MaxValue) {
                    Debug.WriteLine($"GetPageImage: Bitmapサイズが不正です。Width={widthValue}, Height={heightValue}");
                    return null;
                }
                /*
                 * Bitmapサイズを整数に変換
                 */
                int width = (int)Math.Round(widthValue);
                int height = (int)Math.Round(heightValue);
                /*
                 * PdfiumViewerのRenderを使用してBitmapを生成
                 */
                Bitmap bitmap = (Bitmap)this.PdfDocument.Render(page, width, height, dpi, dpi, PdfRenderFlags.Annotations);
                return bitmap;

            } catch(Exception ex) {
                Debug.WriteLine(ex);
                MessageBox.Show($"PDFページの描画に失敗しました。\r\n{ex.Message}", "PDF描画エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// ※PDFの表示
        /// PDFをMemoryStreamから読み込む
        /// </summary>
        public void SetPdfViewToStream(MemoryStream? stream) {
            /*
             * ストリームが存在しない場合
             */
            if(stream is null) {
                Clear();
                return;
            }
            /*
             * ストリームの内容をコピー
             * 呼び出し元のMemoryStreamは破棄しない
             */
            byte[] bytes = stream.ToArray();
            /*
             * PDF表示処理を共通化
             */
            SetPdfViewToBytes(bytes);
        }

        /// <summary>
        /// PDFまたは画像byte[]を読み込む
        /// PDFならそのまま、画像ならPDFに変換して読み込む
        /// </summary>
        /// <param name="bytes">PDFまたは画像データ</param>
        public void SetPdfViewToBytes(byte[]? bytes) {
            /*
             * データが存在しない場合
             */
            if(bytes is null || bytes.Length == 0) {
                Clear();
                return;
            }
            try {
                /*
                 * PDF以外の場合は画像として処理
                 */
                if(!IsPdf(bytes)) {
                    using MemoryStream stream = new(bytes, false);
                    using Bitmap bitmap = new(stream);
                    /*
                     * 画像をPDFに変換
                     */
                    bytes = ConvertImageToPdfBytes(bitmap);
                }
                /*
                 * 以前のPDFを破棄
                 */
                Clear();
                /*
                 * PDFデータをMemoryStreamに読み込む
                 */
                MemoryStream = new MemoryStream(bytes, false);
                MemoryStream.Position = 0;
                /*
                 * PDFドキュメントを生成
                 */
                PdfDocument = PdfDocument.Load(MemoryStream);
                /*
                 * PDFを表示
                 */
                Document = PdfDocument;
                /*
                 * 横幅に合わせる
                 */
                ZoomMode = PdfViewerZoomMode.FitBest;

            } catch(Exception ex) {
                /*
                 * 読み込みに失敗したPDFを破棄
                 */
                Clear();
                MessageBox.Show($"PDFまたは画像の読み込みに失敗しました。\r\n{ex.Message}", "PDF読み込みエラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// PDFかどうか判定（%PDF-）
        /// </summary>
        private bool IsPdf(byte[] bytes) {
            if(bytes.Length < 5) {
                return false;
            }

            return bytes[0] == 0x25 && // %
                   bytes[1] == 0x50 && // P
                   bytes[2] == 0x44 && // D
                   bytes[3] == 0x46 && // F
                   bytes[4] == 0x2D;   // -
        }

        /// <summary>
        /// 表示中のPDFを破棄する
        /// </summary>
        public void Clear() {
            /*
             * PDF表示を解除
             */
            Document = null;
            /*
             * PDFドキュメントを破棄
             */
            PdfDocument?.Dispose();
            PdfDocument = null;
            /*
             * MemoryStreamを破棄
             */
            MemoryStream?.Dispose();
            MemoryStream = null;
            /*
             * 再描画して確実に消す
             */
            if(!IsDisposed && !Disposing) {
                Invalidate();
                Refresh();
            }
        }

        //----------------------------------------------------------------------------------
        //
        // アクセサー
        //
        //----------------------------------------------------------------------------------

        /// <summary>
        /// true:Toolbarを表示する false:Toolbarを非表示にする
        /// </summary>
        [Category("RisSoft")]
        [Browsable(false)]
        [Description("")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ToolStripMenuItemFlag {
            get => _toolStripMenuItemFlag;
            set => _toolStripMenuItemFlag = value;
        }
        /// <summary>
        /// 
        /// </summary>
        [Category("RisSoft")]
        [Browsable(false)]
        [Description("")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public PdfDocument? PdfDocument {
            get {
                return _pdfDocument;
            }
            private set {
                _pdfDocument = value;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        [Category("RisSoft")]
        [Browsable(false)]
        [Description("")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public MemoryStream? MemoryStream {
            get {
                return _memoryStream;
            }
            private set {
                _memoryStream = value;
            }
        }
    }
}