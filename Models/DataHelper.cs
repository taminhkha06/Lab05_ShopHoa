using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Lab05.Models
{
    public static class DataHelper
    {
        private static string ConnectionString => ConfigurationManager.ConnectionStrings["HoaTuoiDB"]?.ConnectionString ?? string.Empty;

        private static SqlConnection CreateConnection()
        {
            if (string.IsNullOrWhiteSpace(ConnectionString))
            {
                throw new InvalidOperationException("Chuỗi kết nối HoaTuoiDB chưa được cấu hình.");
            }

            return new SqlConnection(ConnectionString);
        }

        public static DataTable GetLoai()
        {
            const string query = "SELECT MaLoai, TenLoai FROM Loai ORDER BY TenLoai";
            return ExecuteQuery(query);
        }

        public static DataTable GetHoaByLoai(int maLoai)
        {
            const string query = "SELECT MaHoa, TenHoa, Gia, Hinh, MaLoai FROM Hoa WHERE MaLoai = @MaLoai ORDER BY TenHoa";
            return ExecuteQuery(query, new SqlParameter("@MaLoai", maLoai));
        }

        public static DataTable FindHoaByPrice(decimal giaTu, decimal giaDen)
        {
            const string query = @"SELECT MaHoa, TenHoa, Gia, Hinh, MaLoai
                                   FROM Hoa
                                   WHERE Gia BETWEEN @GiaTu AND @GiaDen
                                   ORDER BY Gia, TenHoa";

            return ExecuteQuery(query,
                new SqlParameter("@GiaTu", giaTu),
                new SqlParameter("@GiaDen", giaDen));
        }

        public static bool InsertHoa(int maLoai, string tenHoa, decimal gia, DateTime ngayCapNhat, string hinh, out string errorMessage)
        {
            
            const string query = @"INSERT INTO Hoa (TenHoa, Gia, Hinh, NgayDang, MaLoai, SoLuotXem)
                                   VALUES (@TenHoa, @Gia, @Hinh, @NgayCapNhat, @MaLoai, 0);";

            try
            {
                using (var conn = CreateConnection())
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TenHoa", tenHoa);
                    cmd.Parameters.AddWithValue("@Gia", gia);
                    cmd.Parameters.AddWithValue("@Hinh", hinh);
                    cmd.Parameters.AddWithValue("@NgayCapNhat", ngayCapNhat);
                    cmd.Parameters.AddWithValue("@MaLoai", maLoai);

                    conn.Open();
                    var affected = cmd.ExecuteNonQuery();
                    errorMessage = string.Empty;
                    return affected > 0;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        private static DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            using (var conn = CreateConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                using (var adapter = new SqlDataAdapter(cmd))
                {
                    var table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }
    }
}

