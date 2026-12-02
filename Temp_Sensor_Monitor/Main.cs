using System;
using System.Windows.Forms;

namespace Temp_Sensor_Monitor
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }
        // 
        private void OpenTemperatureMonitor(object sender, EventArgs e)
        {
            if (!ActivateChild(typeof(Temp_Time)))
            {
                ShowChild(new Temp_Time());
            }
        }

        private void OpenTemperatureLog(object sender, EventArgs e)
        {
            if (!ActivateChild(typeof(Temp_Log)))
            {
                ShowChild(new Temp_Log());
            }
        }

        private bool ActivateChild(Type screenType)
        {
            foreach (Form child in MdiChildren)
            {
                if (child.GetType() != screenType)
                {
                    continue;
                }

                if (child.WindowState == FormWindowState.Minimized)
                {
                    child.WindowState = FormWindowState.Normal;
                }

                child.Activate();
                return true;
            }

            return false;
        }

        private void ShowChild(Form screen)
        {
            screen.MdiParent = this;
            screen.Show();
        }
    }
}
