/*
 * 2026-12-11
 */
namespace Common {
    //----------------------------------------------------------------------------------
    //
    // インナークラス
    // BoardからDragDropの情報を渡すためのカスタムイベント
    //
    //----------------------------------------------------------------------------------
    public class CustumDragDropEventArgs : EventArgs {
        /// <summary>
        /// コンストラクター
        /// </summary>
        /// <param name="sourceControl">Drag元のControl</param>
        /// <param name="targetControl">Drop先のControl</param>
        /// <param name="dragControl">DragされたControl</param>
        /// <param name="cellPoint">SetControlへのDrop処理で必要なCell座標</param>
        public CustumDragDropEventArgs(Control sourceControl, Control targetControl, Control dragControl, Point? cellPoint) {
            SourceControl = sourceControl;
            TargetControl = targetControl;
            DragControl = dragControl;
            CellPoint = cellPoint;
        }
        /// <summary>
        /// Drag元のParentControl
        /// </summary>
        public Control SourceControl {
            get;
        }
        /// <summary>
        /// Drop先のParentControl
        /// </summary>
        public Control TargetControl {
            get;
        }
        /// <summary>
        /// DragされたControl
        /// </summary>
        public Control DragControl {
            get;
        }
        /// <summary>
        /// SetControlへのDrop処理で必要なCell座標
        /// </summary>
        public Point? CellPoint {
            get;
        }
    }
}
