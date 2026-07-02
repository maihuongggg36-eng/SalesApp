using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SalesApp.Plugins;

namespace SalesApp.UI
{
    public partial class Form1 : Form
    {
        public static Dictionary<string, decimal> KhoThuocChung = new Dictionary<string, decimal>();
        private List<decimal> danhSachGiaThuocTrongDon = new List<decimal>();

        // Khai báo trực tiếp các biến giao diện để dập tắt lỗi CS0103
        private ComboBox cmbThuoc;
        private ListBox lstDonThuoc;
        private CheckBox chkGiamGia;
        private Label lblTongGia;

        public Form1()
        {
            InitializeComponent();

            // Hàm mới: Tự động tìm và liên kết công cụ trên giao diện vào mã code
            LienKetGiaoDienTuDong();

            // Cấu hình giao diện chuẩn: nền trắng, chữ đen, viền đen (không dùng màu xám)
            ApplyBlackAndWhiteTheme();

            KhoiTaoDuLieuMau();
        }

        private void LienKetGiaoDienTuDong()
        {
            // Quét toàn bộ các công cụ bạn đã kéo thả trên Form để tự động gán vào biến tương ứng
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is ComboBox cb)
                {
                    cmbThuoc = cb;
                }
                else if (ctrl is ListBox lb)
                {
                    lstDonThuoc = lb;
                }
                else if (ctrl is CheckBox chk)
                {
                    chkGiamGia = chk;
                    // Tự động gắn sự kiện tính tiền khi tích chọn giảm giá
                    chkGiamGia.CheckedChanged -= chkGiamGia_CheckedChanged;
                    chkGiamGia.CheckedChanged += chkGiamGia_CheckedChanged;
                }
                else if (ctrl is Label lbl && (lbl.Text.Contains("Tổng") || lbl.Text.Contains("VNĐ") || lbl.Text.Contains("0")))
                {
                    lblTongGia = lbl;
                }
            }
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

        private void KhoiTaoDuLieuMau()
        {
            if (KhoThuocChung.Count == 0)
            {
                KhoThuocChung.Add("Paracetamol 500mg", 35000m);
                KhoThuocChung.Add("Amoxicillin 250mg", 45000m);
                KhoThuocChung.Add("Vitamin C", 20000m);
            }

            if (cmbThuoc != null)
            {
                cmbThuoc.Items.Clear();
                foreach (var item in KhoThuocChung)
                {
                    cmbThuoc.Items.Add(new ThuocItem(item.Key, item.Value));
                }

                if (cmbThuoc.Items.Count > 0)
                    cmbThuoc.SelectedIndex = 0;
            }
        }

        private void btnThemThuoc_Click(object sender, EventArgs e)
        {
            if (cmbThuoc != null && lstDonThuoc != null && cmbThuoc.SelectedItem is ThuocItem selectedThuoc)
            {
                lstDonThuoc.Items.Add($"{selectedThuoc.TenThuoc} - {selectedThuoc.GiaThuoc:N0} VNĐ");
                danhSachGiaThuocTrongDon.Add(selectedThuoc.GiaThuoc);
                TinhTongTien();
            }
        }

        private void chkGiamGia_CheckedChanged(object sender, EventArgs e)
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

            if (chkGiamGia != null && chkGiamGia.Checked)
            {
                IDiscountPlugin discountPlugin = new FestivalDiscountPlugin();
                decimal tienDuocGiam = discountPlugin.CalculateDiscount(tongTienGoc);
                tongTienPhaiTra = tongTienGoc - tienDuocGiam;
            }

            if (lblTongGia != null)
            {
                lblTongGia.Text = $"Tổng Giá Thuốc: {tongTienPhaiTra:N0} VNĐ";
            }
        }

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

            MessageBox.Show("Xuất đơn thuốc thành công!",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (lstDonThuoc != null) lstDonThuoc.Items.Clear();
            danhSachGiaThuocTrongDon.Clear();
            if (chkGiamGia != null) chkGiamGia.Checked = false;
            TinhTongTien();
        }

        private void btnMoKhoThuoc_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.ShowDialog();
            KhoiTaoDuLieuMau();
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