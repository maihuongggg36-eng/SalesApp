using System;
using System.Drawing;
using System.Windows.Forms;
using SalesApp;

public partial class Form1 : Form
{
    private DataGridView dgvProducts;
    private Label lblTitle;
    private DatabaseHelper dbHelper;

    public Form1()
    {
        // Phần thiết kế Giao diện (Thường nằm ở file .Designer.cs)
        this.Text = "Ứng dụng bán hàng - Danh sách sản phẩm";
        this.Size = new Size(500, 300);

        lblTitle = new Label() { Text = "Kích đúp vào sản phẩm để mua hàng", Location = new Point(10, 10), AutoSize = true };
        dgvProducts = new DataGridView() { Location = new Point(10, 40), Size = new Size(460, 200), SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true };

        this.Controls.Add(lblTitle);
        this.Controls.Add(dgvProducts);

        // Khởi tạo Logic
        dbHelper = new DatabaseHelper();
        LoadData();

        // Sự kiện tích hợp giao diện (Chuyển dữ liệu sang Form 2)
        dgvProducts.CellDoubleClick += DgvProducts_CellDoubleClick;
    }

    private void LoadData()
    {
        dgvProducts.DataSource = dbHelper.GetAllProducts();
    }

    private void DgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            // Lấy dữ liệu từ dòng được chọn
            string productName = dgvProducts.Rows[e.RowIndex].Cells["ProductName"].Value.ToString();
            decimal price = Convert.ToDecimal(dgvProducts.Rows[e.RowIndex].Cells["Price"].Value);

            // TÍCH HỢP GIAO DIỆN: Truyền dữ liệu từ Form 1 sang Form 2
            Form2 frmOrder = new Form2(productName, price);
            frmOrder.ShowDialog();
        }
    }
}