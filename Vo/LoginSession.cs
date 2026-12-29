/*
 * 2026-12-29
 */
using Entity;

namespace Vo {
    /// <summary>
    /// ログインセッション
    /// </summary>
    public class LoginSession {
        public string Id {
            get;
        }
        public string UserId {
            get;
        }
        public string DisplayName {
            get;
        }
        public int RoleCode {
            get;
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="loginUser"></param>
        public LoginSession(LoginUser loginUser) {
            ArgumentNullException.ThrowIfNull(loginUser);

            Id = loginUser.Id;
            UserId = loginUser.UserId;
            DisplayName = loginUser.DisplayName;
            RoleCode = loginUser.RoleCode;
        }
    }
}
