using System;
using System.Data;
using Microsoft.Data.SqlClient; // Thư viện kết nối SQL Server
using System.Windows.Forms; // Thư viện dùng để hiển thị MessageBox báo lỗi

namespace SalesApp
{
    public class DatabaseHelper
    {
        // ======================================================================
        // CHUỖI KẾT NỐI (CONNECTION STRING)
        // Lưu ý: Nếu máy bạn dùng tên Server khác (vd: localhost, (localdb)\MSSQLLocalDB), 
        // hãy thay đổi phần "Data Source=..." cho phù hợp.
        // ======================================================================
        private readonly string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=SimpleSalesDB;Integrated Security=True;TrustServerCertificate=True";

        /// <summary>
        /// Hàm lấy danh sách tất cả sản phẩm từ CSDL
        /// </summary>
        /// <returns>DataTable chứa dữ liệu sản phẩm</returns>
        public DataTable GetAllProducts()
        {
            DataTable dt = new DataTable();
            try
            {
                // Sử dụng "using" để tự động đóng kết nối (Close) và giải phóng tài nguyên sau khi dùng xong
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Câu lệnh SQL lấy dữ liệu
                    string query = "SELECT ProductID, ProductName, Price FROM Products";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            // Đổ dữ liệu đọc được từ SQL vào DataTable
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Bắt lỗi và thông báo nếu có sự cố (sai tên server, sai tên bảng,...)
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dt; // Trả dữ liệu về cho Giao diện (Form) hiển thị
        }
    }
}