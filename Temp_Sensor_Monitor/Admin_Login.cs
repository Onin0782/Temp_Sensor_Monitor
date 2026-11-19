using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Temp_Sensor_Monitor
{
    public partial class Admin_Login : Form
    {
        private readonly AdminAccounts accounts;
        internal XElement CurrentAdmin { get; private set; }

        public Admin_Login()
        {
            InitializeComponent();
        }

        internal Admin_Login(AdminAccounts accounts) : this()
        {
            this.accounts = accounts;
            BTN_LOGIN.Click += BTN_LOGIN_Click;
        }

        private void BTN_LOGIN_Click(object sender, EventArgs e)
        {
            try
            {
                CurrentAdmin = accounts.Authenticate(TXT_ADMIN_CODE.Text);
                if (CurrentAdmin == null)
                {
                    LBL_LOGIN_ERROR.Text = "인증번호를 확인해 주세요.";
                    TXT_ADMIN_CODE.SelectAll();
                    TXT_ADMIN_CODE.Focus();
                    return;
                }

                DialogResult = DialogResult.OK;
            }
            catch (Exception)
            {
                LBL_LOGIN_ERROR.Text = "관리자 정보를 읽을 수 없습니다.";
            }
        }
    }
}
