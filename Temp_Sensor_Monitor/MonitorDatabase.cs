using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace Temp_Sensor_Monitor
{
    // 화면들이 공통으로 사용하는 DB 연결과 온도 저장 기능
    internal static class MonitorDatabase
    {
        // App.config의 연결 정보로 DB 연결 객체 생성. 실제 연결은 OpenAsync에서 열림
        internal static SqlConnection Connect()
        {
            // 이름이 TemperatureLog인 연결 문자열 읽기
            string connectionString = ConfigurationManager.ConnectionStrings["TemperatureLog"].ConnectionString;
            // 새 연결 객체 반환. 아직 DB에 접속한 상태는 아님
            return new SqlConnection(connectionString);
        }

        // UTC 측정 시각과 온도 한 건을 DB에 비동기로 저장. token으로 중지 요청 전달
        internal static async Task SaveAsync(DateTime measuredAtUtc, float temperature, CancellationToken token)
        {
            // 저장에 사용할 연결 객체 생성. using 종료 시 자원 정리
            using (var connection = Connect())
            // 측정 시각과 온도를 TemperatureLog 테이블에 추가할 SQL 명령 생성
            using (var command = new SqlCommand(
                "INSERT dbo.TemperatureLog (MeasuredAtUtc, TemperatureC) VALUES (@time, @temperature);", connection))
            {
                // SQL 명령 실행 제한 시간을 3초로 설정
                command.CommandTimeout = 3;
                // SQL의 @time에 UTC 측정 시각 전달
                command.Parameters.Add("@time", SqlDbType.DateTime2).Value = measuredAtUtc;
                // SQL의 @temperature에 실수형 온도 전달
                command.Parameters.Add("@temperature", SqlDbType.Real).Value = temperature;
                // DB 연결을 비동기로 열고 취소 요청도 전달
                await connection.OpenAsync(token);
                // 행을 추가하는 SQL 실행. 완료될 때까지 비동기로 대기
                await command.ExecuteNonQueryAsync(token);
            }
        }
    }
}
