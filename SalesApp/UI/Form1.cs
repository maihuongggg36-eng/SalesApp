using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SalesApp.Plugins;

namespace SalesApp.UI
{
    public partial class Form1 : Form
    {
        // Kho thuốc chung dùng làm dữ liệu dự phòng nếu mất kết nối SQL
        public static Dictionary<string, decimal> KhoThuocChung = new Dictionary<string, decimal>();

        // THÊM MỚI: Biến static (toàn cục) lưu trữ doanh thu theo từng ngày
        public static Dictionary<string, decimal> DoanhThuTheoNgay = new Dictionary<string, decimal>();

        private List<decimal> danhSachGiaThuocTrongDon = new List<decimal>();

        public Form1()
        {
            InitializeComponent();
            ApplyBlackAndWhiteTheme();
            LoadDuLieu();
        }

        private void ApplyBlackAndWhiteTheme()
        {
            this.BackColor = Color.White;
            this.ForeColor = Color.Black;

            foreach (Control ctrl in this.Controls)
            {
                ctrl.BackColor = Color.White;
                ctrl.ForeColor = Color.Black;

                if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderColor = Color.Black;
                    btn.FlatAppearance.BorderSize = 1;
                }
            }
        }

        private void LoadDuLieu()
        {
            cboChonThuoc.Items.Clear();

            // YÊU CẦU ĐỀ THI: Tích hợp Cơ sở dữ liệu (CSDL)
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper();
                DataTable dt = dbHelper.GetAllProducts();

                if (dt != null && dt.Rows.Count > 0)
                {
                    // Nếu kết nối CSDL thành công, lấy dữ liệu từ SQL
                    foreach (DataRow row in dt.Rows)
                    {
                        string ten = row["ProductName"].ToString();
                        decimal gia = Convert.ToDecimal(row["Price"]);
                        cboChonThuoc.Items.Add(new ThuocItem(ten, gia));
                        if (!KhoThuocChung.ContainsKey(ten)) KhoThuocChung.Add(ten, gia);
                    }
                }
                else
                {
                    LoadDuLieuDuPhong(); // Fallback nếu bảng trống
                }
            }
            catch
            {
                // Nếu lỗi kết nối CSDL (chưa tạo DB), tự động dùng dữ liệu giả lập để không bị crash
                LoadDuLieuDuPhong();
            }

