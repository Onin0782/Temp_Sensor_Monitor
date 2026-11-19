using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Temp_Sensor_Monitor
{
    public partial class Admin_Setting : Form
    {
        private readonly AdminAccounts accounts;
        private readonly XElement currentAdmin;

        public Admin_Setting()
        {
            InitializeComponent();
        }

        internal Admin_Setting(AdminAccounts accounts, XElement currentAdmin) : this()
        {
            this.accounts = accounts;
            this.currentAdmin = currentAdmin;
            if (currentAdmin == null)
            {
                Text = "최초 관리자 등록";
                TAB_ADMIN_SETTINGS.TabPages.Remove(TAB_MY_PAGE);
                AcceptButton = BTN_REGISTER_ADMIN;
            }
            else
            {
                LBL_MY_NAME.Text = (string)currentAdmin.Attribute("name");
                LBL_MY_REGISTERED_AT.Text = ((DateTime)currentAdmin.Attribute("registeredAt"))
                    .ToLocalTime().ToString("yyyy-MM-dd HH:mm");
                BTN_REISSUE_MY_CODE.Click += BTN_REISSUE_MY_CODE_Click;
            }

            BTN_REGISTER_ADMIN.Click += BTN_REGISTER_ADMIN_Click;
            BTN_COPY_ADMIN_CODE.Click += BTN_COPY_ADMIN_CODE_Click;
        }

        private void BTN_REGISTER_ADMIN_Click(object sender, EventArgs e)
        {
            string name = TXT_NEW_ADMIN_NAME.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show(this, "관리자 이름을 입력해 주세요.", Text);
                TXT_NEW_ADMIN_NAME.Focus();
                return;
            }

            IssueCode(() => accounts.Register(name, currentAdmin == null));
            if (currentAdmin == null && BTN_COPY_ADMIN_CODE.Enabled)
                BTN_REGISTER_ADMIN.Enabled = false;
        }

        private void BTN_REISSUE_MY_CODE_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "재발급하면 기존 인증번호를 사용할 수 없습니다. 계속할까요?",
                Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            IssueCode(() => accounts.Reissue(currentAdmin));
        }

        private void IssueCode(Func<string> issue)
        {
            try
            {
                TXT_ISSUED_ADMIN_CODE.Text = issue();
                BTN_COPY_ADMIN_CODE.Enabled = true;
                TAB_ADMIN_SETTINGS.SelectedTab = TAB_ADMIN_REGISTER;
                TXT_ISSUED_ADMIN_CODE.Focus();
                TXT_ISSUED_ADMIN_CODE.SelectAll();
                MessageBox.Show(this, "이 화면을 닫기 전에 발급된 인증번호를 복사해 보관하세요.", Text);
            }
            catch (Exception)
            {
                MessageBox.Show(this, "인증번호를 발급하지 못했습니다. 관리자 저장 파일을 확인해 주세요.", Text);
            }
        }

        private void BTN_COPY_ADMIN_CODE_Click(object sender, EventArgs e)
        {
            try
            {
                Clipboard.SetText(TXT_ISSUED_ADMIN_CODE.Text);
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                MessageBox.Show(this, "클립보드를 사용할 수 없습니다. 인증번호를 선택해 직접 복사해 주세요.", Text);
            }
        }
    }
}
