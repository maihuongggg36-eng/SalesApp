using System;
using System.Drawing;
using System.Windows.Forms;

namespace SalesApp.Plugins
{
    public class RevenueReportPlugin : IReportPlugin
    {
        public string ReportName => "Báo cáo doanh thu bán thuốc";

        public void GenerateReport()
        {
            Form reportForm = new Form
            {
                Text = "Báo Cáo Doanh Thu Tiệm Thuốc",
                Width = 500,
                Height = 350,
                BackColor = Color.White // Nền trắng tuyệt đối
            };

            DataGridView gridView = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White, // Xóa nền xám mặc định
                GridColor = Color.Black,       // Viền đen rõ nét
                BorderStyle = BorderStyle.FixedSingle,
                EnableHeadersVisualStyles = false,
                AllowUserToAddRows = false,
                RowHeadersVisible = false // Ẩn cột mũi tên xám thừa
            };

            // Ép màu trắng/đen cho tiêu đề cột
            gridView.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            gridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            gridView.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            gridView.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;
            gridView.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            // Ép màu trắng/đen cho dữ liệu bên trong
            gridView.DefaultCellStyle.BackColor = Color.White;
            gridView.DefaultCellStyle.ForeColor = Color.Black;
            gridView.DefaultCellStyle.SelectionBackColor = Color.White;
            gridView.DefaultCellStyle.SelectionForeColor = Color.Black;
            gridView.AdvancedCellBorderStyle.All = DataGridViewAdvancedCellBorderStyle.Single;

            // Thêm cột cho đơn thuốc
            gridView.Columns.Add("Ngay", "Ngày xuất đơn thuốc");
            gridView.Columns.Add("DoanhThu", "Doanh thu (VNĐ)");

            // Dữ liệu mô phỏng
            gridView.Rows.Add("01/07/2026", "15,000,000");
            gridView.Rows.Add("02/07/2026", "22,500,000");

            // Căn chỉnh độ rộng cột
            gridView.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            gridView.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            reportForm.Controls.Add(gridView);
            reportForm.ShowDialog();
        }
    }
}