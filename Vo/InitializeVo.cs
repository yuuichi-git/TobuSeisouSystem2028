/*
 * 2026-10-15
 * ログイン情報を保持するためのVOクラス
 */
namespace Vo {
    public static class InitializeVo {
        /// <summary>
        /// 管理対象スペースの識別コードを取得または設定します。
        /// </summary>
        public static int ManagedSpaceCode {
            get; set;
        }
        /// <summary>
        /// モニター情報を取得または設定します。
        /// </summary>
        public static Screen? Screen {
            get; set;
        }
    }
}
