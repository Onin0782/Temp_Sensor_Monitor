using System;
using System.Threading;
using System.Windows.Forms;

namespace Temp_Sensor_Monitor
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var instance = new Mutex(true, @"Local\Temp_Sensor_Monitor", out bool firstInstance))
            {
                if (!firstInstance)
                {
                    MessageBox.Show("온도 센서 모니터가 이미 실행 중입니다.");
                    return;
                }

                Application.Run(new Main());
            }
        }
    }
}
