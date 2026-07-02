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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvKhoThuoc = new System.Windows.Forms.DataGridView();
            this.lblTenThuoc = new System.Windows.Forms.Label();
            this.txtTenThuoc = new System.Windows.Forms.TextBox();
            this.lblGiaThuoc = new System.Windows.Forms.Label();
            this.txtGiaThuoc = new System.Windows.Forms.TextBox();
            this.btnLuuThuoc = new System.Windows.Forms.Button();
            this.btnXoaThuoc = new System.Windows.Forms.Button();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.lblAppTitle1 = new System.Windows.Forms.Label();
            this.lblAppTitle2 = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvKhoThuoc)).BeginInit();
            this.pnlLeft.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlLeft (Mảng xanh)
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.pnlLeft.Controls.Add(this.lblAppTitle1);
            this.pnlLeft.Controls.Add(this.lblAppTitle2);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(250, 550);
            this.pnlLeft.TabIndex = 0;
            // 
            // lblAppTitle1
            // 
            this.lblAppTitle1.AutoSize = true;
            this.lblAppTitle1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblAppTitle1.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle1.Location = new System.Drawing.Point(12, 60);
            this.lblAppTitle1.Name = "lblAppTitle1";
            this.lblAppTitle1.Size = new System.Drawing.Size(206, 54);
            this.lblAppTitle1.TabIndex = 1;
            this.lblAppTitle1.Text = "QUẢN LÝ";
            // 
            // lblAppTitle2
            //
            this.lblAppTitle2.AutoSize = true;
            this.lblAppTitle2.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblAppTitle2.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle2.Location = new System.Drawing.Point(12, 114);
            this.lblAppTitle2.Name = "lblAppTitle2";
            this.lblAppTitle2.Size = new System.Drawing.Size(206, 54);
            this.lblAppTitle2.TabIndex = 2;
            this.lblAppTitle2.Text = "KHO THUỐC";
            // 
            // pnlRight (Phần bảng biểu trắng)
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Controls.Add(this.lblTenThuoc);
            this.pnlRight.Controls.Add(this.txtTenThuoc);
            this.pnlRight.Controls.Add(this.lblGiaThuoc);
            this.pnlRight.Controls.Add(this.txtGiaThuoc);
            this.pnlRight.Controls.Add(this.btnLuuThuoc);
            this.pnlRight.Controls.Add(this.btnXoaThuoc);
            this.pnlRight.Controls.Add(this.dgvKhoThuoc);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(250, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(650, 550);
            this.pnlRight.TabIndex = 1;
            // 
            // lblTenThuoc
            // 
            this.lblTenThuoc.AutoSize = true;
            this.lblTenThuoc.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTenThuoc.ForeColor = System.Drawing.Color.Gray;
            this.lblTenThuoc.Location = new System.Drawing.Point(30, 30);
            this.lblTenThuoc.Name = "lblTenThuoc";
            this.lblTenThuoc.Size = new System.Drawing.Size(95, 23);
            this.lblTenThuoc.TabIndex = 1;
            this.lblTenThuoc.Text = "Tên Thuốc:";
            // 
            // txtTenThuoc
            // 
            this.txtTenThuoc.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtTenThuoc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTenThuoc.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtTenThuoc.Location = new System.Drawing.Point(34, 60);
            this.txtTenThuoc.Name = "txtTenThuoc";
            this.txtTenThuoc.Size = new System.Drawing.Size(280, 27);
            this.txtTenThuoc.TabIndex = 2;
            // 
            // lblGiaThuoc
            // 
            this.lblGiaThuoc.AutoSize = true;
            this.lblGiaThuoc.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblGiaThuoc.ForeColor = System.Drawing.Color.Gray;
            this.lblGiaThuoc.Location = new System.Drawing.Point(336, 30);
            this.lblGiaThuoc.Name = "lblGiaThuoc";
            this.lblGiaThuoc.Size = new System.Drawing.Size(95, 23);
            this.lblGiaThuoc.TabIndex = 3;
            this.lblGiaThuoc.Text = "Giá Thuốc:";
            // 
            // txtGiaThuoc
            // 
            this.txtGiaThuoc.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtGiaThuoc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtGiaThuoc.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtGiaThuoc.Location = new System.Drawing.Point(340, 60);
            this.txtGiaThuoc.Name = "txtGiaThuoc";
            this.txtGiaThuoc.Size = new System.Drawing.Size(260, 27);
            this.txtGiaThuoc.TabIndex = 4;
            // 
            // btnLuuThuoc
            // 
            this.btnLuuThuoc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnLuuThuoc.FlatAppearance.BorderSize = 0;
            this.btnLuuThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuThuoc.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnLuuThuoc.ForeColor = System.Drawing.Color.White;
            this.btnLuuThuoc.Location = new System.Drawing.Point(34, 110);
            this.btnLuuThuoc.Name = "btnLuuThuoc";
            this.btnLuuThuoc.Size = new System.Drawing.Size(140, 40);
            this.btnLuuThuoc.TabIndex = 5;
            this.btnLuuThuoc.Text = "Lưu Thuốc";
            this.btnLuuThuoc.UseVisualStyleBackColor = false;
            this.btnLuuThuoc.Click += new System.EventHandler(this.btnLuuThuoc_Click);
            // 
            // btnXoaThuoc
            // 
            this.btnXoaThuoc.BackColor = System.Drawing.Color.Tomato;
            this.btnXoaThuoc.FlatAppearance.BorderSize = 0;
            this.btnXoaThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaThuoc.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnXoaThuoc.ForeColor = System.Drawing.Color.White;
            this.btnXoaThuoc.Location = new System.Drawing.Point(185, 110);
            this.btnXoaThuoc.Name = "btnXoaThuoc";
            this.btnXoaThuoc.Size = new System.Drawing.Size(140, 40);
            this.btnXoaThuoc.TabIndex = 6;
            this.btnXoaThuoc.Text = "Xóa Thuốc";
            this.btnXoaThuoc.UseVisualStyleBackColor = false;
            this.btnXoaThuoc.Click += new System.EventHandler(this.btnXoaThuoc_Click);
            // 
            // dgvKhoThuoc
            // 
            this.dgvKhoThuoc.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgvKhoThuoc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvKhoThuoc.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvKhoThuoc.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvKhoThuoc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(230)))), ((int)(((byte)(201)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvKhoThuoc.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvKhoThuoc.EnableHeadersVisualStyles = false;
            this.dgvKhoThuoc.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvKhoThuoc.Location = new System.Drawing.Point(34, 180);
            this.dgvKhoThuoc.Name = "dgvKhoThuoc";
            this.dgvKhoThuoc.RowHeadersVisible = false;
            this.dgvKhoThuoc.RowHeadersWidth = 51;
            this.dgvKhoThuoc.RowTemplate.Height = 35;
            this.dgvKhoThuoc.Size = new System.Drawing.Size(566, 330);
            this.dgvKhoThuoc.TabIndex = 0;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản Lý Kho Thuốc";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhoThuoc)).EndInit();
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            this.pnlRight.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvKhoThuoc;
        private System.Windows.Forms.Label lblTenThuoc;
        private System.Windows.Forms.TextBox txtTenThuoc;
        private System.Windows.Forms.Label lblGiaThuoc;
        private System.Windows.Forms.TextBox txtGiaThuoc;
        private System.Windows.Forms.Button btnLuuThuoc;
        private System.Windows.Forms.Button btnXoaThuoc;

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblAppTitle1;
        private System.Windows.Forms.Label lblAppTitle2;
    }
}