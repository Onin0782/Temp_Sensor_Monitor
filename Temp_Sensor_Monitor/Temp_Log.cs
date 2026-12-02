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
        // 온도 기록 조회 창을 만들 때 실행
        public Temp_Log()
        {
            // 화면 구성
            InitializeComponent();
            // 조회 시작 시간을 오늘 00시로 설정
            DTP_FROM.Value = DateTime.Today;
            // 조회 종료 시간을 현재 시각으로 설정
            DTP_TO.Value = DateTime.Now;
            // 체크 여부에 따라 기준 온도 입력란 활성화
            NUD_FILTER_TEMPERATURE.Enabled = CHK_USE_TEMPERATURE_FILTER.Checked;
            // 체크 상태가 바뀌면 실행할 함수 연결
            CHK_USE_TEMPERATURE_FILTER.CheckedChanged += TemperatureFilter_CheckedChanged;
            // 조회 버튼을 클릭하면 실행할 함수 연결
            BTN_SEARCH_HISTORY.Click += BTN_SEARCH_HISTORY_Click;
        }

        // 온도 조건 체크 상태가 바뀌었을 때 실행
        private void TemperatureFilter_CheckedChanged(object sender, EventArgs e)
        {
            // 체크 여부에 따라 기준 온도 입력란 활성화
            NUD_FILTER_TEMPERATURE.Enabled = CHK_USE_TEMPERATURE_FILTER.Checked;
        }

        // 조회 버튼 클릭 시 기간을 검사하고 DB 기록 조회
        private async void BTN_SEARCH_HISTORY_Click(object sender, EventArgs e)
        {
            // 선택한 시작 시간의 초와 밀리초를 0으로 맞춤
            DateTime from = StartOfMinute(DTP_FROM.Value);
            // 선택한 종료 시간의 초와 밀리초를 0으로 맞춤
            DateTime to = StartOfMinute(DTP_TO.Value);
            // 종료 시간이 시작 시간보다 빠르면 조회 중단
            if (to < from)
            {
                MessageBox.Show(this, "종료 시각은 시작 시각보다 빠를 수 없습니다.");
                return;
            }

            // 조회 중 버튼을 다시 누르지 못하도록 비활성화
            BTN_SEARCH_HISTORY.Enabled = false;
            // 이전 조회 결과를 표에서 삭제
            DGV_TEMPERATURE_HISTORY.Rows.Clear();
            // 조회 진행 상태 표시
            LBL_HISTORY_RESULT_COUNT.Text = "조회 중";
            try
            {
                // DB 조회가 끝날 때까지 비동기로 기다린 뒤 결과 목록을 받음
                List<object[]> rows = await LoadHistoryAsync(from, to);
                // 기다리는 사이 창이 닫혀 해제됐다면 화면 갱신 중단
                if (IsDisposed)
                {
                    return;
                }

                // 조회 결과를 표에 표시
                ShowHistory(rows);
            }
            // DB 연결 또는 SQL 실행 오류 처리
            catch (SqlException)
            {
                if (!IsDisposed)
                {
                    LBL_HISTORY_RESULT_COUNT.Text = "조회 실패. SQL Server 연결을 확인해 주세요.";
                }
            }
            // 성공·실패 여부와 관계없이 마지막에 실행
            finally
            {
                if (!IsDisposed)
                {
                    // 창이 닫히지 않았다면 조회 버튼 다시 활성화
                    BTN_SEARCH_HISTORY.Enabled = true;
                }
            }
        }

        // 기간과 온도 조건에 맞는 DB 기록을 목록으로 반환
        private async Task<List<object[]>> LoadHistoryAsync(DateTime from, DateTime to)
        {
            // 측정 시각과 온도를 한 행씩 담을 빈 목록 생성
            var rows = new List<object[]>();
            // DB 연결 객체 생성. using 블록을 벗어나면 자원을 정리
            using (var connection = MonitorDatabase.Connect())
            // 최근 기록부터 최대 5,001건 조회하는 SQL 명령 생성
            // 마지막 한 건은 표시 한도인 5,000건을 초과하는지 확인하는 용도
            // @minimum이 NULL이면 온도 조건을 적용하지 않음
            using (var command = new SqlCommand(
                @"SELECT TOP (5001) MeasuredAtUtc, TemperatureC
                  FROM dbo.TemperatureLog
                  WHERE MeasuredAtUtc >= @from AND MeasuredAtUtc < @to
                    AND (@minimum IS NULL OR TemperatureC >= @minimum)
                  ORDER BY MeasuredAtUtc DESC, TemperatureLogId DESC;", connection))
            {
                // DB에 저장된 UTC 시각과 비교하도록 시작 시간을 UTC로 변환
                command.Parameters.Add("@from", SqlDbType.DateTime2).Value = from.ToUniversalTime();
                // 선택한 종료 분까지 포함하도록 1분을 더한 뒤 UTC로 변환
                command.Parameters.Add("@to", SqlDbType.DateTime2).Value = to.AddMinutes(1).ToUniversalTime();
                // SQL에 전달할 기준 온도 매개변수 생성
                var minimumParameter = command.Parameters.Add("@minimum", SqlDbType.Real);
                // 온도 조건 사용 여부 확인
                if (CHK_USE_TEMPERATURE_FILTER.Checked)
                {
                    // 체크돼 있으면 입력한 기준 온도 이상만 조회
                    minimumParameter.Value = (float)NUD_FILTER_TEMPERATURE.Value;
                }
                else
                {
                    // 체크돼 있지 않으면 DB의 NULL 값을 전달해 온도 조건 해제
                    minimumParameter.Value = DBNull.Value;
                }

                // DB 연결을 비동기로 열기
                await connection.OpenAsync();
                // SQL을 실행하고 결과를 읽을 객체 생성
                using (var reader = await command.ExecuteReaderAsync())
                {
                    // 결과를 한 행씩 읽고, 더 이상 없으면 반복 종료
                    while (await reader.ReadAsync())
                    {
                        // 첫 번째 열의 측정 시각을 읽고 UTC 시각으로 지정
                        DateTime measuredAtUtc = DateTime.SpecifyKind(reader.GetDateTime(0), DateTimeKind.Utc);
                        // UTC를 현지 시간으로 변환하고 화면에 표시할 문자열 생성
                        string measuredAt = measuredAtUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                        // 두 번째 열의 온도를 읽어 소수점 한 자리로 표시
                        string temperature = reader.GetFloat(1).ToString("F1");
                        // 측정 시각과 온도를 한 행으로 묶어 목록에 추가
                        rows.Add(new object[] { measuredAt, temperature });
                    }
                }
            }
            // 조회 결과 목록 반환
            return rows;
        }

        // 조회 결과 목록을 화면의 표에 표시
        private void ShowHistory(List<object[]> rows)
        {
            // 표시 한도인 5,000건을 초과했는지 확인
            bool hasMore = rows.Count > 5000;
            if (hasMore)
            {
                // 확인용으로 가져온 5,001번째 기록 제거. 인덱스는 0부터 시작
                rows.RemoveAt(5000);
            }

            // 목록의 기록을 하나씩 꺼냄
            foreach (object[] row in rows)
            {
                // 꺼낸 기록을 표에 한 행으로 추가
                DGV_TEMPERATURE_HISTORY.Rows.Add(row);
            }

            if (hasMore)
            {
                // 조회 결과가 표시 한도보다 많으면 기간 조정 안내
                LBL_HISTORY_RESULT_COUNT.Text = "최근 5,000건 표시. 기간을 좁혀 다시 조회하세요.";
            }
            else
            {
                // 조회 건수 표시. N0는 소수점 없이 천 단위 구분 기호 사용
                LBL_HISTORY_RESULT_COUNT.Text = $"조회 결과 {rows.Count:N0}건";
            }
        }

        // 전달받은 날짜·시간을 초와 밀리초가 0인 현지 시각으로 만듦
        private static DateTime StartOfMinute(DateTime time)
        {
            return new DateTime(time.Year, time.Month, time.Day, time.Hour, time.Minute, 0, DateTimeKind.Local);
        }
    }
}
