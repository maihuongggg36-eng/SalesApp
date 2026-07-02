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
            this.lblChonThuoc.BackColor = System.Drawing.Color.White;
            this.lblChonThuoc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblChonThuoc.ForeColor = System.Drawing.Color.Black;
            this.lblChonThuoc.Location = new System.Drawing.Point(34, 27);
            this.lblChonThuoc.Name = "lblChonThuoc";
            this.lblChonThuoc.Size = new System.Drawing.Size(96, 20);
            this.lblChonThuoc.TabIndex = 0;
            this.lblChonThuoc.Text = "Chọn Thuốc:";
            // 
            // cboChonThuoc
            // 
            this.cboChonThuoc.BackColor = System.Drawing.Color.White;
            this.cboChonThuoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChonThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboChonThuoc.ForeColor = System.Drawing.Color.Black;
            this.cboChonThuoc.Location = new System.Drawing.Point(182, 27);
            this.cboChonThuoc.Name = "cboChonThuoc";
            this.cboChonThuoc.Size = new System.Drawing.Size(455, 24);
            this.cboChonThuoc.TabIndex = 1;
            // 
            // btnThemThuoc
            // 
            this.btnThemThuoc.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnThemThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemThuoc.ForeColor = System.Drawing.Color.Black;
            this.btnThemThuoc.Location = new System.Drawing.Point(93, 293);
            this.btnThemThuoc.Name = "btnThemThuoc";
            this.btnThemThuoc.Size = new System.Drawing.Size(171, 43);
            this.btnThemThuoc.TabIndex = 3;
            this.btnThemThuoc.Text = "Thêm Vào Đơn";
            this.btnThemThuoc.UseVisualStyleBackColor = false;
            this.btnThemThuoc.Click += new System.EventHandler(this.btnThemThuoc_Click);
            // 
            // btnXuatDonThuoc
            // 
            this.btnXuatDonThuoc.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnXuatDonThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatDonThuoc.ForeColor = System.Drawing.Color.Black;
            this.btnXuatDonThuoc.Location = new System.Drawing.Point(490, 293);
            this.btnXuatDonThuoc.Name = "btnXuatDonThuoc";
            this.btnXuatDonThuoc.Size = new System.Drawing.Size(171, 43);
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
            this.lblGiaThuoc.Location = new System.Drawing.Point(30, 358);
            this.lblGiaThuoc.Name = "lblGiaThuoc";
            this.lblGiaThuoc.Size = new System.Drawing.Size(234, 24);
            this.lblGiaThuoc.TabIndex = 5;
            this.lblGiaThuoc.Text = "Tổng Giá Thuốc: 0 VNĐ";
            // 
            // lstDanhSachThuoc
            // 
            this.lstDanhSachThuoc.BackColor = System.Drawing.Color.White;
            this.lstDanhSachThuoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstDanhSachThuoc.ForeColor = System.Drawing.Color.Black;
            this.lstDanhSachThuoc.FormattingEnabled = true;
            this.lstDanhSachThuoc.ItemHeight = 16;
            this.lstDanhSachThuoc.Location = new System.Drawing.Point(38, 78);
            this.lstDanhSachThuoc.Name = "lstDanhSachThuoc";
            this.lstDanhSachThuoc.Size = new System.Drawing.Size(711, 194);
            this.lstDanhSachThuoc.TabIndex = 2;
            // 
            // btnMoKhoThuoc
            // 
            this.btnMoKhoThuoc.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnMoKhoThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoKhoThuoc.ForeColor = System.Drawing.Color.Black;
            this.btnMoKhoThuoc.Location = new System.Drawing.Point(198, 398);
            this.btnMoKhoThuoc.Name = "btnMoKhoThuoc";
            this.btnMoKhoThuoc.Size = new System.Drawing.Size(366, 37);
            this.btnMoKhoThuoc.TabIndex = 6;
            this.btnMoKhoThuoc.Text = "Quản Lý Kho Thuốc";
            this.btnMoKhoThuoc.UseVisualStyleBackColor = false;
            this.btnMoKhoThuoc.Click += new System.EventHandler(this.btnMoKhoThuoc_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(794, 467);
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