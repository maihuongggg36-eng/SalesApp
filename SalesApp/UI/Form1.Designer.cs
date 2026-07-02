namespace SalesApp.UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblChonThuoc = new System.Windows.Forms.Label();
            this.cboChonThuoc = new System.Windows.Forms.ComboBox();
            this.btnThemThuoc = new System.Windows.Forms.Button();
            this.btnXuatDonThuoc = new System.Windows.Forms.Button();
            this.lblGiaThuoc = new System.Windows.Forms.Label();
            this.lstDanhSachThuoc = new System.Windows.Forms.ListBox();
            this.btnMoKhoThuoc = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // 
            // lblChonThuoc
            // 
            this.lblChonThuoc.AutoSize = true;
            this.lblChonThuoc.ForeColor = System.Drawing.Color.Black;
            this.lblChonThuoc.Location = new System.Drawing.Point(30, 25);
            this.lblChonThuoc.Name = "lblChonThuoc";
            this.lblChonThuoc.Size = new System.Drawing.Size(74, 15);
            this.lblChonThuoc.TabIndex = 0;
            this.lblChonThuoc.Text = "Chọn Thuốc:";

            // 
            // cboChonThuoc
            // 
            this.cboChonThuoc.BackColor = System.Drawing.Color.White;
            this.cboChonThuoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChonThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboChonThuoc.ForeColor = System.Drawing.Color.Black;
            this.cboChonThuoc.Location = new System.Drawing.Point(110, 22);
            this.cboChonThuoc.Name = "cboChonThuoc";
            this.cboChonThuoc.Size = new System.Drawing.Size(240, 23);
            this.cboChonThuoc.TabIndex = 1;

            // 
            // lstDanhSachThuoc
            // 
            this.lstDanhSachThuoc.BackColor = System.Drawing.Color.White;
            this.lstDanhSachThuoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstDanhSachThuoc.ForeColor = System.Drawing.Color.Black;
            this.lstDanhSachThuoc.FormattingEnabled = true;
            this.lstDanhSachThuoc.ItemHeight = 15;
            this.lstDanhSachThuoc.Location = new System.Drawing.Point(30, 60);
            this.lstDanhSachThuoc.Name = "lstDanhSachThuoc";
            this.lstDanhSachThuoc.Size = new System.Drawing.Size(320, 107);
            this.lstDanhSachThuoc.TabIndex = 2;

            // 
            // btnThemThuoc
            // 
            this.btnThemThuoc.BackColor = System.Drawing.Color.White;
            this.btnThemThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemThuoc.ForeColor = System.Drawing.Color.Black;
            this.btnThemThuoc.Location = new System.Drawing.Point(30, 180);
            this.btnThemThuoc.Name = "btnThemThuoc";
            this.btnThemThuoc.Size = new System.Drawing.Size(150, 40);
            this.btnThemThuoc.TabIndex = 3;
            this.btnThemThuoc.Text = "Thêm Vào Đơn";
            this.btnThemThuoc.UseVisualStyleBackColor = false;
            this.btnThemThuoc.Click += new System.EventHandler(this.btnThemThuoc_Click);

            // 
            // btnXuatDonThuoc
            // 
            this.btnXuatDonThuoc.BackColor = System.Drawing.Color.White;
            this.btnXuatDonThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatDonThuoc.ForeColor = System.Drawing.Color.Black;
            this.btnXuatDonThuoc.Location = new System.Drawing.Point(200, 180);
            this.btnXuatDonThuoc.Name = "btnXuatDonThuoc";
            this.btnXuatDonThuoc.Size = new System.Drawing.Size(150, 40);
            this.btnXuatDonThuoc.TabIndex = 4;
            this.btnXuatDonThuoc.Text = "Xuất Đơn Thuốc";
            this.btnXuatDonThuoc.UseVisualStyleBackColor = false;
            this.btnXuatDonThuoc.Click += new System.EventHandler(this.btnXuatDonThuoc_Click);

            // 
            // lblGiaThuoc
            // 
            this.lblGiaThuoc.AutoSize = true;
            this.lblGiaThuoc.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblGiaThuoc.ForeColor = System.Drawing.Color.Black;
            this.lblGiaThuoc.Location = new System.Drawing.Point(30, 235);
            this.lblGiaThuoc.Name = "lblGiaThuoc";
            this.lblGiaThuoc.Size = new System.Drawing.Size(185, 19);
            this.lblGiaThuoc.TabIndex = 5;
            this.lblGiaThuoc.Text = "Tổng Giá Thuốc: 0 VNĐ";

            // 
            // btnMoKhoThuoc
            // 
            this.btnMoKhoThuoc.BackColor = System.Drawing.Color.White;
            this.btnMoKhoThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoKhoThuoc.ForeColor = System.Drawing.Color.Black;
            this.btnMoKhoThuoc.Location = new System.Drawing.Point(30, 275);
            this.btnMoKhoThuoc.Name = "btnMoKhoThuoc";
            this.btnMoKhoThuoc.Size = new System.Drawing.Size(320, 35);
            this.btnMoKhoThuoc.TabIndex = 6;
            this.btnMoKhoThuoc.Text = "Quản Lý Kho Thuốc";
            this.btnMoKhoThuoc.UseVisualStyleBackColor = false;
            this.btnMoKhoThuoc.Click += new System.EventHandler(this.btnMoKhoThuoc_Click);

            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(390, 340);
            this.Controls.Add(this.btnMoKhoThuoc);
            this.Controls.Add(this.lblGiaThuoc);
            this.Controls.Add(this.btnXuatDonThuoc);
            this.Controls.Add(this.btnThemThuoc);
            this.Controls.Add(this.lstDanhSachThuoc);
            this.Controls.Add(this.cboChonThuoc);
            this.Controls.Add(this.lblChonThuoc);
            this.Name = "Form1";
            this.Text = "Hệ Thống Quản Lý Tiệm Thuốc";
            this.Activated += new System.EventHandler(this.Form1_Activated);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblChonThuoc;
        private System.Windows.Forms.ComboBox cboChonThuoc;
        private System.Windows.Forms.Button btnThemThuoc;
        private System.Windows.Forms.Button btnXuatDonThuoc;
        private System.Windows.Forms.Label lblGiaThuoc;
        private System.Windows.Forms.ListBox lstDanhSachThuoc;
        private System.Windows.Forms.Button btnMoKhoThuoc;
    }
}