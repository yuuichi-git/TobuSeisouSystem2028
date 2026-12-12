/*
 * 2026-12-12
 */
namespace Common {
    public static class Constants {
        /// <summary>
        /// Boardに配置できる最大Column数
        /// </summary>
        public const int BoardColumnNumber = 40;
        /// <summary>
        /// Boardに配置できる最大Row数
        /// </summary>
        public const int BoardRowNumber = 4;

        /// <summary>
        /// SetControlの最小番号
        /// </summary>
        public const int MinCellNumber = 0;
        /// <summary>
        /// SetControlの最大番号
        /// </summary>
        public const int MaxCellNumber = 159;
        /// <summary>
        /// SetControlの最大個数
        /// </summary>
        public const int CellCount = MaxCellNumber - MinCellNumber + 1;
        
        /// <summary>
        /// SetControlのDummyセルの高さ
        /// </summary>
        public const int CellDummyHeight = 20;
        /// <summary>
        /// SetControlのセルの高さ
        /// </summary>
        public const int CellWidth = 74;
        /// <summary>
        /// SetControlの幅
        /// </summary>
        public const int CellHeight = 118;
        
        /// <summary>
        /// Labelの高さ
        /// </summary>
        public const int LabelWidth = 72;
        /// <summary>
        /// Labelの幅
        /// </summary>
        public const int LabelHeight = 116;
    }
}
