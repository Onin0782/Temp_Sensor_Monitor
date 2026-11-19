using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;

namespace Temp_Sensor_Monitor
{
    internal sealed class AdminAccounts
    {
        internal bool IsEmpty
        {
            get
            {
                using (var connection = MonitorDatabase.Connect())
                using (var command = new SqlCommand("SELECT TOP (1) 1 FROM dbo.Administrator;", connection))
                {
                    connection.Open();
                    return command.ExecuteScalar() == null;
                }
            }
        }

        internal void ImportLegacyAccounts()
        {
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Temp_Sensor_Monitor", "admins.xml");
            XElement accounts;
            try { accounts = XElement.Load(path); }
            catch (FileNotFoundException) { return; }
            catch (DirectoryNotFoundException) { return; }

            using (var connection = MonitorDatabase.Connect())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    foreach (var account in accounts.Elements("admin"))
                    {
                        byte[] hash = Convert.FromBase64String((string)account.Attribute("hash"));
                        if (hash.Length != 32)
                            throw new FormatException("기존 인증번호 해시 길이가 올바르지 않습니다.");

                        Insert(connection, transaction, Guid.Parse((string)account.Attribute("id")),
                            (string)account.Attribute("name"), hash,
                            ((DateTime)account.Attribute("registeredAt")).ToUniversalTime(),
                            "WHERE NOT EXISTS (SELECT 1 FROM dbo.Administrator WHERE AdministratorId = @id)");
                    }

                    transaction.Commit();
                }
            }
        }

        internal XElement Authenticate(string code)
        {
            using (var connection = MonitorDatabase.Connect())
            using (var command = new SqlCommand(
                @"SELECT AdministratorId, AdminName, RegisteredAtUtc
                  FROM dbo.Administrator WHERE AccessCodeHash = @hash;", connection))
            {
                command.Parameters.Add("@hash", SqlDbType.Binary, 32).Value = Hash(code);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    return new XElement("admin",
                        new XAttribute("id", reader.GetGuid(0)),
                        new XAttribute("name", reader.GetString(1)),
                        new XAttribute("registeredAt", DateTime.SpecifyKind(reader.GetDateTime(2), DateTimeKind.Utc)));
                }
            }
        }

        internal string Register(string name, bool firstOnly)
        {
            string code = GenerateCode();
            using (var connection = MonitorDatabase.Connect())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    string condition = firstOnly ? "WHERE NOT EXISTS (SELECT 1 FROM dbo.Administrator)" : "";
                    int inserted = Insert(connection, transaction, Guid.NewGuid(), name, Hash(code), DateTime.UtcNow, condition);
                    if (inserted != 1)
                        throw new InvalidOperationException("최초 관리자가 이미 등록되었습니다.");
                    transaction.Commit();
                }
            }
            return code;
        }

        internal string Reissue(XElement currentAdmin)
        {
            string code = GenerateCode();
            using (var connection = MonitorDatabase.Connect())
            using (var command = new SqlCommand(
                "UPDATE dbo.Administrator SET AccessCodeHash = @hash WHERE AdministratorId = @id;", connection))
            {
                command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value =
                    Guid.Parse((string)currentAdmin.Attribute("id"));
                command.Parameters.Add("@hash", SqlDbType.Binary, 32).Value = Hash(code);
                connection.Open();
                if (command.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("관리자 정보를 찾을 수 없습니다.");
            }
            return code;
        }

        private static int Insert(SqlConnection connection, SqlTransaction transaction, Guid id, string name,
            byte[] hash, DateTime registeredAt, string condition)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
                throw new ArgumentException("관리자 이름은 1~100자로 입력해 주세요.");

            using (var command = new SqlCommand(
                @"INSERT dbo.Administrator (AdministratorId, AdminName, AccessCodeHash, RegisteredAtUtc)
                  SELECT @id, @name, @hash, @registeredAt " + condition + ";", connection, transaction))
            {
                command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
                command.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
                command.Parameters.Add("@hash", SqlDbType.Binary, 32).Value = hash;
                command.Parameters.Add("@registeredAt", SqlDbType.DateTime2).Value = registeredAt;
                return command.ExecuteNonQuery();
            }
        }

        private static string GenerateCode()
        {
            const uint codeCount = 100000000;
            const uint unbiasedLimit = uint.MaxValue - (uint.MaxValue % codeCount);
            var bytes = new byte[sizeof(uint)];
            uint value;

            using (var random = RandomNumberGenerator.Create())
            {
                do
                {
                    random.GetBytes(bytes);
                    value = BitConverter.ToUInt32(bytes, 0);
                }
                while (value >= unbiasedLimit);
            }

            return (value % codeCount).ToString("D8", CultureInfo.InvariantCulture);
        }

        private static byte[] Hash(string code)
        {
            using (var sha = SHA256.Create())
                return sha.ComputeHash(Encoding.UTF8.GetBytes(code.Trim().ToUpperInvariant()));
        }
    }
}
