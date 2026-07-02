using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Reflection;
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
            // Chú ý: Đảm bảo bên Form1 bạn đã khai báo: public static Dictionary<string, decimal> KhoThuocChung = new Dictionary<string, decimal>();
            if (Form1.KhoThuocChung != null)
            {
                foreach (var thuoc in Form1.KhoThuocChung)
                {
                    bangThuoc.Rows.Add(thuoc.Key, thuoc.Value);
                }
            }

            // Gán dữ liệu vào DataGridView
            dgvKhoThuoc.DataSource = bangThuoc;

            // Điều chỉnh kích thước cột cho dễ nhìn
            dgvKhoThuoc.Columns[0].Width = 200;
            dgvKhoThuoc.Columns[1].Width = 150;

            // --- THÊM TÍNH NĂNG PLUGIN ---
            // Gọi hàm tự động tạo nút Plugin trên Form2
            TaoNutGoiPlugin();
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

        // ==============================================================
        // PHẦN CODE TÍCH HỢP PLUGIN
        // ==============================================================
        private void TaoNutGoiPlugin()
        {
            Button btnPlugin = new Button();
            btnPlugin.Text = "Xuất Excel (Plugin)";
            // Căn tọa độ nằm dưới nút Xóa Thuốc
            btnPlugin.Location = new Point(btnXoaThuoc.Location.X, btnXoaThuoc.Location.Y + 45);
            btnPlugin.Size = btnXoaThuoc.Size;
            btnPlugin.FlatStyle = FlatStyle.Flat;
            btnPlugin.BackColor = Color.LightYellow;
            btnPlugin.Click += BtnPlugin_Click;

            this.Controls.Add(btnPlugin);
        }

        private void BtnPlugin_Click(object sender, EventArgs e)
        {
            string pluginPath = Path.Combine(Application.StartupPath, "Plugins");
            if (!Directory.Exists(pluginPath))
            {
                MessageBox.Show("Chưa có thư mục 'Plugins' trong bin/Debug. Vui lòng tạo và bỏ file DLL vào đó.", "Thông báo");
                return;
            }

            string[] dllFiles = Directory.GetFiles(pluginPath, "*.dll");
            if (dllFiles.Length == 0)
            {
                MessageBox.Show("Không tìm thấy Plugin nào trong thư mục Plugins.", "Thông báo");
                return;
            }

            bool isRun = false;
            foreach (string file in dllFiles)
            {
                try
                {
                    Assembly assembly = Assembly.LoadFrom(file);
                    foreach (Type type in assembly.GetTypes())
                    {
                        // Kiểm tra class có interface IPlugin không
                        if (type.GetInterface("IPlugin") != null)
                        {
                            dynamic plugin = Activator.CreateInstance(type);
                            plugin.Execute(this); // Gọi plugin chạy
                            isRun = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi load Plugin: " + ex.Message);
                }
            }

            if (!isRun) MessageBox.Show("Các file DLL trong thư mục Plugins không hợp lệ.");
        }

        // Hàm này cho phép file Plugin DLL lấy được dữ liệu bảng thuốc
        public DataGridView LayDuLieuBangThuoc()
        {
            return dgvKhoThuoc;
        }
    }
}
