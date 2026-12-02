using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace Temp_Sensor_Monitor
{
    internal static class MonitorDatabase
    {
        internal static SqlConnection Connect()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["TemperatureLog"].ConnectionString;
            return new SqlConnection(connectionString);
        }

        internal static async Task SaveAsync(DateTime measuredAtUtc, float temperature, CancellationToken token)
        {
            using (var connection = Connect())
            using (var command = new SqlCommand(
                "INSERT dbo.TemperatureLog (MeasuredAtUtc, TemperatureC) VALUES (@time, @temperature);", connection))
            {
                command.CommandTimeout = 3;
                command.Parameters.Add("@time", SqlDbType.DateTime2).Value = measuredAtUtc;
                command.Parameters.Add("@temperature", SqlDbType.Real).Value = temperature;
                await connection.OpenAsync(token);
                await command.ExecuteNonQueryAsync(token);
            }
        }
    }
}
