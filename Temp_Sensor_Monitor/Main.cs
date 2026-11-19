using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Temp_Sensor_Monitor
{
    public partial class Main : Form
    {
        private readonly AdminAccounts accounts;
        private readonly XElement currentAdmin;

        internal Main(AdminAccounts accounts, XElement currentAdmin) : this()
        {
            this.accounts = accounts;
            this.currentAdmin = currentAdmin;
        }

        public Main()
        {
            InitializeComponent();
        }

        private void OpenTemperatureMonitor(object sender, EventArgs e)
        {
            OpenChild(() => new Temp_Time());
        }

        private void OpenTemperatureLog(object sender, EventArgs e)
        {
            OpenChild(() => new Temp_Log());
        }

        private void OpenAdminSettings(object sender, EventArgs e)
        {
            OpenChild(() => new Admin_Setting(accounts, currentAdmin));
        }

        private void OpenChild<T>(Func<T> createScreen) where T : Form
        {
            foreach (Form child in MdiChildren)
            {
                if (child is T)
                {
                    if (child.WindowState == FormWindowState.Minimized)
                    {
                        child.WindowState = FormWindowState.Normal;
                    }

                    child.Activate();
                    return;
                }
            }

            var screen = createScreen();
            screen.MdiParent = this;
            screen.Show();
        }
    }
}
