namespace Lab01
{
    partial class Lab01_Bai06
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.LaNgayThang = new System.Windows.Forms.Label();
            this.LaCungHoangDao = new System.Windows.Forms.Label();
            this.InNgayThang = new System.Windows.Forms.DateTimePicker();
            this.OutCungHoangDao = new System.Windows.Forms.TextBox();
            this.XemCungHoangDao = new System.Windows.Forms.Button();
            this.Thoat = new System.Windows.Forms.Button();
            this.Xoa = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // LaNgayThang
            // 
            this.LaNgayThang.Location = new System.Drawing.Point(35, 34);
            this.LaNgayThang.Name = "LaNgayThang";
            this.LaNgayThang.Size = new System.Drawing.Size(228, 33);
            this.LaNgayThang.TabIndex = 0;
            this.LaNgayThang.Text = "Nhập ngày tháng của bạn: ";
            // 
            // LaCungHoangDao
            // 
            this.LaCungHoangDao.Location = new System.Drawing.Point(34, 40);
            this.LaCungHoangDao.Name = "LaCungHoangDao";
            this.LaCungHoangDao.Size = new System.Drawing.Size(215, 33);
            this.LaCungHoangDao.TabIndex = 1;
            this.LaCungHoangDao.Text = "Cung hoàng đạo của bạn là: ";
            // 
            // InNgayThang
            // 
            this.InNgayThang.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.InNgayThang.Location = new System.Drawing.Point(283, 34);
            this.InNgayThang.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.InNgayThang.Name = "InNgayThang";
            this.InNgayThang.Size = new System.Drawing.Size(191, 30);
            this.InNgayThang.TabIndex = 2;
            // 
            // OutCungHoangDao
            // 
            this.OutCungHoangDao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.OutCungHoangDao.Location = new System.Drawing.Point(282, 37);
            this.OutCungHoangDao.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.OutCungHoangDao.Name = "OutCungHoangDao";
            this.OutCungHoangDao.ReadOnly = true;
            this.OutCungHoangDao.Size = new System.Drawing.Size(191, 30);
            this.OutCungHoangDao.TabIndex = 3;
            // 
            // XemCungHoangDao
            // 
            this.XemCungHoangDao.BackColor = System.Drawing.Color.SteelBlue;
            this.XemCungHoangDao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.XemCungHoangDao.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.XemCungHoangDao.ForeColor = System.Drawing.Color.White;
            this.XemCungHoangDao.Location = new System.Drawing.Point(27, 61);
            this.XemCungHoangDao.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.XemCungHoangDao.Name = "XemCungHoangDao";
            this.XemCungHoangDao.Size = new System.Drawing.Size(200, 41);
            this.XemCungHoangDao.TabIndex = 5;
            this.XemCungHoangDao.Text = "Xem cung hoàng đạo";
            this.XemCungHoangDao.UseVisualStyleBackColor = false;
            this.XemCungHoangDao.Click += new System.EventHandler(this.XemCungHoangDao_Click);
            // 
            // Thoat
            // 
            this.Thoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Thoat.Location = new System.Drawing.Point(27, 195);
            this.Thoat.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Thoat.Name = "Thoat";
            this.Thoat.Size = new System.Drawing.Size(200, 41);
            this.Thoat.TabIndex = 6;
            this.Thoat.Text = "Thoát";
            this.Thoat.Click += new System.EventHandler(this.Thoat_Click);
            // 
            // Xoa
            // 
            this.Xoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Xoa.Location = new System.Drawing.Point(27, 129);
            this.Xoa.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Xoa.Name = "Xoa";
            this.Xoa.Size = new System.Drawing.Size(200, 41);
            this.Xoa.TabIndex = 4;
            this.Xoa.Text = "Xóa";
            this.Xoa.Click += new System.EventHandler(this.Xoa_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.XemCungHoangDao);
            this.groupBox1.Controls.Add(this.Thoat);
            this.groupBox1.Controls.Add(this.Xoa);
            this.groupBox1.Location = new System.Drawing.Point(561, 54);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(254, 272);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Nút Bấm";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.LaNgayThang);
            this.groupBox2.Controls.Add(this.InNgayThang);
            this.groupBox2.Location = new System.Drawing.Point(22, 100);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(520, 81);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Nhập Thông Tin";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.LaCungHoangDao);
            this.groupBox3.Controls.Add(this.OutCungHoangDao);
            this.groupBox3.Location = new System.Drawing.Point(22, 230);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(518, 95);
            this.groupBox3.TabIndex = 9;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Kết quả";
            // 
            // Lab01_Bai06
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(852, 415);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "Lab01_Bai06";
            this.Text = "Lab01_Bai06";
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion


        private System.Windows.Forms.Label LaNgayThang;
        private System.Windows.Forms.DateTimePicker InNgayThang;
        private System.Windows.Forms.Label LaCungHoangDao;
        private System.Windows.Forms.TextBox OutCungHoangDao;
        private System.Windows.Forms.Button XemCungHoangDao;
        private System.Windows.Forms.Button Xoa;
        private System.Windows.Forms.Button Thoat;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
    }
}