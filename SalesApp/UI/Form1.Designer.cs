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
            this.chkVip = new System.Windows.Forms.CheckBox();
            this.chkFestival = new System.Windows.Forms.CheckBox();
            this.btnBaoCao = new System.Windows.Forms.Button();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.lblAppTitle1 = new System.Windows.Forms.Label();
            this.lblAppTitle2 = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlLeft.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblChonThuoc
            // 
            this.lblChonThuoc.AutoSize = true;
            this.lblChonThuoc.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblChonThuoc.ForeColor = System.Drawing.Color.Black;
            this.lblChonThuoc.Location = new System.Drawing.Point(93, 40);
            this.lblChonThuoc.Name = "lblChonThuoc";
            this.lblChonThuoc.Size = new System.Drawing.Size(104, 23);
            this.lblChonThuoc.TabIndex = 0;
            this.lblChonThuoc.Text = "Chọn Thuốc";
            // 
            // cboChonThuoc
            // 
            this.cboChonThuoc.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cboChonThuoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChonThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboChonThuoc.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cboChonThuoc.FormattingEnabled = true;
            this.cboChonThuoc.Location = new System.Drawing.Point(95, 75);
            this.cboChonThuoc.Name = "cboChonThuoc";
            this.cboChonThuoc.Size = new System.Drawing.Size(350, 31);
            this.cboChonThuoc.TabIndex = 1;
            // 
            // btnThemThuoc
            // 
            this.btnThemThuoc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnThemThuoc.FlatAppearance.BorderSize = 0;
            this.btnThemThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemThuoc.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnThemThuoc.ForeColor = System.Drawing.Color.White;
            this.btnThemThuoc.Location = new System.Drawing.Point(464, 70);
            this.btnThemThuoc.Name = "btnThemThuoc";
            this.btnThemThuoc.Size = new System.Drawing.Size(145, 40);
            this.btnThemThuoc.TabIndex = 3;
            this.btnThemThuoc.Text = "Thêm Vào Đơn";
            this.btnThemThuoc.UseVisualStyleBackColor = false;
            this.btnThemThuoc.Click += new System.EventHandler(this.btnThemThuoc_Click);
            // 
            // btnXuatDonThuoc
            // 
            this.btnXuatDonThuoc.BackColor = System.Drawing.Color.White;
            this.btnXuatDonThuoc.FlatAppearance.BorderSize = 0;
            this.btnXuatDonThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatDonThuoc.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnXuatDonThuoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnXuatDonThuoc.Location = new System.Drawing.Point(36, 474);
            this.btnXuatDonThuoc.Name = "btnXuatDonThuoc";
            this.btnXuatDonThuoc.Size = new System.Drawing.Size(250, 50);
            this.btnXuatDonThuoc.TabIndex = 4;
            this.btnXuatDonThuoc.Text = "Xuất Đơn Thuốc";
            this.btnXuatDonThuoc.UseVisualStyleBackColor = false;
            this.btnXuatDonThuoc.Click += new System.EventHandler(this.btnXuatDonThuoc_Click);
            // 
            // lblGiaThuoc
            // 
            this.lblGiaThuoc.AutoSize = true;
            this.lblGiaThuoc.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblGiaThuoc.ForeColor = System.Drawing.Color.White;
            this.lblGiaThuoc.Location = new System.Drawing.Point(12, 355);
            this.lblGiaThuoc.Name = "lblGiaThuoc";
            this.lblGiaThuoc.Size = new System.Drawing.Size(133, 28);
            this.lblGiaThuoc.TabIndex = 5;
            this.lblGiaThuoc.Text = "Tổng: 0 VNĐ";
            // 
            // lstDanhSachThuoc
            // 
            this.lstDanhSachThuoc.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lstDanhSachThuoc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstDanhSachThuoc.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lstDanhSachThuoc.FormattingEnabled = true;
            this.lstDanhSachThuoc.ItemHeight = 23;
            this.lstDanhSachThuoc.Location = new System.Drawing.Point(91, 130);
            this.lstDanhSachThuoc.Name = "lstDanhSachThuoc";
            this.lstDanhSachThuoc.Size = new System.Drawing.Size(516, 207);
            this.lstDanhSachThuoc.TabIndex = 2;
            // 
            // btnMoKhoThuoc
            // 
            this.btnMoKhoThuoc.BackColor = System.Drawing.Color.Gainsboro;
            this.btnMoKhoThuoc.FlatAppearance.BorderSize = 0;
            this.btnMoKhoThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoKhoThuoc.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnMoKhoThuoc.ForeColor = System.Drawing.Color.DimGray;
            this.btnMoKhoThuoc.Location = new System.Drawing.Point(97, 460);
            this.btnMoKhoThuoc.Name = "btnMoKhoThuoc";
            this.btnMoKhoThuoc.Size = new System.Drawing.Size(200, 45);
            this.btnMoKhoThuoc.TabIndex = 6;
            this.btnMoKhoThuoc.Text = "Quản Lý Kho Thuốc";
            this.btnMoKhoThuoc.UseVisualStyleBackColor = false;
            this.btnMoKhoThuoc.Click += new System.EventHandler(this.btnMoKhoThuoc_Click);
            // 
            // chkVip
            // 
            this.chkVip.AutoSize = true;
            this.chkVip.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.chkVip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.chkVip.Location = new System.Drawing.Point(92, 355);
            this.chkVip.Name = "chkVip";
            this.chkVip.Size = new System.Drawing.Size(265, 27);
            this.chkVip.TabIndex = 7;
            this.chkVip.Text = "Plugin: Khách hàng VIP (-10%)";
            this.chkVip.UseVisualStyleBackColor = true;
            this.chkVip.CheckedChanged += new System.EventHandler(this.CheckBoxPlugin_CheckedChanged);
            // 
            // chkFestival
            // 
            this.chkFestival.AutoSize = true;
            this.chkFestival.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.chkFestival.Location = new System.Drawing.Point(94, 388);
            this.chkFestival.Name = "chkFestival";
            this.chkFestival.Size = new System.Drawing.Size(199, 20);
            this.chkFestival.TabIndex = 8;
            this.chkFestival.Text = "Plugin: Giảm giá Lễ hội (-5%)";
            this.chkFestival.UseVisualStyleBackColor = true;
            this.chkFestival.CheckedChanged += new System.EventHandler(this.CheckBoxPlugin_CheckedChanged);
            // 
            // btnBaoCao
            // 
            this.btnBaoCao.BackColor = System.Drawing.Color.Gainsboro;
            this.btnBaoCao.FlatAppearance.BorderSize = 0;
            this.btnBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBaoCao.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnBaoCao.ForeColor = System.Drawing.Color.DimGray;
            this.btnBaoCao.Location = new System.Drawing.Point(387, 460);
            this.btnBaoCao.Name = "btnBaoCao";
            this.btnBaoCao.Size = new System.Drawing.Size(200, 45);
            this.btnBaoCao.TabIndex = 9;
            this.btnBaoCao.Text = "Xem Báo Cáo";
            this.btnBaoCao.UseVisualStyleBackColor = false;
            this.btnBaoCao.Click += new System.EventHandler(this.btnBaoCao_Click);
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.pnlLeft.Controls.Add(this.lblAppTitle1);
            this.pnlLeft.Controls.Add(this.lblAppTitle2);
            this.pnlLeft.Controls.Add(this.lblGiaThuoc);
            this.pnlLeft.Controls.Add(this.btnXuatDonThuoc);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(350, 565);
            this.pnlLeft.TabIndex = 0;
            // 
            // lblAppTitle1
            // 
            this.lblAppTitle1.AutoSize = true;
            this.lblAppTitle1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblAppTitle1.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle1.Location = new System.Drawing.Point(28, 60);
            this.lblAppTitle1.Name = "lblAppTitle1";
            this.lblAppTitle1.Size = new System.Drawing.Size(195, 54);
            this.lblAppTitle1.TabIndex = 1;
            this.lblAppTitle1.Text = "QUẢN LÝ";
            // 
            // lblAppTitle2
            // 
            this.lblAppTitle2.AutoSize = true;
            this.lblAppTitle2.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblAppTitle2.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle2.Location = new System.Drawing.Point(18, 114);
            this.lblAppTitle2.Name = "lblAppTitle2";
            this.lblAppTitle2.Size = new System.Drawing.Size(239, 54);
            this.lblAppTitle2.TabIndex = 2;
            this.lblAppTitle2.Text = "BÁN HÀNG";
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Controls.Add(this.lblChonThuoc);
            this.pnlRight.Controls.Add(this.cboChonThuoc);
            this.pnlRight.Controls.Add(this.btnThemThuoc);
            this.pnlRight.Controls.Add(this.lstDanhSachThuoc);
            this.pnlRight.Controls.Add(this.chkVip);
            this.pnlRight.Controls.Add(this.chkFestival);
            this.pnlRight.Controls.Add(this.btnMoKhoThuoc);
            this.pnlRight.Controls.Add(this.btnBaoCao);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(350, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(635, 565);
            this.pnlRight.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(985, 565);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ Thống Quản Lý Tiệm Thuốc";
            this.Activated += new System.EventHandler(this.Form1_Activated);
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            this.pnlRight.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblChonThuoc;
        private System.Windows.Forms.ComboBox cboChonThuoc;
        private System.Windows.Forms.Button btnThemThuoc;
        private System.Windows.Forms.Button btnXuatDonThuoc;
        private System.Windows.Forms.Label lblGiaThuoc;
        private System.Windows.Forms.ListBox lstDanhSachThuoc;
        private System.Windows.Forms.Button btnMoKhoThuoc;
        private System.Windows.Forms.CheckBox chkVip;
        private System.Windows.Forms.CheckBox chkFestival;
        private System.Windows.Forms.Button btnBaoCao;

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblAppTitle1;
        private System.Windows.Forms.Label lblAppTitle2;
    }
}