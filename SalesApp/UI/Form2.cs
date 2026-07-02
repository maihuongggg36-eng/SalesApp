using System;
using System.Drawing;
using System.Windows.Forms;
using SalesApp;

public partial class Form2 : Form
{
    private Label lblProduct, lblPrice, lblFinalPrice;
    private CheckBox chkVip;
    private Button btnThanhToan;

    private decimal originalPrice;
    private IDiscountPlugin activePlugin; // Chứa plugin đang sử dụng

    // Constructor nhận dữ liệu từ Form 1
    public Form2(string productName, decimal price)
    {
        this.Text = "Chi tiết Đơn hàng";
        this.Size = new Size(350, 250);
        this.originalPrice = price;

        // UI Setup
        lblProduct = new Label() { Text = "Sản phẩm: " + productName, Location = new Point(20, 20), AutoSize = true };
        lblPrice = new Label() { Text = "Giá gốc: " + price.ToString("N0") + " VNĐ", Location = new Point(20, 50), AutoSize = true };
        chkVip = new CheckBox() { Text = "Sử dụng Plugin giảm giá VIP (-10%)", Location = new Point(20, 80), AutoSize = true };
        lblFinalPrice = new Label() { Text = "Thành tiền: " + price.ToString("N0") + " VNĐ", Location = new Point(20, 120), AutoSize = true, ForeColor = Color.Red, Font = new Font(this.Font, FontStyle.Bold) };
        btnThanhToan = new Button() { Text = "Thanh toán", Location = new Point(120, 160), Size = new Size(100, 30) };

        this.Controls.Add(lblProduct);
        this.Controls.Add(lblPrice);
        this.Controls.Add(chkVip);
        this.Controls.Add(lblFinalPrice);
        this.Controls.Add(btnThanhToan);

        // Sự kiện
        chkVip.CheckedChanged += ChkVip_CheckedChanged;
        btnThanhToan.Click += (s, e) => { MessageBox.Show("Thanh toán thành công!", "Thông báo"); this.Close(); };
    }

    private void ChkVip_CheckedChanged(object sender, EventArgs e)
    {
        if (chkVip.Checked)
        {
            // LOAD PLUGIN: Nếu check, nạp plugin VIP
            activePlugin = new VipCustomerPlugin();
            decimal newPrice = activePlugin.CalculateDiscount(originalPrice);
            lblFinalPrice.Text = "Thành tiền: " + newPrice.ToString("N0") + " VNĐ";
        }
        else
        {
            // GỠ PLUGIN: Hủy plugin, trở về giá gốc
            activePlugin = null;
            lblFinalPrice.Text = "Thành tiền: " + originalPrice.ToString("N0") + " VNĐ";
        }
    }
}