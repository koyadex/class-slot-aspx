using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ClassSlot.DAL
{
    // Lớp tiện ích truy cập CSDL SQL Server dùng ADO.NET thuần và tham số hóa chống SQL Injection
    public static class DbHelper
    {
        public static string ConnectionString
        {
            get
            {
                var setting = ConfigurationManager.ConnectionStrings["QL_LichHocBu"];
                if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
                {
                    throw new InvalidOperationException("Chưa cấu hình chuỗi kết nối 'QL_LichHocBu' trong Web.config.");
                }
                return setting.ConnectionString;
            }
        }

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        // Tạo SqlParameter an toàn, tự động chuyển null thành DBNull.Value
        public static SqlParameter Param(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        public static DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = CreateConnection())
            using (var cmd = BuildCommand(conn, null, sql, parameters))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static DataTable ExecuteQuery(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] parameters)
        {
            using (var cmd = BuildCommand(conn, tx, sql, parameters))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (var conn = CreateConnection())
            using (var cmd = BuildCommand(conn, null, sql, parameters))
            {
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static object ExecuteScalar(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] parameters)
        {
            using (var cmd = BuildCommand(conn, tx, sql, parameters))
            {
                return cmd.ExecuteScalar();
            }
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = CreateConnection())
            using (var cmd = BuildCommand(conn, null, sql, parameters))
            {
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int ExecuteNonQuery(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] parameters)
        {
            using (var cmd = BuildCommand(conn, tx, sql, parameters))
            {
                return cmd.ExecuteNonQuery();
            }
        }

        // Thực thi nhiều lệnh SQL trong cùng một Transaction để đảm bảo toàn vẹn dữ liệu
        public static void ExecuteInTransaction(Action<SqlConnection, SqlTransaction> work)
        {
            if (work == null) throw new ArgumentNullException("work");

            using (var conn = CreateConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        work(conn, tx);
                        tx.Commit();
                    }
                    catch
                    {
                        try { tx.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }

        private static SqlCommand BuildCommand(SqlConnection conn, SqlTransaction tx, string sql, SqlParameter[] parameters)
        {
            var cmd = new SqlCommand(sql, conn);
            if (tx != null)
            {
                cmd.Transaction = tx;
            }
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }
            return cmd;
        }
    }
}
