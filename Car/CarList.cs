/*
 * 2026-12-29
 */
using Vo;

namespace Car {
    public partial class CarList : Form {
        /// <summary>
        /// 
        /// </summary>
        private Form _parentForm;
        private LoginSession? _loginSession;

        public CarList(Form parentForm, LoginSession? loginSession) {
            _parentForm = parentForm;
            _loginSession = loginSession;
            /*
             * InitializeControls
             */
            InitializeComponent();
        }
    }
}
