namespace RisControls {
    partial class RsPdfView {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing) {
            if(disposing) {
                /*
                 * PDF表示を解除
                 */
                this.Document = null;
                /*
                 * PDFドキュメントを破棄
                 */
                _pdfDocument?.Dispose();
                _pdfDocument = null;
                /*
                 * MemoryStreamを破棄
                 */
                _memoryStream?.Dispose();
                _memoryStream = null;
                /*
                 * コンポーネントを破棄
                 */
                components?.Dispose();
            }

            base.Dispose(disposing);
        }

        #region コンポーネント デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を 
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent() {
            SuspendLayout();
            // 
            // RsPdfView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            Name = "RsPdfView";
            Load += RsPdfView_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
