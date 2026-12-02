using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Temp_Sensor_Monitor
{
    public partial class Temp_Time : Form
    {
        private const int MeasurementIntervalMs = 2000;
        private const int IoTimeoutMs = 5000;
        private const int MaxPlotSamples = 300;
        private const int AlertRetryIntervalMs = 30000;
        private readonly List<double> measurementTimes = new List<double>();
        private readonly List<double> temperatures = new List<double>();
        private ScottPlot.WinForms.FormsPlot PLOT_TEMPERATURE;
        private CancellationTokenSource monitoring;
        private DateTime? aboveThresholdSince;
        private bool alertAttempted;
        private long nextAlertAttemptMs;
        private Task<bool> pendingAlert;
        private static readonly HttpClient KakaoClient = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };

        public Temp_Time()
        {
            InitializeComponent();
            BTN_CONNECT.Click += BTN_CONNECT_Click;
            BTN_STOP_MONITORING.Click += BTN_STOP_MONITORING_Click;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode || PLOT_TEMPERATURE != null)
            {
                return;
            }

            PLOT_TEMPERATURE = new ScottPlot.WinForms.FormsPlot
            {
                Name = nameof(PLOT_TEMPERATURE),
                Dock = DockStyle.Fill
            };
            var plot = PLOT_TEMPERATURE.Plot;
            plot.Add.Scatter(measurementTimes, temperatures).Color = ScottPlot.Colors.Red;
            NUD_ALERT_THRESHOLD.ValueChanged += AlertThreshold_ValueChanged;
            var timeAxis = plot.Axes.DateTimeTicksBottom();
            var tickGenerator = (ScottPlot.TickGenerators.DateTimeAutomatic)timeAxis.TickGenerator;
            tickGenerator.LabelFormatter = FormatMeasurementTime;
            plot.YLabel("°C");
            plot.FigureBackground.Color = ScottPlot.Color.FromColor(System.Drawing.SystemColors.Control);

            LBL_GRAPH_PLACEHOLDER.Hide();
            PNL_TEMPERATURE_GRAPH.Controls.Add(PLOT_TEMPERATURE);
            ResetTemperaturePlot();
        }

        private void ResetTemperaturePlot()
        {
            measurementTimes.Clear();
            temperatures.Clear();
            DateTime now = DateTime.Now;
            PLOT_TEMPERATURE.Plot.Axes.SetLimits(now.AddMinutes(-1).ToOADate(), now.ToOADate(), 0, 50);
            PLOT_TEMPERATURE.Refresh();
        }

        private void AddTemperaturePoint(DateTime measuredAt, float temperature)
        {
            if (measurementTimes.Count == MaxPlotSamples)
            {
                measurementTimes.RemoveAt(0);
                temperatures.RemoveAt(0);
            }

            measurementTimes.Add(measuredAt.ToOADate());
            temperatures.Add(temperature);

            double xMax = measurementTimes[measurementTimes.Count - 1];
            double xMin = measurementTimes[0];
            // The axis needs a nonzero width when only one timestamp exists.
            if (xMin == xMax)
            {
                xMax += TimeSpan.FromMilliseconds(1).TotalDays;
            }

            double yMin = temperature;
            double yMax = temperature;
            foreach (double value in temperatures)
            {
                yMin = Math.Min(yMin, value);
                yMax = Math.Max(yMax, value);
            }

            double yPadding = Math.Max(0.5, (yMax - yMin) * 0.1);
            PLOT_TEMPERATURE.Plot.Axes.SetLimits(xMin, xMax,
                yMin - yPadding, yMax + yPadding);
            PLOT_TEMPERATURE.Refresh();
        }

        private void UpdateCurrentTemperatureColor(double temperature)
        {
            double threshold = (double)NUD_ALERT_THRESHOLD.Value;
            if (temperature >= threshold)
            {
                LBL_CURRENT_TEMPERATURE.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                LBL_CURRENT_TEMPERATURE.ForeColor = System.Drawing.Color.Green;
            }
        }

        private async void BTN_CONNECT_Click(object sender, EventArgs e)
        {
            if (monitoring != null)
            {
                return;
            }

            if (!IPAddress.TryParse(TXT_SENSOR_IP.Text.Trim(), out IPAddress address))
            {
                LBL_CONNECTION_STATUS.Text = "센서 IP를 확인해 주세요.";
                return;
            }

            if (!int.TryParse(TXT_SENSOR_PORT.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                LBL_CONNECTION_STATUS.Text = "포트는 1~65535 사이의 숫자를 입력해 주세요.";
                TXT_SENSOR_PORT.Focus();
                return;
            }

            monitoring = new CancellationTokenSource();
            CancellationToken token = monitoring.Token;
            SetMonitoringControls(true);
            ResetTemperaturePlot();
            LBL_CURRENT_TEMPERATURE.Text = "-- ℃";
            LBL_CURRENT_TEMPERATURE.ResetForeColor();
            LBL_LAST_MEASURED_AT.Text = "마지막 측정 시각  —";

            try
            {
                using (var client = new TcpClient(address.AddressFamily))
                {
                    LBL_CONNECTION_STATUS.Text = "연결 중";
                    await WaitForSensorAsync(client, client.ConnectAsync(address, port), token);

                    using (NetworkStream stream = client.GetStream())
                    {
                        await WatchTempAsync(client, stream, token);
                        if (!IsDisposed && !Disposing)
                        {
                            LBL_CONNECTION_STATUS.Text = "측정 중지";
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is IOException || ex is SocketException ||
                                       ex is ObjectDisposedException || ex is OperationCanceledException ||
                                       ex is TimeoutException || ex is InvalidDataException)
            {
                if (!IsDisposed && !Disposing)
                {
                    if (token.IsCancellationRequested)
                    {
                        LBL_CONNECTION_STATUS.Text = "측정 중지";
                    }
                    else
                    {
                        LBL_CONNECTION_STATUS.Text = "센서 오류";
                        MessageBox.Show(this, ex.Message, "온도 측정", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            finally
            {
                monitoring.Cancel();
                monitoring.Dispose();
                monitoring = null;
                if (!IsDisposed && !Disposing)
                {
                    SetMonitoringControls(false);
                }
            }
        }

        private async Task WatchTempAsync(TcpClient client, NetworkStream stream, CancellationToken token)
        {
            Task<bool> pendingSave = null;
            aboveThresholdSince = null;
            alertAttempted = false;
            nextAlertAttemptMs = 0;
            pendingAlert = Task.FromResult(false);
            try
            {
                ushort transactionId = 0;
                var measurementClock = Stopwatch.StartNew();
                bool saveFailed = false;
                while (!token.IsCancellationRequested)
                {
                    long readStartedAtMs = measurementClock.ElapsedMilliseconds;
                    float temperature = await RequestTemperatureAsync(client, stream, transactionId, token);

                    if (IsDisposed || Disposing)
                    {
                        return;
                    }

                    DateTime measuredAt = DateTime.Now;
                    UpdateTemperatureDisplay(measuredAt, temperature);

                    if (pendingSave != null && pendingSave.IsCompleted)
                    {
                        bool saved = await pendingSave;
                        saveFailed = !saved;
                        pendingSave = null;
                    }

                    if (pendingSave == null)
                    {
                        pendingSave = TrySaveMeasurementAsync(measuredAt, temperature, token);
                    }

                    if (saveFailed)
                    {
                        LBL_CONNECTION_STATUS.Text = "측정 중 · DB 저장 실패";
                    }
                    else
                    {
                        LBL_CONNECTION_STATUS.Text = "측정 중";
                    }

                    await CheckTemperatureAlertAsync(
                        measuredAt, temperature, measurementClock.ElapsedMilliseconds, token);

                    transactionId = unchecked((ushort)(transactionId + 1));
                    long remainingMs = MeasurementIntervalMs -
                        (measurementClock.ElapsedMilliseconds - readStartedAtMs);
                    if (remainingMs > 0)
                    {
                        await Task.Delay((int)remainingMs, token);
                    }
                }
            }
            finally
            {
                if (pendingSave != null)
                {
                    await pendingSave;
                }

                await pendingAlert;
            }
        }

        private void UpdateTemperatureDisplay(DateTime measuredAt, float temperature)
        {
            LBL_CURRENT_TEMPERATURE.Text = $"{temperature:F1} ℃";
            LBL_LAST_MEASURED_AT.Text = $"마지막 측정 시각  {measuredAt:HH:mm:ss}";
            AddTemperaturePoint(measuredAt, temperature);
            UpdateCurrentTemperatureColor(temperature);
        }

        private async Task CheckTemperatureAlertAsync(
            DateTime measuredAt, float temperature, long elapsedMs, CancellationToken token)
        {
            double threshold = (double)NUD_ALERT_THRESHOLD.Value;
            if (!CHK_ENABLE_KAKAO_ALERT.Checked || temperature < threshold)
            {
                aboveThresholdSince = null;
                alertAttempted = false;
                return;
            }

            if (!aboveThresholdSince.HasValue)
            {
                aboveThresholdSince = DateTime.UtcNow;
            }

            double highTemperatureSeconds = (DateTime.UtcNow - aboveThresholdSince.Value).TotalSeconds;
            double requiredSeconds = (double)NUD_ALERT_DURATION_SECONDS.Value;
            if (highTemperatureSeconds < requiredSeconds || !pendingAlert.IsCompleted)
            {
                return;
            }

            if (alertAttempted)
            {
                bool alertSucceeded = await pendingAlert;
                if (alertSucceeded || elapsedMs < nextAlertAttemptMs)
                {
                    return;
                }
            }

            alertAttempted = true;
            nextAlertAttemptMs = elapsedMs + AlertRetryIntervalMs;
            pendingAlert = SendKakaoAlertAsync(measuredAt, temperature, token);
        }

        private void BTN_STOP_MONITORING_Click(object sender, EventArgs e)
        {
            monitoring?.Cancel();
        }

        private void AlertThreshold_ValueChanged(object sender, EventArgs e)
        {
            aboveThresholdSince = null;
            alertAttempted = false;
            nextAlertAttemptMs = 0;

            if (temperatures.Count > 0)
            {
                UpdateCurrentTemperatureColor(temperatures[temperatures.Count - 1]);
            }
        }

        private static string FormatMeasurementTime(DateTime time)
        {
            return time.ToString("HH:mm:ss");
        }

        private static async Task<bool> TrySaveMeasurementAsync(
            DateTime measuredAt, float temperature, CancellationToken token)
        {
            try
            {
                await MonitorDatabase.SaveAsync(measuredAt.ToUniversalTime(), temperature, token);
                return true;
            }
            catch (System.Data.SqlClient.SqlException)
            {
                return false;
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                return false;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!e.Cancel)
            {
                monitoring?.Cancel();
            }
        }

        private static string ReadKakaoSetting(string name)
        {
            string userValue = Environment.GetEnvironmentVariable(name, EnvironmentVariableTarget.User);
            if (!string.IsNullOrWhiteSpace(userValue))
            {
                return userValue.Trim();
            }

            return Environment.GetEnvironmentVariable(name)?.Trim();
        }

        private async Task<bool> SendKakaoAlertAsync(DateTime measuredAt, float temperature, CancellationToken token)
        {
            string accessToken = ReadKakaoSetting("KAKAO_ACCESS_TOKEN");
            string productLink = ReadKakaoSetting("KAKAO_PRODUCT_LINK");
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                LBL_ALERT_STATUS.Text = "카카오 액세스 토큰 설정 필요";
                return false;
            }

            if (!Uri.TryCreate(productLink, UriKind.Absolute, out Uri link) ||
                link.Scheme != Uri.UriSchemeHttps)
            {
                LBL_ALERT_STATUS.Text = "카카오 제품 링크 HTTPS 주소 확인 필요";
                return false;
            }

            LBL_ALERT_STATUS.Text = "전송 중";
            try
            {
                var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                string template = serializer.Serialize(new
                {
                    object_type = "text",
                    text = $"[온도 센서] 고온 감지\n측정 온도: {temperature:F1} ℃\n측정 시각: {measuredAt:yyyy-MM-dd HH:mm:ss}",
                    link = new { web_url = link.AbsoluteUri, mobile_web_url = link.AbsoluteUri }
                });

                using (var request = new HttpRequestMessage(HttpMethod.Post,
                    "https://kapi.kakao.com/v2/api/talk/memo/default/send"))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                    request.Content = new FormUrlEncodedContent(new Dictionary<string, string>
                    {
                        { "template_object", template }
                    });
                    using (HttpResponseMessage response = await KakaoClient.SendAsync(request, token))
                    {
                        if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                        {
                            if (response.IsSuccessStatusCode)
                            {
                                LBL_ALERT_STATUS.Text = $"전송 완료 {DateTime.Now:HH:mm:ss}";
                            }
                            else
                            {
                                LBL_ALERT_STATUS.Text = $"전송 실패 (HTTP {(int)response.StatusCode})";
                            }
                        }
                        return response.IsSuccessStatusCode;
                    }
                }
            }
            catch (Exception ex) when (ex is HttpRequestException ||
                                       ex is OperationCanceledException || ex is FormatException)
            {
                if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                {
                    LBL_ALERT_STATUS.Text = "카카오톡 전송 실패";
                }

                return false;
            }
        }

        private void SetMonitoringControls(bool active)
        {
            BTN_CONNECT.Enabled = !active;
            BTN_STOP_MONITORING.Enabled = active;
            TXT_SENSOR_IP.Enabled = !active;
            TXT_SENSOR_PORT.Enabled = !active;
        }

        private static async Task WaitForSensorAsync(TcpClient client, Task operation, CancellationToken token)
        {
            using (var deadline = CancellationTokenSource.CreateLinkedTokenSource(token))
            {
                deadline.CancelAfter(IoTimeoutMs);
                using (deadline.Token.Register(client.Close))
                {
                    try
                    {
                        await operation;
                        deadline.Token.ThrowIfCancellationRequested();
                    }
                    catch (Exception ex) when (deadline.IsCancellationRequested &&
                                               (ex is IOException || ex is SocketException ||
                                                ex is ObjectDisposedException || ex is OperationCanceledException))
                    {
                        token.ThrowIfCancellationRequested();
                        throw new TimeoutException("센서가 5초 안에 응답하지 않았습니다.", ex);
                    }
                }
            }
        }

        private static async Task<float> RequestTemperatureAsync(
            TcpClient client, NetworkStream stream, ushort transactionId, CancellationToken token)
        {
            byte[] request =
            {
                (byte)(transactionId >> 8), (byte)transactionId,
                0, 0, 0, 6, 1, 4, 0, 0x30, 0, 2
            };
            await WaitForSensorAsync(client, stream.WriteAsync(request, 0, request.Length, token), token);
            Task<float> response = ReadTemperatureAsync(stream, transactionId, token);
            await WaitForSensorAsync(client, response, token);
            return await response;
        }

        private static async Task<float> ReadTemperatureAsync(Stream stream, ushort transactionId, CancellationToken token)
        {
            var header = new byte[7];
            await ReadExactlyAsync(stream, header, token);
            int responseId = (header[0] << 8) | header[1];
            int protocolId = (header[2] << 8) | header[3];
            int length = (header[4] << 8) | header[5];
            int unitId = header[6];
            bool validLength = length == 7 || length == 3;

            if (responseId != transactionId || protocolId != 0 || unitId != 1 || !validLength)
            {
                throw new InvalidDataException("Modbus 응답 헤더가 요청과 일치하지 않습니다.");
            }

            var body = new byte[length - 1];
            await ReadExactlyAsync(stream, body, token);
            if (body.Length == 2 && body[0] == 0x84)
            {
                throw new InvalidDataException($"센서가 Modbus 예외 코드 0x{body[1]:X2}를 반환했습니다.");
            }

            if (body.Length != 6 || body[0] != 4 || body[1] != 4)
            {
                throw new InvalidDataException("온도 응답의 기능 코드 또는 데이터 길이가 올바르지 않습니다.");
            }

            return ParseTemperature(body);
        }

        private static float ParseTemperature(byte[] body)
        {
            byte[] data = new byte[4];
            Array.Copy(body, 2, data, 0, data.Length);
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(data);
            }

            float temperature = BitConverter.ToSingle(data, 0);
            if (float.IsNaN(temperature) || float.IsInfinity(temperature))
            {
                throw new InvalidDataException("센서가 유효한 온도를 반환하지 않았습니다.");
            }

            return temperature;
        }

        private static async Task ReadExactlyAsync(Stream stream, byte[] buffer, CancellationToken token)
        {
            int offset = 0;
            while (offset < buffer.Length)
            {
                int received = await stream.ReadAsync(buffer, offset, buffer.Length - offset, token);
                if (received == 0)
                {
                    throw new EndOfStreamException("응답을 받는 중 센서 연결이 끊겼습니다.");
                }

                offset += received;
            }
        }
    }
}
