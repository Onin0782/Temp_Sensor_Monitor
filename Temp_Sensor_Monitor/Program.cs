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

                var accounts = new AdminAccounts();
                try
                {
                    accounts.ImportLegacyAccounts();
                    if (accounts.IsEmpty)
                    {
                        using (var setup = new Admin_Setting(accounts, null))
                            setup.ShowDialog();

                        if (accounts.IsEmpty)
                            return;
                    }

                    using (var login = new Admin_Login(accounts))
                    {
                        if (login.ShowDialog() == DialogResult.OK)
                            Application.Run(new Main(accounts, login.CurrentAdmin));
                    }
                }
                catch (System.Data.SqlClient.SqlException)
                {
                    MessageBox.Show("관리자 DB에 연결할 수 없습니다. SQL Server와 관리자 테이블을 확인해 주세요.");
                }
                catch (FormatException)
                {
                    MessageBox.Show("기존 관리자 정보 형식이 올바르지 않습니다.");
                }
                catch (System.IO.IOException)
                {
                    MessageBox.Show("관리자 저장 파일을 읽을 수 없습니다.");
                }
                catch (System.UnauthorizedAccessException)
                {
                    MessageBox.Show("관리자 저장 파일에 접근할 수 없습니다.");
                }
                catch (System.Xml.XmlException)
                {
                    MessageBox.Show("관리자 저장 파일의 형식이 올바르지 않습니다.");
                }
            }
        }
    }
}
