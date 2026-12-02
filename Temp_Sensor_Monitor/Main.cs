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
        // 온도 모니터링
        private void OpenTemperatureMonitor(object sender, EventArgs e)
        {
            Temp_Time temperatureWindow = new Temp_Time();
            temperatureWindow.MdiParent = this;
            temperatureWindow.Show();
        }

        // 온도 로그
        private void OpenTemperatureLog(object sender, EventArgs e)
        {
            Temp_Log logWindow = new Temp_Log();
            logWindow.MdiParent = this;
            logWindow.Show();
        }
    }
}
