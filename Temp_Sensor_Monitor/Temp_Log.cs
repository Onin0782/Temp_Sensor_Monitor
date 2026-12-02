using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Temp_Sensor_Monitor
{
    public partial class Temp_Log : Form
    {
        public Temp_Log()
        {
            InitializeComponent();
            DTP_FROM.Value = DateTime.Today;
            DTP_TO.Value = DateTime.Now;
            NUD_FILTER_TEMPERATURE.Enabled = CHK_USE_TEMPERATURE_FILTER.Checked;
            CHK_USE_TEMPERATURE_FILTER.CheckedChanged += TemperatureFilter_CheckedChanged;
            BTN_SEARCH_HISTORY.Click += BTN_SEARCH_HISTORY_Click;
        }

        private void TemperatureFilter_CheckedChanged(object sender, EventArgs e)
        {
            NUD_FILTER_TEMPERATURE.Enabled = CHK_USE_TEMPERATURE_FILTER.Checked;
        }

        private async void BTN_SEARCH_HISTORY_Click(object sender, EventArgs e)
        {
            DateTime from = StartOfMinute(DTP_FROM.Value);
            DateTime to = StartOfMinute(DTP_TO.Value);
            if (to < from)
            {
                MessageBox.Show(this, "종료 시각은 시작 시각보다 빠를 수 없습니다.");
                return;
            }

            BTN_SEARCH_HISTORY.Enabled = false;
            DGV_TEMPERATURE_HISTORY.Rows.Clear();
            LBL_HISTORY_RESULT_COUNT.Text = "조회 중";
            try
            {
                List<object[]> rows = await LoadHistoryAsync(from, to);
                if (IsDisposed)
                {
                    return;
                }

                ShowHistory(rows);
            }
            catch (SqlException)
            {
                if (!IsDisposed)
                {
                    LBL_HISTORY_RESULT_COUNT.Text = "조회 실패. SQL Server 연결을 확인해 주세요.";
                }
            }
            finally
            {
                if (!IsDisposed)
                {
                    BTN_SEARCH_HISTORY.Enabled = true;
                }
            }
        }

        private async Task<List<object[]>> LoadHistoryAsync(DateTime from, DateTime to)
        {
            var rows = new List<object[]>();
            using (var connection = MonitorDatabase.Connect())
            using (var command = new SqlCommand(
                @"SELECT TOP (5001) MeasuredAtUtc, TemperatureC
                  FROM dbo.TemperatureLog
                  WHERE MeasuredAtUtc >= @from AND MeasuredAtUtc < @to
                    AND (@minimum IS NULL OR TemperatureC >= @minimum)
                  ORDER BY MeasuredAtUtc DESC, TemperatureLogId DESC;", connection))
            {
                command.Parameters.Add("@from", SqlDbType.DateTime2).Value = from.ToUniversalTime();
                command.Parameters.Add("@to", SqlDbType.DateTime2).Value = to.AddMinutes(1).ToUniversalTime();
                var minimumParameter = command.Parameters.Add("@minimum", SqlDbType.Real);
                if (CHK_USE_TEMPERATURE_FILTER.Checked)
                {
                    minimumParameter.Value = (float)NUD_FILTER_TEMPERATURE.Value;
                }
                else
                {
                    minimumParameter.Value = DBNull.Value;
                }

                await connection.OpenAsync();
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        DateTime measuredAtUtc = DateTime.SpecifyKind(reader.GetDateTime(0), DateTimeKind.Utc);
                        string measuredAt = measuredAtUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                        string temperature = reader.GetFloat(1).ToString("F1");
                        rows.Add(new object[] { measuredAt, temperature });
                    }
                }
            }
            return rows;
        }

        private void ShowHistory(List<object[]> rows)
        {
            bool hasMore = rows.Count > 5000;
            if (hasMore)
            {
                rows.RemoveAt(5000);
            }

            foreach (object[] row in rows)
            {
                DGV_TEMPERATURE_HISTORY.Rows.Add(row);
            }

            if (hasMore)
            {
                LBL_HISTORY_RESULT_COUNT.Text = "최근 5,000건 표시. 기간을 좁혀 다시 조회하세요.";
            }
            else
            {
                LBL_HISTORY_RESULT_COUNT.Text = $"조회 결과 {rows.Count:N0}건";
            }
        }

        private static DateTime StartOfMinute(DateTime time)
        {
            return new DateTime(time.Year, time.Month, time.Day, time.Hour, time.Minute, 0, DateTimeKind.Local);
        }
    }
}
