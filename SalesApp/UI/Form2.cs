using System;
using System.Data;
using System.Windows.Forms;

namespace SalesApp.UI
{
    public partial class Form2 : Form
    {
        private DataTable bangThuoc;

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Khởi tạo bảng dữ liệu lưu trữ thông tin thuốc
            bangThuoc = new DataTable();
            bangThuoc.Columns.Add("Tên Thuốc", typeof(string));
            bangThuoc.Columns.Add("Giá Thuốc (VNĐ)", typeof(decimal));

            // ĐỒNG BỘ: Nạp dữ liệu từ kho chung của Form 1 vào Form 2 để hiển thị
            foreach (var thuoc in Form1.KhoThuocChung)
            {
                bangThuoc.Rows.Add(thuoc.Key, thuoc.Value);
            }

            // Gán dữ liệu vào DataGridView
            dgvKhoThuoc.DataSource = bangThuoc;

            // Điều chỉnh kích thước cột cho dễ nhìn
            dgvKhoThuoc.Columns[0].Width = 200;
            dgvKhoThuoc.Columns[1].Width = 150;
        }

        private void btnLuuThuoc_Click(object sender, EventArgs e)
        {
            string tenThuoc = txtTenThuoc.Text.Trim();

            if (string.IsNullOrEmpty(tenThuoc))
            {
                MessageBox.Show("Vui lòng nhập tên thuốc!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtGiaThuoc.Text, out decimal giaThuoc) || giaThuoc < 0)
            {
                MessageBox.Show("Giá thuốc không hợp lệ. Vui lòng nhập số tiền dương!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kiểm tra xem thuốc đã có trong kho chung chưa để tránh trùng lặp
            if (Form1.KhoThuocChung.ContainsKey(tenThuoc))
            {
                MessageBox.Show("Loại thuốc này đã tồn tại trong kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ĐỒNG BỘ: Thêm thuốc mới vào Kho chung của hệ thống ở Form 1
            Form1.KhoThuocChung.Add(tenThuoc, giaThuoc);

            // Thêm thuốc vào danh sách hiển thị trên bảng của Form 2
            bangThuoc.Rows.Add(tenThuoc, giaThuoc);

            // Xóa rỗng ô nhập liệu để nhập tiếp
            txtTenThuoc.Clear();
            txtGiaThuoc.Clear();
            txtTenThuoc.Focus();
        }

        private void btnXoaThuoc_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có đang chọn dòng nào hợp lệ để xóa không (bỏ qua dòng trắng dưới cùng)
            if (dgvKhoThuoc.CurrentRow != null && !dgvKhoThuoc.CurrentRow.IsNewRow)
            {
                // Lấy tên thuốc từ cột đầu tiên của dòng được chọn
                string tenThuoc = dgvKhoThuoc.CurrentRow.Cells[0].Value.ToString();

                // ĐỒNG BỘ: Xóa thuốc khỏi Kho chung của hệ thống ở Form 1
                if (Form1.KhoThuocChung.ContainsKey(tenThuoc))
                {
                    Form1.KhoThuocChung.Remove(tenThuoc);
                }

                // Xóa khỏi bảng hiển thị của Form 2
                dgvKhoThuoc.Rows.RemoveAt(dgvKhoThuoc.CurrentRow.Index);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một loại thuốc trong danh sách để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}