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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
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
            this.dgvKhoThuoc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvKhoThuoc.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvKhoThuoc.GridColor = System.Drawing.Color.Black;
            this.dgvKhoThuoc.Location = new System.Drawing.Point(67, 113);
            this.dgvKhoThuoc.Name = "dgvKhoThuoc";
            this.dgvKhoThuoc.RowHeadersWidth = 51;
            this.dgvKhoThuoc.Size = new System.Drawing.Size(893, 328);
            this.dgvKhoThuoc.TabIndex = 0;
            // 
            // lblTenThuoc
            // 
            this.lblTenThuoc.AutoSize = true;
            this.lblTenThuoc.BackColor = System.Drawing.Color.White;
            this.lblTenThuoc.ForeColor = System.Drawing.Color.Black;
            this.lblTenThuoc.Location = new System.Drawing.Point(34, 32);
            this.lblTenThuoc.Name = "lblTenThuoc";
            this.lblTenThuoc.Size = new System.Drawing.Size(75, 16);
            this.lblTenThuoc.TabIndex = 1;
            this.lblTenThuoc.Text = "Tên Thuốc:";
            // 
            // txtTenThuoc
            // 
            this.txtTenThuoc.BackColor = System.Drawing.Color.White;
            this.txtTenThuoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenThuoc.ForeColor = System.Drawing.Color.Black;
            this.txtTenThuoc.Location = new System.Drawing.Point(172, 32);
            this.txtTenThuoc.Name = "txtTenThuoc";
            this.txtTenThuoc.Size = new System.Drawing.Size(374, 22);
            this.txtTenThuoc.TabIndex = 2;
            // 
            // lblGiaThuoc
            // 
            this.lblGiaThuoc.AutoSize = true;
            this.lblGiaThuoc.BackColor = System.Drawing.Color.White;
            this.lblGiaThuoc.ForeColor = System.Drawing.Color.Black;
            this.lblGiaThuoc.Location = new System.Drawing.Point(34, 75);
            this.lblGiaThuoc.Name = "lblGiaThuoc";
            this.lblGiaThuoc.Size = new System.Drawing.Size(72, 16);
            this.lblGiaThuoc.TabIndex = 3;
            this.lblGiaThuoc.Text = "Giá Thuốc:";
            // 
            // txtGiaThuoc
            // 
            this.txtGiaThuoc.BackColor = System.Drawing.Color.White;
            this.txtGiaThuoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGiaThuoc.ForeColor = System.Drawing.Color.Black;
            this.txtGiaThuoc.Location = new System.Drawing.Point(172, 73);
            this.txtGiaThuoc.Name = "txtGiaThuoc";
            this.txtGiaThuoc.Size = new System.Drawing.Size(374, 22);
            this.txtGiaThuoc.TabIndex = 4;
            // 
            // btnLuuThuoc
            // 
            this.btnLuuThuoc.BackColor = System.Drawing.Color.White;
            this.btnLuuThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuThuoc.ForeColor = System.Drawing.Color.Black;
            this.btnLuuThuoc.Location = new System.Drawing.Point(751, 24);
            this.btnLuuThuoc.Name = "btnLuuThuoc";
            this.btnLuuThuoc.Size = new System.Drawing.Size(183, 32);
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
            this.btnXoaThuoc.Location = new System.Drawing.Point(751, 65);
            this.btnXoaThuoc.Name = "btnXoaThuoc";
            this.btnXoaThuoc.Size = new System.Drawing.Size(183, 32);
            this.btnXoaThuoc.TabIndex = 6;
            this.btnXoaThuoc.Text = "Xóa Thuốc";
            this.btnXoaThuoc.UseVisualStyleBackColor = false;
            this.btnXoaThuoc.Click += new System.EventHandler(this.btnXoaThuoc_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1036, 505);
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