namespace SalesApp.UI
{
    partial class Form2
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
            this.dgvKhoThuoc = new System.Windows.Forms.DataGridView();
            this.lblTenThuoc = new System.Windows.Forms.Label();
            this.txtTenThuoc = new System.Windows.Forms.TextBox();
            this.lblGiaThuoc = new System.Windows.Forms.Label();
            this.txtGiaThuoc = new System.Windows.Forms.TextBox();
            this.btnLuuThuoc = new System.Windows.Forms.Button();
            this.btnXoaThuoc = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhoThuoc)).BeginInit();
            this.SuspendLayout();

            // 
            // dgvKhoThuoc
            // 
            this.dgvKhoThuoc.BackgroundColor = System.Drawing.Color.White;
            this.dgvKhoThuoc.GridColor = System.Drawing.Color.Black;
            this.dgvKhoThuoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvKhoThuoc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKhoThuoc.Location = new System.Drawing.Point(30, 130);
            this.dgvKhoThuoc.Name = "dgvKhoThuoc";
            this.dgvKhoThuoc.Size = new System.Drawing.Size(420, 200);
            this.dgvKhoThuoc.TabIndex = 0;
            this.dgvKhoThuoc.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvKhoThuoc.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvKhoThuoc.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Black;
            this.dgvKhoThuoc.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;

            // 
            // lblTenThuoc
            // 
            this.lblTenThuoc.AutoSize = true;
            this.lblTenThuoc.ForeColor = System.Drawing.Color.Black;
            this.lblTenThuoc.Location = new System.Drawing.Point(30, 30);
            this.lblTenThuoc.Name = "lblTenThuoc";
            this.lblTenThuoc.Size = new System.Drawing.Size(66, 15);
            this.lblTenThuoc.TabIndex = 1;
            this.lblTenThuoc.Text = "Tên Thuốc:";

            // 
            // txtTenThuoc
            // 
            this.txtTenThuoc.BackColor = System.Drawing.Color.White;
            this.txtTenThuoc.ForeColor = System.Drawing.Color.Black;
            this.txtTenThuoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenThuoc.Location = new System.Drawing.Point(110, 27);
            this.txtTenThuoc.Name = "txtTenThuoc";
            this.txtTenThuoc.Size = new System.Drawing.Size(150, 23);
            this.txtTenThuoc.TabIndex = 2;

            // 
            // lblGiaThuoc
            // 
            this.lblGiaThuoc.AutoSize = true;
            this.lblGiaThuoc.ForeColor = System.Drawing.Color.Black;
            this.lblGiaThuoc.Location = new System.Drawing.Point(30, 70);
            this.lblGiaThuoc.Name = "lblGiaThuoc";
            this.lblGiaThuoc.Size = new System.Drawing.Size(63, 15);
            this.lblGiaThuoc.TabIndex = 3;
            this.lblGiaThuoc.Text = "Giá Thuốc:";

            // 
            // txtGiaThuoc
            // 
            this.txtGiaThuoc.BackColor = System.Drawing.Color.White;
            this.txtGiaThuoc.ForeColor = System.Drawing.Color.Black;
            this.txtGiaThuoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGiaThuoc.Location = new System.Drawing.Point(110, 67);
            this.txtGiaThuoc.Name = "txtGiaThuoc";
            this.txtGiaThuoc.Size = new System.Drawing.Size(150, 23);
            this.txtGiaThuoc.TabIndex = 4;

            // 
            // btnLuuThuoc
            // 
            this.btnLuuThuoc.BackColor = System.Drawing.Color.White;
            this.btnLuuThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuThuoc.ForeColor = System.Drawing.Color.Black;
            this.btnLuuThuoc.Location = new System.Drawing.Point(290, 25);
            this.btnLuuThuoc.Name = "btnLuuThuoc";
            this.btnLuuThuoc.Size = new System.Drawing.Size(160, 30);
            this.btnLuuThuoc.TabIndex = 5;
            this.btnLuuThuoc.Text = "Lưu Thuốc";
            this.btnLuuThuoc.UseVisualStyleBackColor = false;
            this.btnLuuThuoc.Click += new System.EventHandler(this.btnLuuThuoc_Click);

            // 
            // btnXoaThuoc
            // 
            this.btnXoaThuoc.BackColor = System.Drawing.Color.White;
            this.btnXoaThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaThuoc.ForeColor = System.Drawing.Color.Black;
            this.btnXoaThuoc.Location = new System.Drawing.Point(290, 65);
            this.btnXoaThuoc.Name = "btnXoaThuoc";
            this.btnXoaThuoc.Size = new System.Drawing.Size(160, 30);
            this.btnXoaThuoc.TabIndex = 6;
            this.btnXoaThuoc.Text = "Xóa Thuốc";
            this.btnXoaThuoc.UseVisualStyleBackColor = false;
            this.btnXoaThuoc.Click += new System.EventHandler(this.btnXoaThuoc_Click);

            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(480, 360);
            this.Controls.Add(this.btnXoaThuoc);
            this.Controls.Add(this.btnLuuThuoc);
            this.Controls.Add(this.txtGiaThuoc);
            this.Controls.Add(this.lblGiaThuoc);
            this.Controls.Add(this.txtTenThuoc);
            this.Controls.Add(this.lblTenThuoc);
            this.Controls.Add(this.dgvKhoThuoc);
            this.Name = "Form2";
            this.Text = "Quản Lý Kho Thuốc";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhoThuoc)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvKhoThuoc;
        private System.Windows.Forms.Label lblTenThuoc;
        private System.Windows.Forms.TextBox txtTenThuoc;
        private System.Windows.Forms.Label lblGiaThuoc;
        private System.Windows.Forms.TextBox txtGiaThuoc;
        private System.Windows.Forms.Button btnLuuThuoc;
        private System.Windows.Forms.Button btnXoaThuoc;
    }
}