using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SalesApp.UI
{
    public partial class Form1 : Form
    {
        private decimal tongGiaThuoc = 0;

        // Tạo một kho thuốc dùng chung (Mock Database) để cả Form 1 và Form 2 có thể truy cập
        public static Dictionary<string, decimal> KhoThuocChung = new Dictionary<string, decimal>();

        public Form1()
        {
            InitializeComponent();
            KhoiTaoDuLieuKho();
        }

        private void KhoiTaoDuLieuKho()
        {
            // Nạp một số loại thuốc cơ bản ban đầu nếu kho đang trống
            if (KhoThuocChung.Count == 0)
            {
                KhoThuocChung.Add("Paracetamol 500mg", 35000);
                KhoThuocChung.Add("Amoxicillin 250mg", 45000);
                KhoThuocChung.Add("Vitamin C", 20000);
            }
        }

        // Sự kiện này chạy mỗi khi Form 1 được hiện lên (bao gồm cả khi vừa đóng Form 2)
        private void Form1_Activated(object sender, EventArgs e)
        {
            // Làm mới lại danh sách ComboBox để cập nhật thuốc mới nếu có thêm từ Form 2
            cboChonThuoc.Items.Clear();
            foreach (var thuoc in KhoThuocChung)
            {
                cboChonThuoc.Items.Add($"{thuoc.Key} - {thuoc.Value:N0} VNĐ");
            }

            if (cboChonThuoc.Items.Count > 0)
            {
                cboChonThuoc.SelectedIndex = 0;
            }
        }

        private void btnThemThuoc_Click(object sender, EventArgs e)
        {
            if (cboChonThuoc.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn một loại thuốc từ danh sách!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy chuỗi đã chọn và thêm vào đơn
            string luaChon = cboChonThuoc.SelectedItem.ToString();
            lstDanhSachThuoc.Items.Add(luaChon);

            // Bóc tách tên thuốc để dò giá trị trong kho chung
            string tenThuoc = luaChon.Split('-')[0].Trim();
            if (KhoThuocChung.ContainsKey(tenThuoc))
            {
                tongGiaThuoc += KhoThuocChung[tenThuoc];
            }

            CapNhatGiaThuoc();
        }

        private void btnXuatDonThuoc_Click(object sender, EventArgs e)
        {
            if (lstDanhSachThuoc.Items.Count == 0)
            {
                MessageBox.Show("Đơn thuốc hiện đang trống. Vui lòng thêm thuốc trước khi xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Đã xuất đơn thuốc thành công!\nTổng thanh toán: {tongGiaThuoc:N0} VNĐ", "Quản Lý Tiệm Thuốc", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Xóa trắng đơn hàng sau khi xuất
            lstDanhSachThuoc.Items.Clear();
            tongGiaThuoc = 0;
            CapNhatGiaThuoc();
        }

        private void CapNhatGiaThuoc()
        {
            lblGiaThuoc.Text = $"Tổng Giá Thuốc: {tongGiaThuoc:N0} VNĐ";
        }

        private void btnMoKhoThuoc_Click(object sender, EventArgs e)
        {
            Form2 formKhoThuoc = new Form2();
            formKhoThuoc.ShowDialog();
        }
    }
}