namespace Lab01
{
    partial class Lab01_Bai05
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
            this.LaNumA = new System.Windows.Forms.Label();
            this.LaNumB = new System.Windows.Forms.Label();
            this.InNumB = new System.Windows.Forms.TextBox();
            this.InNumA = new System.Windows.Forms.TextBox();
            this.LuaChonTinhToan = new System.Windows.Forms.ComboBox();
            this.TinhToan = new System.Windows.Forms.Button();
            this.Xoa = new System.Windows.Forms.Button();
            this.Thoat = new System.Windows.Forms.Button();
            this.OutKetQua = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // LaNumA
            // 
            this.LaNumA.Location = new System.Drawing.Point(21, 44);
            this.LaNumA.Name = "LaNumA";
            this.LaNumA.Size = new System.Drawing.Size(112, 33);
            this.LaNumA.TabIndex = 0;
            this.LaNumA.Text = "Nhập số A";
            // 
            // LaNumB
            // 
            this.LaNumB.Location = new System.Drawing.Point(21, 93);
            this.LaNumB.Name = "LaNumB";
            this.LaNumB.Size = new System.Drawing.Size(112, 33);
            this.LaNumB.TabIndex = 1;
            this.LaNumB.Text = "Nhập số B";
            // 
            // InNumB
            // 
            this.InNumB.Location = new System.Drawing.Point(141, 96);
            this.InNumB.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.InNumB.Name = "InNumB";
            this.InNumB.Size = new System.Drawing.Size(158, 30);
            this.InNumB.TabIndex = 3;
            // 
            // InNumA
            // 
            this.InNumA.Location = new System.Drawing.Point(141, 39);
            this.InNumA.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.InNumA.Name = "InNumA";
            this.InNumA.Size = new System.Drawing.Size(158, 30);
            this.InNumA.TabIndex = 2;
            this.InNumA.TextChanged += new System.EventHandler(this.InNumA_TextChanged);
            // 
            // LuaChonTinhToan
            // 
            this.LuaChonTinhToan.Items.AddRange(new object[] {
            "Bảng cửu chương",
            "Tính toán giá trị"});
            this.LuaChonTinhToan.Location = new System.Drawing.Point(332, 46);
            this.LuaChonTinhToan.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.LuaChonTinhToan.Name = "LuaChonTinhToan";
            this.LuaChonTinhToan.Size = new System.Drawing.Size(191, 31);
            this.LuaChonTinhToan.TabIndex = 0;
            this.LuaChonTinhToan.Text = "Chọn kiểu tính";
            this.LuaChonTinhToan.SelectedIndexChanged += new System.EventHandler(this.LuaChonTinhToan_SelectedIndexChanged);
            // 
            // TinhToan
            // 
            this.TinhToan.BackColor = System.Drawing.Color.CornflowerBlue;
            this.TinhToan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TinhToan.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TinhToan.ForeColor = System.Drawing.Color.Snow;
            this.TinhToan.Location = new System.Drawing.Point(332, 96);
            this.TinhToan.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.TinhToan.Name = "TinhToan";
            this.TinhToan.Size = new System.Drawing.Size(191, 35);
            this.TinhToan.TabIndex = 6;
            this.TinhToan.Text = "Tính toán giá trị";
            this.TinhToan.UseVisualStyleBackColor = false;
            this.TinhToan.Click += new System.EventHandler(this.TinhToan_Click);
            // 
            // Xoa
            // 
            this.Xoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Xoa.Location = new System.Drawing.Point(561, 99);
            this.Xoa.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Xoa.Name = "Xoa";
            this.Xoa.Size = new System.Drawing.Size(84, 32);
            this.Xoa.TabIndex = 4;
            this.Xoa.Text = "Xóa";
            this.Xoa.Click += new System.EventHandler(this.Xoa_Click);
            // 
            // Thoat
            // 
            this.Thoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Thoat.Location = new System.Drawing.Point(561, 46);
            this.Thoat.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Thoat.Name = "Thoat";
            this.Thoat.Size = new System.Drawing.Size(84, 31);
            this.Thoat.TabIndex = 5;
            this.Thoat.Text = "Thoát";
            this.Thoat.Click += new System.EventHandler(this.Thoat_Click);
            // 
            // OutKetQua
            // 
            this.OutKetQua.Location = new System.Drawing.Point(17, 30);
            this.OutKetQua.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.OutKetQua.Multiline = true;
            this.OutKetQua.Name = "OutKetQua";
            this.OutKetQua.ReadOnly = true;
            this.OutKetQua.Size = new System.Drawing.Size(635, 213);
            this.OutKetQua.TabIndex = 7;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.OutKetQua);
            this.groupBox1.Location = new System.Drawing.Point(18, 266);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(679, 250);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Kết Quả";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.LaNumA);
            this.groupBox2.Controls.Add(this.LaNumB);
            this.groupBox2.Controls.Add(this.Xoa);
            this.groupBox2.Controls.Add(this.InNumA);
            this.groupBox2.Controls.Add(this.Thoat);
            this.groupBox2.Controls.Add(this.InNumB);
            this.groupBox2.Controls.Add(this.TinhToan);
            this.groupBox2.Controls.Add(this.LuaChonTinhToan);
            this.groupBox2.Location = new System.Drawing.Point(18, 44);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(679, 188);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Nhập Thông Tin";
            // 
            // Lab01_Bai05
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(726, 543);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Lab01_Bai05";
            this.Text = "Lab01_Bai05";
            this.Load += new System.EventHandler(this.Lab01_Bai05_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label LaNumA;
        private System.Windows.Forms.Label LaNumB;
        private System.Windows.Forms.TextBox InNumA;
        private System.Windows.Forms.TextBox InNumB;
        private System.Windows.Forms.ComboBox LuaChonTinhToan;
        private System.Windows.Forms.Button TinhToan;
        private System.Windows.Forms.Button Xoa;
        private System.Windows.Forms.Button Thoat;
        private System.Windows.Forms.TextBox OutKetQua;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}