            if (cboChonThuoc.Items.Count > 0)
                cboChonThuoc.SelectedIndex = 0;
        }

        private void LoadDuLieuDuPhong()
        {
            if (KhoThuocChung.Count == 0)
            {
                KhoThuocChung.Add("Panadol Extra", 180000m);
                KhoThuocChung.Add("Decolgen", 90000m);
                KhoThuocChung.Add("Vitamin C 500mg", 40000m);
                KhoThuocChung.Add("Thuốc ho Bảo Thanh", 45000m);
            }

            foreach (var item in KhoThuocChung)
            {
                cboChonThuoc.Items.Add(new ThuocItem(item.Key, item.Value));
            }
        }

        private void btnThemThuoc_Click(object sender, EventArgs e)
        {
            if (cboChonThuoc.SelectedItem is ThuocItem selectedThuoc)
            {
                lstDanhSachThuoc.Items.Add($"{selectedThuoc.TenThuoc} - {selectedThuoc.GiaThuoc:N0} VNĐ");
                danhSachGiaThuocTrongDon.Add(selectedThuoc.GiaThuoc);
                TinhTongTien();
            }
        }

        // Sự kiện khi tích chọn các Checkbox Plugin
        private void CheckBoxPlugin_CheckedChanged(object sender, EventArgs e)
        {
            TinhTongTien();
        }

        private void TinhTongTien()
        {
            decimal tongTienGoc = 0m;
            foreach (decimal gia in danhSachGiaThuocTrongDon)
            {
                tongTienGoc += gia;
            }

            decimal tongTienPhaiTra = tongTienGoc;

            // YÊU CẦU ĐỀ THI: Tích hợp Plugin (Giảm giá)
            // 1. Áp dụng Plugin Lễ Hội (Trừ đi tiền giảm)
            if (chkFestival != null && chkFestival.Checked)
            {
                IDiscountPlugin festivalPlugin = new FestivalDiscountPlugin();
                decimal tienDuocGiam = festivalPlugin.CalculateDiscount(tongTienGoc);
                tongTienPhaiTra = tongTienPhaiTra - tienDuocGiam;
            }

            // 2. Áp dụng Plugin VIP (Tính theo giá sau chiết khấu)
            if (chkVip != null && chkVip.Checked)
            {
                IDiscountPlugin vipPlugin = new VipCustomerPlugin();
                tongTienPhaiTra = vipPlugin.CalculateDiscount(tongTienPhaiTra);
            }

            lblGiaThuoc.Text = $"Tổng Giá Thuốc: {tongTienPhaiTra:N0} VNĐ";
        }

        // YÊU CẦU ĐỀ THI: Tích hợp Plugin (Báo cáo)
        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            IReportPlugin reportPlugin = new RevenueReportPlugin();
            reportPlugin.GenerateReport();
        }

        private void btnXuatDonThuoc_Click(object sender, EventArgs e)
        {
            if (danhSachGiaThuocTrongDon.Count == 0)
            {
                MessageBox.Show("Đơn thuốc hiện đang trống! Hãy thêm thuốc trước khi xuất.",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // TÍNH TOÁN VÀ LƯU DOANH THU THỰC TẾ TRƯỚC KHI XÓA ĐƠN
            decimal tongTienDonHang = 0m;
            foreach (decimal gia in danhSachGiaThuocTrongDon) tongTienDonHang += gia;

            if (chkFestival != null && chkFestival.Checked)
                tongTienDonHang -= new FestivalDiscountPlugin().CalculateDiscount(tongTienDonHang);

            if (chkVip != null && chkVip.Checked)
                tongTienDonHang = new VipCustomerPlugin().CalculateDiscount(tongTienDonHang);

            // Ghi nhận doanh thu vào biến tĩnh của hệ thống theo ngày hôm nay
            string ngayHienTai = DateTime.Now.ToString("dd/MM/yyyy");
            if (DoanhThuTheoNgay.ContainsKey(ngayHienTai))
                DoanhThuTheoNgay[ngayHienTai] += tongTienDonHang;
            else
                DoanhThuTheoNgay.Add(ngayHienTai, tongTienDonHang);

            MessageBox.Show($"Xuất đơn thuốc thành công!\nDoanh thu ghi nhận: {tongTienDonHang:N0} VNĐ",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Reset UI sau khi xuất đơn
            lstDanhSachThuoc.Items.Clear();
            danhSachGiaThuocTrongDon.Clear();
            if (chkVip != null) chkVip.Checked = false;
            if (chkFestival != null) chkFestival.Checked = false;
            TinhTongTien();
        }

        private void btnMoKhoThuoc_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.ShowDialog();

            // Cập nhật lại list combobox từ KhoThuocChung sau khi đóng Form2
            cboChonThuoc.Items.Clear();
            foreach (var item in KhoThuocChung)
            {
                cboChonThuoc.Items.Add(new ThuocItem(item.Key, item.Value));
            }
            if (cboChonThuoc.Items.Count > 0) cboChonThuoc.SelectedIndex = 0;
        }

        private void Form1_Activated(object sender, EventArgs e)
        {
        }
    }

    public class ThuocItem
    {
        public string TenThuoc { get; set; }
        public decimal GiaThuoc { get; set; }

        public ThuocItem(string ten, decimal gia)
        {
            TenThuoc = ten;
            GiaThuoc = gia;
        }

        public override string ToString()
        {
            return $"{TenThuoc} - {GiaThuoc:N0} VNĐ";
        }
    }
}