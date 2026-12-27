/*
 * 2026-10-24
 */
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

using Common;

using Entity;

namespace RisControls {
    public partial class SetLabel : Label {
        ///----------------------------------------------------------------------------------
        //
        // delegate
        //
        //----------------------------------------------------------------------------------
        public event EventHandler SetLabel_ContextMenuStripOpened = delegate { };
        public event EventHandler SetLabel_ToolStripMenuItemClick = delegate { };
        public event EventHandler SetLabel_MouseEnter = delegate { };
        public event EventHandler SetLabel_MouseLeave = delegate { };
        public event MouseEventHandler SetLabel_MouseClick = delegate { };
        public event MouseEventHandler SetLabel_MouseDoubleClick = delegate { };
        public event MouseEventHandler SetLabel_MouseDown = delegate { };
        public event MouseEventHandler SetLabel_MouseMove = delegate { };
        public event MouseEventHandler SetLabel_MouseUp = delegate { };
        /*
         * ToolTip
         */
        private readonly ToolTip _memoToolTip = new();
        /*
         * 共通で使用するフォントと文字列描画の設定
         */
        private static readonly Font _font1 = new("Yu Gothic UI", 12, FontStyle.Regular, GraphicsUnit.Pixel);
        private static readonly Font _font2 = new("Yu Gothic UI", 11, FontStyle.Regular, GraphicsUnit.Pixel);
        private static readonly Font _font3 = new("Yu Gothic UI", 10, FontStyle.Regular, GraphicsUnit.Pixel);
        private SolidBrush brushBlack = new(Color.Black);
        private SolidBrush brushRed = new(Color.Red);

        private static readonly StringFormat _stringFormat = new() {
            Alignment = StringAlignment.Center,
            FormatFlags = StringFormatFlags.FitBlackBox,
            LineAlignment = StringAlignment.Center
        };
        /*
         * プロパティ
         */
        private bool _mouseEnterFlag = false;            // マウスカーソルがLabel上にあるかどうかのフラグ
        /*
         * Dictionary
         */
        private static Dictionary<int, Color> _dictionaryClassificationCode = new Dictionary<int, Color>(){{10, Color.Black},                               // 雇上
                                                                                                           {11, Color.Chocolate},                           // 区契
                                                                                                           {12, Color.Black},                               // 臨時
                                                                                                           {20, Color.DarkGray},                            // 清掃工場
                                                                                                           {30, Color.Black},                               // 社内
                                                                                                           {40, Color.Black},                               // 水物
                                                                                                           {50, Color.Black},                               // 一般
                                                                                                           {51, Color.Black},                               // 社用車
                                                                                                           {90, Color.Black},                               // 事務所・整備
                                                                                                           {91, Color.Black},                               // 指名休暇
                                                                                                           {96, Color.Black},                               // バイト欠勤
                                                                                                           {97, Color.Black},                               // 労供欠勤
                                                                                                           {98, Color.Black},                               // 有給休暇
                                                                                                           {99, Color.Black}};                              // 指定なし
        private static Dictionary<int, SolidBrush> _dictionaryManagedSpaceCode = new Dictionary<int, SolidBrush>(){{0, new SolidBrush(Color.White)},        // 該当なし
                                                                                                                   {1, new SolidBrush(Color.White)},        // 足立車庫
                                                                                                                   {2, new SolidBrush(Color.LightSkyBlue)}, // 三郷車庫
                                                                                                                   {3, new SolidBrush(Color.White)},        // ２丁目事務所
                                                                                                                   {4, new SolidBrush(Color.White)},        // リサイクルセンター
                                                                                                                   {5, new SolidBrush(Color.White)}};       // 産廃車庫
        /*
         * Timer
         * ClickイベントとDoubleClickイベントの両方を使用するために、Clickイベントを遅延させるためのTimer
         */
        private System.Windows.Forms.Timer _clickTimer = new();
        private MouseEventArgs? _clickArgs;
        /*
         * ドラッグ開始ポイント
         */
        private Point _dragStartPoint;
        private bool _dragStarted;
        private Size dragSize = SystemInformation.DragSize;
        /*
         * アクセサー
         * 初期値を設定しておくこと。設定しないと、DB操作でnullのままになってしまう。
         */
        private SetMaster? _setMaster;
        private bool _operationFlag;
        private bool _VehicleDispatchFlag;
        private int? _managedSpaceCode;
        private int? _classificationCode;
        private bool? _lastRollCallFlag;
        private DateTime? _lastRollCallYmdHms;
        private bool? _setMemoFlag;
        private string? _setMemo;
        private int? _shiftCode;
        private bool? _standByFlag;
        private bool? _addWorkerFlag;
        private bool? _contactInformationFlag;
        private bool? _faxTransmissionFlag;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="setMaster"></param>
        public SetLabel(SetMaster setMaster) {
            /*
             * アクセサー　初期化
             */
            SetMaster = setMaster;
            OperationFlag = false;
            VehicleDispatchFlag = false;
            ManagedSpaceCode = 0;
            ClassificationCode = 0;
            LastRollCallFlag = false;
            LastRollCallYmdHms = new(1900, 1, 1);
            SetMemoFlag = false;
            SetMemo = string.Empty;
            ShiftCode = 0;
            StandByFlag = false;
            AddWorkerFlag = false;
            ContactInformationFlag = false;
            FaxTransmissionFlag = false;
            /* 
             * ダブルバッファリングを有効にする
             */
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            /*
             * InitializeControl
             */
            AllowDrop = false;
            BackColor = Color.Transparent;
            BorderStyle = BorderStyle.None;
            Height = Constants.LabelHeight;
            Margin = new Padding(2);
            Name = "SetLabel";
            Padding = new(0);
            Width = Constants.LabelWidth;
            /*
             * ContextMenuStripを作成
             */
            CreateContextMenuStrip();
            /*
             * Timer
             */
            _clickTimer.Interval = SystemInformation.DoubleClickTime;
            _clickTimer.Tick += ClickTimer_Tick;
        }

