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
        // 온도 측정 요청 간격: 2초
        private const int MeasurementIntervalMs = 2000;
        // 센서 연결·송신·수신 작업의 제한 시간: 각각 5초
        private const int IoTimeoutMs = 5000;
        // 그래프에 유지할 최대 측정값 개수
        private const int MaxPlotSamples = 300;
        // 알림 전송 실패 후 다음 시도까지 기다릴 시간: 30초
        private const int AlertRetryIntervalMs = 30000;
        // 그래프의 X축에 사용할 측정 시각 목록
        private readonly List<double> measurementTimes = new List<double>();
        // 측정 시각과 같은 순서로 저장하는 온도 목록
        private readonly List<double> temperatures = new List<double>();
        // 온도 그래프를 표시할 컨트롤
        private ScottPlot.WinForms.FormsPlot PLOT_TEMPERATURE;
        // 측정 작업에 중지 요청을 전달할 객체. 측정하지 않을 때는 null
        private CancellationTokenSource monitoring;
        // 기준 온도 이상이 처음 감지된 UTC 시각. 아직 없으면 null
        private DateTime? aboveThresholdSince;
        // 현재 고온 상태에서 알림 전송을 시도했는지 여부
        private bool alertAttempted;
        // 측정 시작 후 경과 시간을 기준으로 한 다음 알림 재시도 시점
        private long nextAlertAttemptMs;
        // 최근 알림 전송 작업. 결과는 성공 true, 실패 false
        private Task<bool> pendingAlert;
        // 카카오 API 요청에 재사용하는 HTTP 클라이언트. 요청 제한 시간은 5초
        private static readonly HttpClient KakaoClient = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };

        // 실시간 온도 측정 창을 만들 때 실행
        public Temp_Time()
        {
            // 디자이너에 설정된 화면 구성
            InitializeComponent();
            // 연결 버튼에 측정 시작 함수 연결
            BTN_CONNECT.Click += BTN_CONNECT_Click;
            // 중지 버튼에 측정 취소 함수 연결
            BTN_STOP_MONITORING.Click += BTN_STOP_MONITORING_Click;
        }

        // 창을 처음 불러올 때 그래프 준비
        protected override void OnLoad(EventArgs e)
        {
            // 부모 Form의 기본 로드 처리 실행
            base.OnLoad(e);
            // 디자이너이거나 그래프가 이미 만들어졌으면 중복 생성 방지
            if (DesignMode || PLOT_TEMPERATURE != null)
            {
                return;
            }

            // 화면에 추가할 그래프 컨트롤 생성
            PLOT_TEMPERATURE = new ScottPlot.WinForms.FormsPlot
            {
                // 컨트롤 이름을 필드 이름과 같게 설정
                Name = nameof(PLOT_TEMPERATURE),
                // 부모 패널의 남은 공간을 채우도록 배치
                Dock = DockStyle.Fill
            };
            // 그래프의 데이터와 축을 설정할 Plot 객체
            var plot = PLOT_TEMPERATURE.Plot;
            // 측정 시각·온도 목록으로 빨간색 그래프 추가
            plot.Add.Scatter(measurementTimes, temperatures).Color = ScottPlot.Colors.Red;
            // 기준 온도 변경 시 실행할 함수 연결
            NUD_ALERT_THRESHOLD.ValueChanged += AlertThreshold_ValueChanged;
            // 아래쪽 X축을 날짜·시간 축으로 설정
            var timeAxis = plot.Axes.DateTimeTicksBottom();
            // 날짜·시간 눈금을 만드는 객체 가져오기
            var tickGenerator = (ScottPlot.TickGenerators.DateTimeAutomatic)timeAxis.TickGenerator;
            // 시간축 눈금의 표시 형식을 정하는 함수 연결
            tickGenerator.LabelFormatter = FormatMeasurementTime;
            // Y축의 온도 단위 표시
            plot.YLabel("°C");
            // 그래프 바깥 배경색을 기본 화면 색상과 맞춤
            plot.FigureBackground.Color = ScottPlot.Color.FromColor(System.Drawing.SystemColors.Control);

            // 그래프 자리의 임시 안내 문구 숨김
            LBL_GRAPH_PLACEHOLDER.Hide();
            // 그래프를 화면의 패널에 추가
            PNL_TEMPERATURE_GRAPH.Controls.Add(PLOT_TEMPERATURE);
            // 측정을 시작하기 전 그래프 초기화
            ResetTemperaturePlot();
        }

        // 기존 그래프 데이터를 지우고 초기 축 범위 설정
        private void ResetTemperaturePlot()
        {
            // 기존 측정 시각 목록 비우기
            measurementTimes.Clear();
            // 기존 온도 목록 비우기
            temperatures.Clear();
            DateTime now = DateTime.Now;
            // 초기 X축은 최근 1분, Y축은 0~50도로 설정. ToOADate는 시각을 그래프용 숫자로 변환
            PLOT_TEMPERATURE.Plot.Axes.SetLimits(now.AddMinutes(-1).ToOADate(), now.ToOADate(), 0, 50);
            // 변경한 그래프를 다시 그리기
            PLOT_TEMPERATURE.Refresh();
        }

        // 새 측정값을 그래프에 추가하고 축 범위 조정
        private void AddTemperaturePoint(DateTime measuredAt, float temperature)
        {
            // 최대 개수에 도달했으면 가장 오래된 측정값부터 제거
            if (measurementTimes.Count == MaxPlotSamples)
            {
                // 가장 오래된 시각 제거
                measurementTimes.RemoveAt(0);
                // 같은 위치의 온도도 함께 제거
                temperatures.RemoveAt(0);
            }

            // 새 시각을 그래프용 숫자로 바꿔 추가
            measurementTimes.Add(measuredAt.ToOADate());
            // 새 온도 추가
            temperatures.Add(temperature);

            // 가장 최근 측정 시각을 X축 최댓값으로 사용
            double xMax = measurementTimes[measurementTimes.Count - 1];
            // 가장 오래된 측정 시각을 X축 최솟값으로 사용
            double xMin = measurementTimes[0];
            // The axis needs a nonzero width when only one timestamp exists.
            // 측정값이 하나뿐이면 X축 너비가 0이 되지 않게 보정
            if (xMin == xMax)
            {
                // 날짜 숫자의 단위가 일이므로 1밀리초를 일 단위로 바꿔 더함
                xMax += TimeSpan.FromMilliseconds(1).TotalDays;
            }

            // 현재 온도를 시작값으로 두고 전체 온도 범위 계산
            double yMin = temperature;
            double yMax = temperature;
            // 저장된 모든 온도를 확인
            foreach (double value in temperatures)
            {
                // 지금까지 확인한 가장 낮은 온도
                yMin = Math.Min(yMin, value);
                // 지금까지 확인한 가장 높은 온도
                yMax = Math.Max(yMax, value);
            }

            // Y축 위아래에 온도 범위의 10%, 최소 0.5도만큼 여백 확보
            double yPadding = Math.Max(0.5, (yMax - yMin) * 0.1);
            // 계산한 시각·온도 범위로 그래프 축 조정
            PLOT_TEMPERATURE.Plot.Axes.SetLimits(xMin, xMax,
                yMin - yPadding, yMax + yPadding);
            // 변경한 그래프를 다시 그리기
            PLOT_TEMPERATURE.Refresh();
        }

        // 기준 온도 이상이면 빨간색, 미만이면 초록색으로 표시
        private void UpdateCurrentTemperatureColor(double temperature)
        {
            // 화면에서 설정한 기준 온도 가져오기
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

        // 입력값 확인 후 센서에 연결하고 반복 측정 시작
        private async void BTN_CONNECT_Click(object sender, EventArgs e)
        {
            // 이미 연결 또는 측정 중이면 중복 실행 중단
            if (monitoring != null)
            {
                return;
            }

            // 입력 문자열을 IP 주소로 변환할 수 있는지 확인
            if (!IPAddress.TryParse(TXT_SENSOR_IP.Text.Trim(), out IPAddress address))
            {
                LBL_CONNECTION_STATUS.Text = "센서 IP를 확인해 주세요.";
                return;
            }

            // 포트가 정수이며 사용 가능한 1~65535 범위인지 확인
            if (!int.TryParse(TXT_SENSOR_PORT.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                LBL_CONNECTION_STATUS.Text = "포트는 1~65535 사이의 숫자를 입력해 주세요.";
                TXT_SENSOR_PORT.Focus();
                return;
            }

            // 이번 측정에 사용할 중지 요청 객체 생성
            monitoring = new CancellationTokenSource();
            // 비동기 작업들이 확인할 취소 토큰 가져오기
            CancellationToken token = monitoring.Token;
            try
            {
                // 측정 중에는 연결 정보 수정과 재연결 버튼 사용 방지
                SetMonitoringControls(true);
                // 측정을 시작하기 전 그래프 초기화
                ResetTemperaturePlot();
                // 이전 측정값을 지우고 초기 표시로 변경
                LBL_CURRENT_TEMPERATURE.Text = "-- ℃";
                // 온도 표시 색상을 기본값으로 복원
                LBL_CURRENT_TEMPERATURE.ResetForeColor();
                // 마지막 측정 시각 표시 초기화
                LBL_LAST_MEASURED_AT.Text = "마지막 측정 시각  —";

                // IP 주소 종류에 맞는 TCP 클라이언트 생성. 블록 종료 시 연결 자원 정리
                using (var client = new TcpClient(address.AddressFamily))
                {
                    LBL_CONNECTION_STATUS.Text = "연결 중";
                    // 센서에 비동기로 연결. 시간 초과와 중지 요청도 함께 처리
                    await WaitForSensorAsync(client, client.ConnectAsync(address, port), token);

                    // 연결된 센서와 바이트 데이터를 주고받을 스트림 가져오기
                    using (NetworkStream stream = client.GetStream())
                    {
                        // 중지되거나 오류가 발생할 때까지 온도 측정 반복
                        await WatchTempAsync(client, stream, token);
                        // 창이 닫히거나 해제되는 중이 아닐 때만 화면 변경
                        if (!IsDisposed && !Disposing)
                        {
                            LBL_CONNECTION_STATUS.Text = "측정 중지";
                        }
                    }
                }
            }
            // 연결 실패와 측정 시작 중 발생한 오류를 화면에 안내
            catch (Exception ex)
            {
                // 창이 닫히거나 해제되는 중이 아닐 때만 화면 변경
                if (!IsDisposed && !Disposing)
                {
                    if (token.IsCancellationRequested)
                    {
                        LBL_CONNECTION_STATUS.Text = "측정 중지";
                    }
                    else if (ex is SocketException || ex is TimeoutException)
                    {
                        LBL_CONNECTION_STATUS.Text = "센서 연결 실패. IP·포트와 센서 전원·네트워크를 확인해 주세요.";
                    }
                    else
                    {
                        LBL_CONNECTION_STATUS.Text = "온도 측정 오류: " + ex.Message;
                    }
                }
            }
            // 정상 종료·오류 발생 여부와 관계없이 작업 정리
            finally
            {
                // 아직 남은 측정 관련 작업에 중지 요청
                monitoring.Cancel();
                // 취소 요청 객체의 자원 정리
                monitoring.Dispose();
                // 다음 연결을 시작할 수 있도록 측정 상태 해제
                monitoring = null;
                // 창이 닫히거나 해제되는 중이 아닐 때만 화면 변경
                if (!IsDisposed && !Disposing)
                {
                    // 연결 버튼과 입력란을 원래 상태로 복원
                    SetMonitoringControls(false);
                }
            }
        }

        // 측정·화면 갱신·DB 저장·알림 판단을 반복
        private async Task WatchTempAsync(TcpClient client, NetworkStream stream, CancellationToken token)
        {
            // 현재 진행 중인 DB 저장 작업. 없으면 null
            Task<bool> pendingSave = null;
            // 기준 온도 이상인 상태의 시작 시각 초기화
            aboveThresholdSince = null;
            // 현재 고온 상태의 알림 시도 여부 초기화
            alertAttempted = false;
            // 알림 재시도 시점 초기화
            nextAlertAttemptMs = 0;
            // 진행 중인 전송이 없는 초기 상태를 완료된 작업으로 표현
            pendingAlert = Task.FromResult(false);
            try
            {
                // Modbus 요청과 응답을 구분하는 16비트 요청 번호
                ushort transactionId = 0;
                // 측정 시작 이후 경과 시간을 재는 타이머 시작
                var measurementClock = Stopwatch.StartNew();
                // 최근 완료된 DB 저장이 실패했는지 여부
                bool saveFailed = false;
                // 중지 요청이 들어오기 전까지 반복
                while (!token.IsCancellationRequested)
                {
                    // 이번 측정을 시작한 시점 기록
                    long readStartedAtMs = measurementClock.ElapsedMilliseconds;
                    // 온도 읽기 명령을 보내고 센서 응답을 온도로 변환
                    float temperature = await RequestTemperatureAsync(client, stream, transactionId, token);

                    // 응답을 기다리는 사이 창이 닫혔다면 측정 종료
                    if (IsDisposed || Disposing)
                    {
                        return;
                    }

                    // 센서 응답을 받은 현재 시각 기록
                    DateTime measuredAt = DateTime.Now;
                    // 현재 온도·측정 시각·그래프를 화면에 표시
                    UpdateTemperatureDisplay(measuredAt, temperature);

                    // 이전에 시작한 DB 저장이 끝났으면 결과 확인
                    if (pendingSave != null && pendingSave.IsCompleted)
                    {
                        // 완료된 저장 작업의 성공 여부 가져오기
                        bool saved = await pendingSave;
                        // 성공 여부를 반대로 바꿔 실패 상태에 저장
                        saveFailed = !saved;
                        // 완료한 작업 참조를 비워 다음 저장 준비
                        pendingSave = null;
                    }

                    // 진행 중인 저장이 없을 때만 새 저장 시작
                    if (pendingSave == null)
                    {
                        // DB 저장을 시작하되 여기서 기다리지 않아 센서 측정을 계속 진행
                        pendingSave = TrySaveMeasurementAsync(measuredAt, temperature, token);
                    }

                    // 최근 완료된 DB 저장 결과에 맞춰 연결 상태 문구 표시
                    if (saveFailed)
                    {
                        LBL_CONNECTION_STATUS.Text = "측정 중 · DB 저장 실패";
                    }
                    else
                    {
                        LBL_CONNECTION_STATUS.Text = "측정 중";
                    }

                    // 고온 유지 시간과 이전 전송 결과를 확인해 알림 판단
                    await CheckTemperatureAlertAsync(
                        measuredAt, temperature, measurementClock.ElapsedMilliseconds, token);

                    // 다음 요청 번호로 증가. ushort 범위를 넘으면 0부터 다시 시작
                    transactionId = unchecked((ushort)(transactionId + 1));
                    // 이번 측정에 쓴 시간을 빼고 다음 측정까지 남은 대기 시간 계산
                    long remainingMs = MeasurementIntervalMs -
                        (measurementClock.ElapsedMilliseconds - readStartedAtMs);
                    // 측정이 2초보다 빨리 끝났으면 남은 시간만 대기
                    if (remainingMs > 0)
                    {
                        // 화면을 멈추지 않고 대기. 중지 요청이 오면 대기도 취소
                        await Task.Delay((int)remainingMs, token);
                    }
                }
            }
            // 정상 종료·오류 발생 여부와 관계없이 작업 정리
            finally
            {
                // 종료하기 전에 마지막 DB 저장 작업 완료 확인
                if (pendingSave != null)
                {
                    await pendingSave;
                }

                // 마지막 알림 전송 작업 완료 확인
                await pendingAlert;
            }
        }

        // 측정 결과를 숫자·시간·그래프로 표시
        private void UpdateTemperatureDisplay(DateTime measuredAt, float temperature)
        {
            // 현재 온도를 소수점 한 자리로 표시
            LBL_CURRENT_TEMPERATURE.Text = $"{temperature:F1} ℃";
            // 마지막 측정 시각을 시:분:초로 표시
            LBL_LAST_MEASURED_AT.Text = $"마지막 측정 시각  {measuredAt:HH:mm:ss}";
            // 그래프에 새 측정점 추가
            AddTemperaturePoint(measuredAt, temperature);
            // 기준 온도와 비교해 숫자 색상 변경
            UpdateCurrentTemperatureColor(temperature);
        }

        // 기준 온도 이상의 상태가 설정 시간만큼 유지됐는지 확인
        private async Task CheckTemperatureAlertAsync(
            DateTime measuredAt, float temperature, long elapsedMs, CancellationToken token)
        {
            // 화면에서 설정한 기준 온도 가져오기
            double threshold = (double)NUD_ALERT_THRESHOLD.Value;
            // 알림을 껐거나 온도가 기준 미만이면 고온 상태 초기화
            if (!CHK_ENABLE_KAKAO_ALERT.Checked || temperature < threshold)
            {
                // 기준 온도 이상인 상태의 시작 시각 초기화
                aboveThresholdSince = null;
                // 현재 고온 상태의 알림 시도 여부 초기화
                alertAttempted = false;
                return;
            }

            // 고온 상태가 처음 시작됐다면 시작 시각 기록
            if (!aboveThresholdSince.HasValue)
            {
                // 시간 비교에 사용할 고온 시작 시각을 UTC로 저장
                aboveThresholdSince = DateTime.UtcNow;
            }

            // 고온 상태가 유지된 시간을 초 단위로 계산
            double highTemperatureSeconds = (DateTime.UtcNow - aboveThresholdSince.Value).TotalSeconds;
            // 화면에서 설정한 고온 유지 시간
            double requiredSeconds = (double)NUD_ALERT_DURATION_SECONDS.Value;
            // 유지 시간이 부족하거나 이전 알림이 전송 중이면 이번에는 전송하지 않음
            if (highTemperatureSeconds < requiredSeconds || !pendingAlert.IsCompleted)
            {
                return;
            }

            // 현재 고온 상태에서 이미 전송을 시도한 경우 결과 확인
            if (alertAttempted)
            {
                // 이전 알림 전송의 성공 여부 가져오기
                bool alertSucceeded = await pendingAlert;
                // 이미 성공했거나 재시도 시간이 아직 안 됐다면 중복 전송 방지
                if (alertSucceeded || elapsedMs < nextAlertAttemptMs)
                {
                    return;
                }
            }

            // 이번 고온 상태에서 전송을 시도했음을 기록
            alertAttempted = true;
            // 실패할 경우 다음 전송은 30초 뒤부터 가능
            nextAlertAttemptMs = elapsedMs + AlertRetryIntervalMs;
            // 알림 전송을 시작하고 작업을 보관. 전송 완료를 여기서 기다리지는 않음
            pendingAlert = SendKakaoAlertAsync(measuredAt, temperature, token);
        }

        // 중지 버튼을 눌렀을 때 실행
        private void BTN_STOP_MONITORING_Click(object sender, EventArgs e)
        {
            // 측정 취소 객체가 존재하면 중지 요청. 실제 종료·정리는 측정 함수에서 처리
            monitoring?.Cancel();
        }

        // 기준 온도를 변경하면 고온 유지 시간을 처음부터 다시 계산
        private void AlertThreshold_ValueChanged(object sender, EventArgs e)
        {
            // 기준 온도 이상인 상태의 시작 시각 초기화
            aboveThresholdSince = null;
            // 현재 고온 상태의 알림 시도 여부 초기화
            alertAttempted = false;
            // 알림 재시도 시점 초기화
            nextAlertAttemptMs = 0;

            // 기존 측정값이 있으면 새 기준에 맞춰 표시 색상 갱신
            if (temperatures.Count > 0)
            {
                // 가장 최근 온도를 새 기준과 비교
                UpdateCurrentTemperatureColor(temperatures[temperatures.Count - 1]);
            }
        }

        // 그래프 X축에 표시할 시간 문자열 생성
        private static string FormatMeasurementTime(DateTime time)
        {
            // 시:분:초 형식으로 반환
            return time.ToString("HH:mm:ss");
        }

        // 온도를 DB에 저장하고 성공·실패를 bool로 반환
        private static async Task<bool> TrySaveMeasurementAsync(
            DateTime measuredAt, float temperature, CancellationToken token)
        {
            try
            {
                // 측정 시각을 UTC로 변환한 뒤 DB에 저장
                await MonitorDatabase.SaveAsync(measuredAt.ToUniversalTime(), temperature, token);
                return true;
            }
            // DB 저장 오류는 실패 결과로 전달하여 측정 루프는 계속 실행
            catch (System.Data.SqlClient.SqlException)
            {
                return false;
            }
            // 중지 요청으로 저장이 취소된 경우도 실패 결과로 전달
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                return false;
            }
        }

        // 창을 닫을 때 실행
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 부모 Form의 닫기 처리와 이벤트 실행
            base.OnFormClosing(e);
            // 창 닫기가 취소되지 않았다면 측정에도 중지 요청
            if (!e.Cancel)
            {
                // 측정 취소 객체가 존재하면 중지 요청. 실제 종료·정리는 측정 함수에서 처리
                monitoring?.Cancel();
            }
        }

        // 사용자 환경 변수부터 찾고, 없으면 현재 프로세스 환경 변수에서 설정 읽기
        private static string ReadKakaoSetting(string name)
        {
            // Windows 사용자 계정에 저장된 환경 변수 읽기
            string userValue = Environment.GetEnvironmentVariable(name, EnvironmentVariableTarget.User);
            // 사용자 설정값이 있으면 우선 사용
            if (!string.IsNullOrWhiteSpace(userValue))
            {
                // 값 앞뒤의 불필요한 공백 제거
                return userValue.Trim();
            }

            // 사용자 설정이 없으면 프로세스 환경 변수 사용. 값이 없으면 null
            return Environment.GetEnvironmentVariable(name)?.Trim();
        }

        // 카카오 나에게 보내기 API로 고온 알림을 전송하고 성공 여부 반환
        private async Task<bool> SendKakaoAlertAsync(DateTime measuredAt, float temperature, CancellationToken token)
        {
            // API 인증에 사용할 액세스 토큰 읽기
            string accessToken = ReadKakaoSetting("KAKAO_ACCESS_TOKEN");
            // 알림에 포함할 링크 주소 읽기
            string productLink = ReadKakaoSetting("KAKAO_PRODUCT_LINK");
            // 토큰이 없으면 실제 요청을 보내지 않고 설정 안내
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                LBL_ALERT_STATUS.Text = "카카오 액세스 토큰 설정 필요";
                return false;
            }

            // 링크가 올바른 절대 주소이며 HTTPS인지 확인
            if (!Uri.TryCreate(productLink, UriKind.Absolute, out Uri link) ||
                link.Scheme != Uri.UriSchemeHttps)
            {
                LBL_ALERT_STATUS.Text = "카카오 제품 링크 HTTPS 주소 확인 필요";
                return false;
            }

            LBL_ALERT_STATUS.Text = "전송 중";
            try
            {
                // 알림 데이터를 JSON 문자열로 변환할 객체 생성
                var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                // 카카오 API가 요구하는 텍스트 메시지와 링크를 JSON으로 구성
                string template = serializer.Serialize(new
                {
                    object_type = "text",
                    text = $"[온도 센서] 고온 감지\n측정 온도: {temperature:F1} ℃\n측정 시각: {measuredAt:yyyy-MM-dd HH:mm:ss}",
                    link = new { web_url = link.AbsoluteUri, mobile_web_url = link.AbsoluteUri }
                });

                // 카카오 메시지 API로 보낼 POST 요청 생성
                using (var request = new HttpRequestMessage(HttpMethod.Post,
                    "https://kapi.kakao.com/v2/api/talk/memo/default/send"))
                {
                    // 요청 헤더에 Bearer 방식으로 액세스 토큰 설정
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                    // template_object라는 이름으로 JSON 메시지를 요청 본문에 담음
                    request.Content = new FormUrlEncodedContent(new Dictionary<string, string>
                    {
                        { "template_object", template }
                    });
                    // HTTP 요청을 비동기로 보내고 응답 대기. 취소 토큰도 전달
                    using (HttpResponseMessage response = await KakaoClient.SendAsync(request, token))
                    {
                        // 중지되지 않았고 창이 살아 있을 때만 전송 결과 표시
                        if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                        {
                            // HTTP 상태 코드가 성공 범위인지 확인
                            if (response.IsSuccessStatusCode)
                            {
                                LBL_ALERT_STATUS.Text = $"전송 완료 {DateTime.Now:HH:mm:ss}";
                            }
                            else
                            {
                                LBL_ALERT_STATUS.Text = $"전송 실패 (HTTP {(int)response.StatusCode})";
                            }
                        }
                        // API 요청의 HTTP 성공 여부를 호출한 곳에 반환
                        return response.IsSuccessStatusCode;
                    }
                }
            }
            // HTTP 통신·요청 취소·잘못된 형식 오류를 처리
            catch (Exception ex) when (ex is HttpRequestException ||
                                       ex is OperationCanceledException || ex is FormatException)
            {
                // 중지되지 않았고 창이 살아 있을 때만 전송 결과 표시
                if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                {
                    LBL_ALERT_STATUS.Text = "카카오톡 전송 실패";
                }

                return false;
            }
        }

        // 측정 상태에 따라 버튼과 센서 입력란 사용 가능 여부 변경
        private void SetMonitoringControls(bool active)
        {
            // 측정 중에는 연결 버튼 비활성화
            BTN_CONNECT.Enabled = !active;
            // 측정 중에만 중지 버튼 활성화
            BTN_STOP_MONITORING.Enabled = active;
            // 측정 중에는 IP 입력란 비활성화
            TXT_SENSOR_IP.Enabled = !active;
            // 측정 중에는 포트 입력란 비활성화
            TXT_SENSOR_PORT.Enabled = !active;
        }

        // 센서 작업을 기다리면서 시간 초과와 사용자 중지를 처리
        private static async Task WaitForSensorAsync(TcpClient client, Task operation, CancellationToken token)
        {
            // 사용자 취소 요청도 전달받는 별도의 시간 제한용 취소 객체 생성
            using (var deadline = CancellationTokenSource.CreateLinkedTokenSource(token))
            {
                // 5초가 지나면 시간 제한용 토큰 취소
                deadline.CancelAfter(IoTimeoutMs);
                // 취소되면 TCP 연결을 닫아 대기 중인 통신이 끝나도록 함
                using (deadline.Token.Register(client.Close))
                {
                    try
                    {
                        // 전달받은 연결·송신·수신 작업이 끝날 때까지 비동기로 대기
                        await operation;
                        // 작업이 끝났더라도 취소됐으면 취소 예외 발생
                        deadline.Token.ThrowIfCancellationRequested();
                    }
                    // 취소로 인해 발생한 통신 오류를 사용자 중지와 시간 초과로 구분
                    catch (Exception ex) when (deadline.IsCancellationRequested &&
                                               (ex is IOException || ex is SocketException ||
                                                ex is ObjectDisposedException || ex is OperationCanceledException))
                    {
                        // 사용자 중지라면 취소 예외를 그대로 전달
                        token.ThrowIfCancellationRequested();
                        // 사용자 중지가 아니면 5초 제한을 넘긴 것으로 처리
                        throw new TimeoutException("센서가 5초 안에 응답하지 않았습니다.", ex);
                    }
                }
            }
        }

        // Modbus 온도 읽기 요청을 보내고 float 온도를 받음
        private static async Task<float> RequestTemperatureAsync(
            TcpClient client, NetworkStream stream, ushort transactionId, CancellationToken token)
        {
            // 요청 번호, 프로토콜 ID, 길이, 장치 ID와 온도 읽기 명령을 바이트로 구성
            // 기능 코드 04, 시작 주소 0x0030(48), 레지스터 2개 읽기
            byte[] request =
            {
                // 요청 번호를 상위 바이트부터 전송하는 Big endian 순서로 분리
                (byte)(transactionId >> 8), (byte)transactionId,
                0, 0, 0, 6, 1, 4, 0, 0x30, 0, 2
            };
            // 요청 바이트 전체를 센서에 송신
            await WaitForSensorAsync(client, stream.WriteAsync(request, 0, request.Length, token), token);
            // 센서 응답 수신과 온도 변환 작업 시작
            Task<float> response = ReadTemperatureAsync(stream, transactionId, token);
            // 응답 수신에도 시간 제한과 중지 처리 적용
            await WaitForSensorAsync(client, response, token);
            // 수신 작업에서 계산한 온도 반환
            return await response;
        }

        // 응답 헤더와 본문을 읽고 정상 응답인지 검사
        private static async Task<float> ReadTemperatureAsync(Stream stream, ushort transactionId, CancellationToken token)
        {
            // Modbus TCP 헤더(MBAP) 7바이트를 받을 배열 생성
            var header = new byte[7];
            // 헤더가 나눠 도착해도 7바이트를 모두 받을 때까지 읽기
            await ReadExactlyAsync(stream, header, token);
            // 헤더의 상위·하위 바이트를 합쳐 응답 요청 번호 복원
            int responseId = (header[0] << 8) | header[1];
            // 프로토콜 ID 복원. Modbus TCP는 0
            int protocolId = (header[2] << 8) | header[3];
            // 장치 ID와 본문을 합친 길이 복원
            int length = (header[4] << 8) | header[5];
            // 응답한 장치 ID 확인
            int unitId = header[6];
            // 이번 요청의 정상 응답 길이는 7, 예외 응답 길이는 3
            bool validLength = length == 7 || length == 3;

            // 요청 번호·프로토콜·장치 번호·길이가 예상과 다르면 잘못된 응답
            if (responseId != transactionId || protocolId != 0 || unitId != 1 || !validLength)
            {
                throw new InvalidDataException("Modbus 응답 헤더가 요청과 일치하지 않습니다.");
            }

            // 헤더에서 이미 받은 장치 ID 1바이트를 제외한 본문 공간 생성
            var body = new byte[length - 1];
            // 응답 본문 전체 수신
            await ReadExactlyAsync(stream, body, token);
            // 기능 코드 04에 대한 Modbus 예외 응답(84)이면 오류 처리
            if (body.Length == 2 && body[0] == 0x84)
            {
                throw new InvalidDataException($"센서가 Modbus 예외 코드 0x{body[1]:X2}를 반환했습니다.");
            }

            // 정상 본문은 기능 코드 04, 데이터 길이 4, 온도 데이터 4바이트로 구성
            if (body.Length != 6 || body[0] != 4 || body[1] != 4)
            {
                throw new InvalidDataException("온도 응답의 기능 코드 또는 데이터 길이가 올바르지 않습니다.");
            }

            // 검사를 통과한 온도 바이트를 float로 변환
            return ParseTemperature(body);
        }

        // 응답 본문에서 4바이트 온도 데이터를 꺼내 float로 변환
        private static float ParseTemperature(byte[] body)
        {
            // 32비트 실수(float)에 필요한 4바이트 배열
            byte[] data = new byte[4];
            // 기능 코드와 바이트 수를 건너뛰고 온도 데이터만 복사
            Array.Copy(body, 2, data, 0, data.Length);
            // PC의 바이트 순서가 Little endian이면 센서의 Big endian 데이터 순서를 뒤집음
            if (BitConverter.IsLittleEndian)
            {
                // 4바이트의 순서를 반대로 변경
                Array.Reverse(data);
            }

            // PC 바이트 순서에 맞춘 데이터를 float 값으로 해석
            float temperature = BitConverter.ToSingle(data, 0);
            // 숫자가 아니거나 무한대인 값은 유효한 측정값이 아니므로 오류 처리
            if (float.IsNaN(temperature) || float.IsInfinity(temperature))
            {
                throw new InvalidDataException("센서가 유효한 온도를 반환하지 않았습니다.");
            }

            // 변환한 온도 반환
            return temperature;
        }

        // TCP 응답이 여러 번에 나눠 도착할 수 있으므로 배열을 채울 때까지 수신
        private static async Task ReadExactlyAsync(Stream stream, byte[] buffer, CancellationToken token)
        {
            // 현재까지 받은 바이트 수
            int offset = 0;
            // 배열 전체를 채울 때까지 반복
            while (offset < buffer.Length)
            {
                // 아직 비어 있는 부분만큼 추가 수신
                int received = await stream.ReadAsync(buffer, offset, buffer.Length - offset, token);
                // 0바이트를 받으면 상대가 연결을 종료한 것으로 처리
                if (received == 0)
                {
                    throw new EndOfStreamException("응답을 받는 중 센서 연결이 끊겼습니다.");
                }

                // 이번에 받은 바이트 수를 더해 다음 저장 위치 갱신
                offset += received;
            }
        }
    }
}