        //----------------------------------------------------------------------------------
        //
        // Event
        //
        //----------------------------------------------------------------------------------
        protected override void OnPaint(PaintEventArgs pe) {
            /*
             * SetMaster Nullの場合は描画しない
             */
            if(SetMaster is null)
                return;

            pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            pe.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            /*
             * Labelサイズ
             */
            Rectangle rect = new(2, 2, Width - 8, Height - 8); // Labelの描画領域を取得し、影を考慮して少し小さくする
            /*
             * 影を描画
             */
            Rectangle shadowRect = rect; // 影の位置をずらす
            shadowRect.Offset(3, 3);
            using(GraphicsPath shadowPath = new()) {
                // 影のパスを作成
                shadowPath.AddRoundedRectangle(shadowRect, new Size(4, 4));
                using SolidBrush shadowBrush = new(Color.FromArgb(80, 0, 0, 0));
                pe.Graphics.FillPath(shadowBrush, shadowPath);
            }
            /*
             * Labelを描画
             */
            using(GraphicsPath path = new()) {
                // Labelのパスを作成
                path.AddRoundedRectangle(rect, new Size(8, 8));

                using Pen borderPen = new(_dictionaryClassificationCode[ClassificationCode ?? 99], 2);
                using SolidBrush fillBrush = new(OperationFlag ? _mouseEnterFlag ? Color.LightBlue : _dictionaryManagedSpaceCode[ManagedSpaceCode ?? 0].Color : Color.OrangeRed);

                pe.Graphics.FillPath(fillBrush, path);
                pe.Graphics.DrawPath(borderPen, path);
            }
            /*
             * 文字(配車先)を描画
             */
            Rectangle rectangle = new(0, 0, Width - 4, Height - 4);
            string setText = $"{SetMaster.SetName1}\r\n" + $"{SetMaster.SetName2}\r\n" + $"{SetMaster.SetCode}";
            pe.Graphics.DrawString(setText, _font1, brushBlack, rectangle, _stringFormat);

            using StringFormat format = new() {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            /*
             * 作業員付きの場合は「(作付)」を描画
             */
            if(AddWorkerFlag == true) {
                Rectangle addWorkerRect = new(0, Height - 27, Width - 4, 18);
                pe.Graphics.DrawString("(作付)", _font3, brushBlack, addWorkerRect, format);
            }
            /*
             * 勤務区分(早/遅)を描画
             */
            string shiftText = ShiftCode switch {
                1 => "早",
                2 => "遅",
                _ => ""
            };
            if(!string.IsNullOrEmpty(shiftText)) {
                Rectangle shiftRect = new(6, Height - 26, 16, 18);
                pe.Graphics.DrawString(shiftText, _font2, brushRed, shiftRect, format);
            }
            /*
             * 待機を描画
             */
            if(StandByFlag == true) {
                Rectangle standByRect = new(20, Height - 27, Width - 4, 18);
                pe.Graphics.DrawString("待", _font2, brushRed, standByRect, format);
            }
            /*
             * 連絡事項がある場合、上部に赤い角丸の線を描画する
             */
            if(ContactInformationFlag == true) {
                using(Pen pen = new(Color.Red, 6)) {
                    // 線の両端を丸くする
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    // アンチエイリアスを有効にする
                    pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    // 線の長さ
                    int lineWidth = 30;
                    // 中央位置を計算
                    int startX = (ClientSize.Width - 3 - lineWidth) / 2;
                    // 赤い横線を描画する
                    pe.Graphics.DrawLine(pen, startX, 8, startX + lineWidth, 8);
                }
            }
            /*
             * メモがある場合、左上に青い球を描画する
             */
            if(SetMemoFlag == true) {
                /*
                 * 球の位置とサイズ
                 * 左からの位置/上からの位置/球の幅/球の高さ
                 */
                Rectangle setMemoFlagRect = new(1, 1, 12, 12);
                // アンチエイリアスを有効にする
                pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                // 球のグラデーションを作成
                using(GraphicsPath path = new()) {
                    path.AddEllipse(setMemoFlagRect);
                    using(PathGradientBrush brush = new(path)) {
                        // 中央を明るい青色にする
                        brush.CenterColor = Color.DeepSkyBlue;
                        // 外周を濃い青色にする
                        brush.SurroundColors = [Color.Blue];
                        // 光の位置を左上にずらす
                        brush.CenterPoint = new PointF(setMemoFlagRect.X + (setMemoFlagRect.Width * 0.3f), setMemoFlagRect.Y + (setMemoFlagRect.Height * 0.3f));
                        // 球を描画
                        pe.Graphics.FillEllipse(brush, setMemoFlagRect);
                    }
                }
                // 球の外枠を描画
                using(Pen pen = new(Color.DarkBlue, 1)) {
                    pe.Graphics.DrawEllipse(pen, setMemoFlagRect);
                }
            }
            /*
             * 帰庫点呼
             */
            if(LastRollCallFlag == true) {
                /*
                 * 球の位置とサイズ
                 * 左からの位置/上からの位置/球の幅/球の高さ
                 */
                Rectangle lastRollCallRect = new(53, 1, 12, 12);
                // アンチエイリアスを有効にする
                pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                // 球のグラデーションを作成
                using(GraphicsPath path = new()) {
                    path.AddEllipse(lastRollCallRect);
                    using(PathGradientBrush brush = new(path)) {
                        // 中央を明るい青色にする
                        brush.CenterColor = Color.DarkGray;
                        // 外周を濃い青色にする
                        brush.SurroundColors = [Color.Black];
                        // 光の位置を左上にずらす
                        brush.CenterPoint = new PointF(lastRollCallRect.X + (lastRollCallRect.Width * 0.3f), lastRollCallRect.Y + (lastRollCallRect.Height * 0.3f));
                        // 球を描画
                        pe.Graphics.FillEllipse(brush, lastRollCallRect);
                    }
                }
                // 球の外枠を描画
                using(Pen pen = new(Color.DarkBlue, 1)) {
                    pe.Graphics.DrawEllipse(pen, lastRollCallRect);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ContextMenuStripOpened(object sender, EventArgs e) {
            /*
             * ContextMenuStripを取得する
             */
            if(sender is ContextMenuStrip contextMenuStrip && contextMenuStrip.SourceControl is SetLabel setLabel) {

                /*
                 * 親Controlの種類によってItemのEnabledを設定する
                 */
                switch(setLabel.Parent) {
                    case SetControl:
                        contextMenuStrip.Items["ToolStripMenuItemSetDetail"]!.Enabled = true;                           // 配車先の情報を表示する
                        contextMenuStrip.Items["ToolStripMenuItemDriversReport"]!.Enabled = true;                       // 日報を作成する
                        contextMenuStrip.Items["ToolStripMenuItemSetOperation"]!.Enabled = true;                        // 配車の状態
                        contextMenuStrip.Items["ToolStripMenuItemSetWarehouse"]!.Enabled = true;                        // 管理地
                        contextMenuStrip.Items["ToolStripMenuItemClassification"]!.Enabled = true;                      // 雇上・区契
                        contextMenuStrip.Items["ToolStripMenuItemAddWorker"]!.Enabled = true;                           // 作業員付きの配置
                        contextMenuStrip.Items["ToolStripMenuItemShift"]!.Enabled = true;                               // 早番・遅番
                        contextMenuStrip.Items["ToolStripMenuItemStandBy"]!.Enabled = true;                             // 待機
                        contextMenuStrip.Items["ToolStripMenuItemContactInformation"]!.Enabled = true;                  // 連絡事項
                        contextMenuStrip.Items["ToolStripMenuItemSetMemo"]!.Enabled = true;                             // メモを作成・編集する
                        contextMenuStrip.Items["ToolStripMenuItemFaxInformation"]!.Enabled = true;                      // 代車・代番Fax作成確認
                        contextMenuStrip.Items["ToolStripMenuItemCreateFax"]!.Enabled = true;                           // 代車・代番Faxを作成する
                        contextMenuStrip.Items["ToolStripMenuItemSetDelete"]!.Enabled = true;                           //削除する
                        contextMenuStrip.Items["ToolStripMenuItemSetProperty"]!.Enabled = true;                         //プロパティ
                        break;
                    case DetailBoxFlowLayoutPanel:
                        contextMenuStrip.Items["ToolStripMenuItemSetDetail"]!.Enabled = false;                          // 配車先の情報を表示する
                        contextMenuStrip.Items["ToolStripMenuItemDriversReport"]!.Enabled = false;                      // 日報を作成する
                        contextMenuStrip.Items["ToolStripMenuItemSetOperation"]!.Enabled = false;                       // 配車の状態
                        contextMenuStrip.Items["ToolStripMenuItemSetWarehouse"]!.Enabled = false;                       // 管理地
                        contextMenuStrip.Items["ToolStripMenuItemClassification"]!.Enabled = false;                     // 雇上・区契
                        contextMenuStrip.Items["ToolStripMenuItemAddWorker"]!.Enabled = false;                          // 作業員付きの配置
                        contextMenuStrip.Items["ToolStripMenuItemShift"]!.Enabled = false;                              // 早番・遅番
                        contextMenuStrip.Items["ToolStripMenuItemStandBy"]!.Enabled = false;                            // 待機
                        contextMenuStrip.Items["ToolStripMenuItemContactInformation"]!.Enabled = false;                 // 連絡事項
                        contextMenuStrip.Items["ToolStripMenuItemSetMemo"]!.Enabled = false;                            // メモを作成・編集する
                        contextMenuStrip.Items["ToolStripMenuItemFaxInformation"]!.Enabled = false;                     // 代車・代番Fax作成確認
                        contextMenuStrip.Items["ToolStripMenuItemCreateFax"]!.Enabled = false;                          // 代車・代番Fax作成確認
                        contextMenuStrip.Items["ToolStripMenuItemSetDelete"]!.Enabled = false;                          //削除する
                        contextMenuStrip.Items["ToolStripMenuItemSetProperty"]!.Enabled = true;                         //プロパティ
                        break;
                    case StockBoxFlowLayoutPanel:
                        contextMenuStrip.Items["ToolStripMenuItemSetDetail"]!.Enabled = false;                          // 配車先の情報を表示する
                        contextMenuStrip.Items["ToolStripMenuItemDriversReport"]!.Enabled = false;                      // 日報を作成する
                        contextMenuStrip.Items["ToolStripMenuItemSetOperation"]!.Enabled = false;                       // 配車の状態
                        contextMenuStrip.Items["ToolStripMenuItemSetWarehouse"]!.Enabled = false;                       // 管理地
                        contextMenuStrip.Items["ToolStripMenuItemClassification"]!.Enabled = false;                     // 雇上・区契
                        contextMenuStrip.Items["ToolStripMenuItemAddWorker"]!.Enabled = false;                          // 作業員付きの配置
                        contextMenuStrip.Items["ToolStripMenuItemShift"]!.Enabled = false;                              // 早番・遅番
                        contextMenuStrip.Items["ToolStripMenuItemStandBy"]!.Enabled = false;                            // 待機
                        contextMenuStrip.Items["ToolStripMenuItemContactInformation"]!.Enabled = false;                 // 連絡事項
                        contextMenuStrip.Items["ToolStripMenuItemSetMemo"]!.Enabled = false;                            // メモを作成・編集する
                        contextMenuStrip.Items["ToolStripMenuItemFaxInformation"]!.Enabled = false;                     // 代車・代番Fax作成確認
                        contextMenuStrip.Items["ToolStripMenuItemCreateFax"]!.Enabled = false;                          // 代車・代番Fax作成確認
                        contextMenuStrip.Items["ToolStripMenuItemSetDelete"]!.Enabled = false;                          //削除する
                        contextMenuStrip.Items["ToolStripMenuItemSetProperty"]!.Enabled = true;                         //プロパティ
                        break;
                }
            }
            SetLabel_ContextMenuStripOpened.Invoke(sender, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ToolStripMenuItemClick(object sender, EventArgs e) {
            SetLabel_ToolStripMenuItemClick.Invoke(sender, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        protected override void OnMouseDown(MouseEventArgs e) {
            /*
             * DragDrop
             */
            if(e.Button == MouseButtons.Left) {
                _dragStartPoint = e.Location;
                _dragStarted = false;
            }

            SetLabel_MouseDown.Invoke(this, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        protected override void OnMouseClick(MouseEventArgs e) {
            /*
             * 左クリック以外は処理しない
             */
            if(e.Button != MouseButtons.Left)
                return;
            /*
             * ドラッグ中はClick処理を行わない
             */
            if(_dragStarted)
                return;
            /*
             * Click情報を保存してTimerを開始する
             */
            _clickArgs = e;
            _clickTimer.Stop();
            _clickTimer.Start();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        protected override void OnMouseDoubleClick(MouseEventArgs e) {
            /*
             * 左ダブルクリック以外は処理しない
             */
            if(e.Button != MouseButtons.Left)
                return;
            /*
             * Click用Timerを停止する
             */
            _clickTimer.Stop();
            _clickArgs = null;
            /*
             * DoubleClickイベントを発行する
             */
            SetLabel_MouseDoubleClick.Invoke(this, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected override void OnMouseEnter(EventArgs e) {
            base.OnMouseEnter(e);

            _mouseEnterFlag = true; // マウスカーソルがLabel上にある
            Invalidate(); // 再描画
            /* メモが存在する場合は表示 */
            if(!string.IsNullOrEmpty(SetMemo))
                _memoToolTip.Show(SetMemo, this, Width / 2, Height, 10000);

            SetLabel_MouseEnter.Invoke(this, e); // デリゲートを呼び出す
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected override void OnMouseLeave(EventArgs e) {
            base.OnMouseLeave(e);

            _mouseEnterFlag = false; // マウスカーソルがLabel上にない
            Invalidate(); // 再描画
            _memoToolTip.Hide(this); // メモを非表示

            SetLabel_MouseLeave.Invoke(this, e); // デリゲートを呼び出す
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        protected override void OnMouseMove(MouseEventArgs e) {
            /*
             * DragDrop
             * 左ボタン以外は処理しない
             */
            if(e.Button != MouseButtons.Left)
                return;
            /*
             * 既にドラッグ中なら処理しない
             */
            if(_dragStarted)
                return;
            /*
             * MouseDown時の位置からどれだけ移動したか取得する
             */
            int dx = Math.Abs(e.X - _dragStartPoint.X);
            int dy = Math.Abs(e.Y - _dragStartPoint.Y);
            /*
             * Windows標準のドラッグ開始距離を超えた場合
             */
            if(dx > dragSize.Width || dy > dragSize.Height) {
                /*
                 * ドラッグ開始フラグを立てる
                 */
                _dragStarted = true;
                /*
                 * Drag&Dropを開始する
                 * this をドラッグデータとして渡す
                 * Move は移動操作を表す
                 */
                DoDragDrop(this, DragDropEffects.Move);
            }

            SetLabel_MouseMove.Invoke(this, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        protected override void OnMouseUp(MouseEventArgs e) {
            /*
             * DragDrop
             */
            _dragStarted = false;

            SetLabel_MouseUp.Invoke(this, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ClickTimer_Tick(object? sender, EventArgs e) {
            /*
             * Timerを停止する
             */
            _clickTimer.Stop();
            /*
             * Click情報が存在する場合のみイベントを発行する
             */
            if(_clickArgs is MouseEventArgs args) {
                _clickArgs = null;
                SetLabel_MouseClick?.Invoke(this, args);
            }
        }

        //----------------------------------------------------------------------------------
        //
        // ContextMenuStrip
        //
        //----------------------------------------------------------------------------------
        ContextMenuStrip contextMenuStrip = new();
        ToolStripMenuItem toolStripMenuItem00 = new("配車先の情報を表示する");
        ToolStripMenuItem toolStripMenuItem01 = new("運転日報を印刷する");
        ToolStripMenuItem toolStripMenuItem02 = new("配車の状態"); // 親アイテム
        ToolStripMenuItem toolStripMenuItem02_0 = new("配車する"); // 子アイテム１
        ToolStripMenuItem toolStripMenuItem02_1 = new("休車する"); // 子アイテム２
        ToolStripMenuItem toolStripMenuItem03 = new("管理地"); // 親アイテム
        ToolStripMenuItem toolStripMenuItem03_0 = new("本社管理"); // 子アイテム１
        ToolStripMenuItem toolStripMenuItem03_1 = new("三郷管理"); // 子アイテム２
        ToolStripMenuItem toolStripMenuItem04 = new("雇上・区契"); // 親アイテム
        ToolStripMenuItem toolStripMenuItem04_0 = new("雇上契約に変更する"); // 子アイテム１
        ToolStripMenuItem toolStripMenuItem04_1 = new("区契約に変更する"); // 子アイテム２
        ToolStripMenuItem toolStripMenuItem05 = new("作業員付きの配置"); // 親アイテム
        ToolStripMenuItem toolStripMenuItem05_0 = new("作業員付きに変更する"); // 子アイテム１
        ToolStripMenuItem toolStripMenuItem05_1 = new("作業員なしに変更する"); // 子アイテム２
        ToolStripMenuItem toolStripMenuItem06 = new("早番・遅番"); // 親アイテム
        ToolStripMenuItem toolStripMenuItem06_0 = new("早番に変更する"); // 子アイテム１
        ToolStripMenuItem toolStripMenuItem06_1 = new("遅番に変更する"); // 子アイテム２
        ToolStripMenuItem toolStripMenuItem06_2 = new("解除する"); // 子アイテム３
        ToolStripMenuItem toolStripMenuItem07 = new("待機"); // 親アイテム
        ToolStripMenuItem toolStripMenuItem07_0 = new("待機に変更する"); // 子アイテム１
        ToolStripMenuItem toolStripMenuItem07_1 = new("待機を解除する"); // 子アイテム２
        ToolStripMenuItem toolStripMenuItem08 = new("連絡事項"); // 親アイテム
        ToolStripMenuItem toolStripMenuItem08_0 = new("連絡事項あり"); // 子アイテム１
        ToolStripMenuItem toolStripMenuItem08_1 = new("連絡事項なし"); // 子アイテム２
        ToolStripMenuItem toolStripMenuItem09 = new("メモを作成・編集する(点呼記録簿に転写)");
        ToolStripMenuItem toolStripMenuItem10 = new("代車・代番Fax作成確認"); // 親アイテム
        ToolStripMenuItem toolStripMenuItem10_0 = new("Fax送信をする"); // 子アイテム１
        ToolStripMenuItem toolStripMenuItem10_1 = new("Fax送信をしない"); // 子アイテム２
        ToolStripMenuItem toolStripMenuItem11 = new("代車・代番Faxを作成する");
        ToolStripMenuItem toolStripMenuItem12 = new("削除する");
        ToolStripMenuItem toolStripMenuItem13 = new("プロパティ");

        private void CreateContextMenuStrip() {
            contextMenuStrip.Name = "ContextMenuStripSetLabel";
            contextMenuStrip.Opened += ContextMenuStripOpened!;
            this.ContextMenuStrip = contextMenuStrip;
            /*
             * 配車先の情報を表示する
             */
            toolStripMenuItem00.Name = "ToolStripMenuItemSetDetail";
            toolStripMenuItem00.Click += ToolStripMenuItemClick!;
            contextMenuStrip.Items.Add(toolStripMenuItem00);
            /*
             * 日報を作成する
             */
            toolStripMenuItem01.Name = "ToolStripMenuItemDriversReport";
            toolStripMenuItem01.Click += ToolStripMenuItemClick!;
            contextMenuStrip.Items.Add(toolStripMenuItem01);
            /*
             * スペーサー
             */
            contextMenuStrip.Items.Add(new ToolStripSeparator());
            /*
             * 配車の状態
             */
            toolStripMenuItem02.Name = "ToolStripMenuItemSetOperation";
            toolStripMenuItem02_0.Name = "ToolStripMenuItemSetOperationTrue";
            toolStripMenuItem02_0.Click += ToolStripMenuItemClick!;
            toolStripMenuItem02.DropDownItems.Add(toolStripMenuItem02_0);
            contextMenuStrip.Items.Add(toolStripMenuItem02);
            toolStripMenuItem02_1.Name = "ToolStripMenuItemSetOperationFalse";
            toolStripMenuItem02_1.Click += ToolStripMenuItemClick!;
            toolStripMenuItem02.DropDownItems.Add(toolStripMenuItem02_1);
            contextMenuStrip.Items.Add(toolStripMenuItem02);
            /*
             * 管理地
             */
            toolStripMenuItem03.Name = "ToolStripMenuItemSetWarehouse";
            toolStripMenuItem03_0.Name = "ToolStripMenuItemSetWarehouseAdachi";
            toolStripMenuItem03_0.Click += ToolStripMenuItemClick!;
            toolStripMenuItem03.DropDownItems.Add(toolStripMenuItem03_0);
            contextMenuStrip.Items.Add(toolStripMenuItem03);
            toolStripMenuItem03_1.Name = "ToolStripMenuItemSetWarehouseMisato";
            toolStripMenuItem03_1.Click += ToolStripMenuItemClick!;
            toolStripMenuItem03.DropDownItems.Add(toolStripMenuItem03_1);
            contextMenuStrip.Items.Add(toolStripMenuItem03);
            /*
             * 雇上・区契
             */
            toolStripMenuItem04.Name = "ToolStripMenuItemClassification";
            toolStripMenuItem04_0.Name = "ToolStripMenuItemClassificationYOUJYOU";
            toolStripMenuItem04_0.Click += ToolStripMenuItemClick!;
            toolStripMenuItem04.DropDownItems.Add(toolStripMenuItem04_0);
            contextMenuStrip.Items.Add(toolStripMenuItem04);
            toolStripMenuItem04_1.Name = "ToolStripMenuItemClassificationKUKEI";
            toolStripMenuItem04_1.Click += ToolStripMenuItemClick!;
            toolStripMenuItem04.DropDownItems.Add(toolStripMenuItem04_1);
            contextMenuStrip.Items.Add(toolStripMenuItem04);
            /*
             * 作業員付きの配置
             */
            toolStripMenuItem05.Name = "ToolStripMenuItemAddWorker";
            toolStripMenuItem05_0.Name = "ToolStripMenuItemAddWorkerTrue";
            toolStripMenuItem05_0.Click += ToolStripMenuItemClick!;
            toolStripMenuItem05.DropDownItems.Add(toolStripMenuItem05_0);
            contextMenuStrip.Items.Add(toolStripMenuItem05);
            toolStripMenuItem05_1.Name = "ToolStripMenuItemAddWorkerFalse";
            toolStripMenuItem05_1.Click += ToolStripMenuItemClick!;
            toolStripMenuItem05.DropDownItems.Add(toolStripMenuItem05_1);
            contextMenuStrip.Items.Add(toolStripMenuItem05);
            /*
             * 早番・遅番
             */
            toolStripMenuItem06.Name = "ToolStripMenuItemShift";
            toolStripMenuItem06_0.Name = "ToolStripMenuItemShiftFirst";
            toolStripMenuItem06_0.Click += ToolStripMenuItemClick!;
            toolStripMenuItem06.DropDownItems.Add(toolStripMenuItem06_0);
            contextMenuStrip.Items.Add(toolStripMenuItem06);
            toolStripMenuItem06_1.Name = "ToolStripMenuItemShiftLater";
            toolStripMenuItem06_1.Click += ToolStripMenuItemClick!;
            toolStripMenuItem06.DropDownItems.Add(toolStripMenuItem06_1);
            contextMenuStrip.Items.Add(toolStripMenuItem06);
            toolStripMenuItem06_2.Name = "ToolStripMenuItemShiftNone";
            toolStripMenuItem06_2.Click += ToolStripMenuItemClick!;
            toolStripMenuItem06.DropDownItems.Add(toolStripMenuItem06_2);
            contextMenuStrip.Items.Add(toolStripMenuItem06);
            /*
             * 待機
             */
            toolStripMenuItem07.Name = "ToolStripMenuItemStandBy";
            toolStripMenuItem07_0.Name = "ToolStripMenuItemStandByTrue";
            toolStripMenuItem07_0.Click += ToolStripMenuItemClick!;
            toolStripMenuItem07.DropDownItems.Add(toolStripMenuItem07_0);
            contextMenuStrip.Items.Add(toolStripMenuItem07);
            toolStripMenuItem07_1.Name = "ToolStripMenuItemStandByFalse";
            toolStripMenuItem07_1.Click += ToolStripMenuItemClick!;
            toolStripMenuItem07.DropDownItems.Add(toolStripMenuItem07_1);
            contextMenuStrip.Items.Add(toolStripMenuItem07);
            /*
             * 連絡事項
             */
            toolStripMenuItem08.Name = "ToolStripMenuItemContactInformation";
            toolStripMenuItem08_0.Name = "ToolStripMenuItemContactInformationTrue";
            toolStripMenuItem08_0.Click += ToolStripMenuItemClick!;
            toolStripMenuItem08.DropDownItems.Add(toolStripMenuItem08_0);
            contextMenuStrip.Items.Add(toolStripMenuItem08);
            toolStripMenuItem08_1.Name = "ToolStripMenuItemContactInformationFalse";
            toolStripMenuItem08_1.Click += ToolStripMenuItemClick!;
            toolStripMenuItem08.DropDownItems.Add(toolStripMenuItem08_1);
            contextMenuStrip.Items.Add(toolStripMenuItem08);
            /*
             * メモを作成・編集する
             */
            toolStripMenuItem09.Name = "ToolStripMenuItemSetMemo";
            toolStripMenuItem09.Click += ToolStripMenuItemClick!;
            contextMenuStrip.Items.Add(toolStripMenuItem09);
            /*
             * スペーサー
             */
            contextMenuStrip.Items.Add(new ToolStripSeparator());
            /*
             * 代車・代番Fax作成確認
             */
            toolStripMenuItem10.Name = "ToolStripMenuItemFaxInformation";
            toolStripMenuItem10_0.Name = "ToolStripMenuItemFaxInformationTrue";
            toolStripMenuItem10_0.Click += ToolStripMenuItemClick!;
            toolStripMenuItem10.DropDownItems.Add(toolStripMenuItem10_0);
            contextMenuStrip.Items.Add(toolStripMenuItem10);
            toolStripMenuItem10_1.Name = "ToolStripMenuItemFaxInformationFalse";
            toolStripMenuItem10_1.Click += ToolStripMenuItemClick!;
            toolStripMenuItem10.DropDownItems.Add(toolStripMenuItem10_1);
            contextMenuStrip.Items.Add(toolStripMenuItem10);
            /*
             * 代車・代番Faxを作成する
             */
            toolStripMenuItem11.Name = "ToolStripMenuItemCreateFax";
            toolStripMenuItem11.Click += ToolStripMenuItemClick!;
            contextMenuStrip.Items.Add(toolStripMenuItem11);
            /*
             * スペーサー
             */
            contextMenuStrip.Items.Add(new ToolStripSeparator());
            /*
             * 削除する
             */
            toolStripMenuItem12.Name = "ToolStripMenuItemSetDelete";
            toolStripMenuItem12.Click += ToolStripMenuItemClick!;
            contextMenuStrip.Items.Add(toolStripMenuItem12);
            /*
             * プロパティ
             */
            toolStripMenuItem13.Name = "ToolStripMenuItemSetProperty";
            toolStripMenuItem13.Click += ToolStripMenuItemClick!;
            contextMenuStrip.Items.Add(toolStripMenuItem13);
        }

        //----------------------------------------------------------------------------------
        //
        // アクセサー
        //
        //----------------------------------------------------------------------------------

        /// <summary>
        /// SetMasterを保持する
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public SetMaster? SetMaster {
            get => _setMaster;
            set => _setMaster = value;
        }
        /// <summary>
        /// 稼働フラグ
        /// true:稼働 false:休車
        /// </summary>
        /// [Browsable(false)]                                                          // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public bool OperationFlag {
            get => _operationFlag;
            set {
                _operationFlag = value;
                Refresh();
            }
        }
        /// <summary>
        /// 配車の状態を保持する
        /// true:配車あり false:配車なし
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public bool VehicleDispatchFlag {
            get => _VehicleDispatchFlag;
            set => _VehicleDispatchFlag = value;
        }
        /// <summary>
        /// 管理地コードを保持する
        /// 0:該当なし、1:足立車庫、2:三郷車庫、3:２丁目事務所、4:リサイクルセンター、5:産廃車庫
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public int? ManagedSpaceCode {
            get => _managedSpaceCode;
            set {
                _managedSpaceCode = value;
                Refresh();
            }
        }
        /// <summary>
        /// 分類コードを保持する
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public int? ClassificationCode {
            get => _classificationCode;
            set {
                _classificationCode = value;
                Refresh();
            }
        }
        /// <summary>
        /// 帰庫点呼フラグを保持する
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public bool? LastRollCallFlag {
            get => _lastRollCallFlag;
            set {
                _lastRollCallFlag = value;
                Refresh();
            }
        }
        /// <summary>
        /// 帰庫点呼日時を保持する
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public DateTime? LastRollCallYmdHms {
            get => _lastRollCallYmdHms;
            set {
                _lastRollCallYmdHms = value;
                Refresh();
            }
        }
        /// <summary>
        /// 番手コードを保持する
        /// 0:該当なし、1:早番、2:遅番
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public int? ShiftCode {
            get => _shiftCode;
            set {
                _shiftCode = value;
                Refresh();
            }
        }
        /// <summary>
        /// 待機フラグを保持する
        /// true:待機、false:待機解除
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public bool? StandByFlag {
            get => _standByFlag;
            set {
                _standByFlag = value;
                Refresh();
            }
        }
        /// <summary>
        /// 作業員付きフラグを保持する
        /// true:作業員付き、false:作業員なし
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public bool? AddWorkerFlag {
            get => _addWorkerFlag;
            set {
                _addWorkerFlag = value;
                Refresh();
            }
        }
        /// <summary>
        /// 連絡事項印フラグを保持する
        /// true:連絡事項あり、false:連絡事項なし
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public bool? ContactInformationFlag {
            get => _contactInformationFlag;
            set {
                _contactInformationFlag = value;
                Refresh();
            }
        }
        /// <summary>
        /// FAX送信フラグを保持する
        /// true:FAX送信あり、false:FAX送信なし
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public bool? FaxTransmissionFlag {
            get => _faxTransmissionFlag;
            set {
                _faxTransmissionFlag = value;
                Refresh();
            }
        }
        /// <summary>
        /// メモフラグを保持する
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public bool? SetMemoFlag {
            get => _setMemoFlag;
            set {
                _setMemoFlag = value;
                Refresh();
            }
        }
        /// <summary>
        /// メモを保持する
        /// </summary>
        [Browsable(false)]                                                              // プロパティウィンドウに表示しない
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]       // デザイナーでのシリアル化を無効にする
        public string? SetMemo {
            get => _setMemo;
            set {
                _setMemo = value;
                Refresh();
            }
        }
    }
}
