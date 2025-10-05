namespace Lab01
{
    partial class Lab01_Bai03_nâng_cao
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
            this.NhapSo = new System.Windows.Forms.Label();
            this.InNhapSo = new System.Windows.Forms.TextBox();
            this.OutKetQua = new System.Windows.Forms.TextBox();
            this.Doc = new System.Windows.Forms.Button();
            this.Xoa = new System.Windows.Forms.Button();
            this.Thoat = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // NhapSo
            // 
            this.NhapSo.Location = new System.Drawing.Point(4, 32);
            this.NhapSo.Name = "NhapSo";
            this.NhapSo.Size = new System.Drawing.Size(320, 33);
            this.NhapSo.TabIndex = 0;
            this.NhapSo.Text = "Nhập vào số nguyên có tối đa 12 chữ số:  ";
            // 
            // InNhapSo
            // 
            this.InNhapSo.Location = new System.Drawing.Point(331, 32);
            this.InNhapSo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.InNhapSo.Name = "InNhapSo";
            this.InNhapSo.Size = new System.Drawing.Size(493, 30);
            this.InNhapSo.TabIndex = 2;
            // 
            // OutKetQua
            // 
            this.OutKetQua.Location = new System.Drawing.Point(23, 41);
            this.OutKetQua.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.OutKetQua.Name = "OutKetQua";
            this.OutKetQua.ReadOnly = true;
            this.OutKetQua.Size = new System.Drawing.Size(818, 30);
            this.OutKetQua.TabIndex = 3;
            // 
            // Doc
            // 
            this.Doc.BackColor = System.Drawing.Color.CornflowerBlue;
            this.Doc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Doc.ForeColor = System.Drawing.Color.White;
            this.Doc.Location = new System.Drawing.Point(16, 39);
            this.Doc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Doc.Name = "Doc";
            this.Doc.Size = new System.Drawing.Size(112, 52);
            this.Doc.TabIndex = 2;
            this.Doc.Text = "Đọc";
            this.Doc.UseVisualStyleBackColor = false;
            this.Doc.Click += new System.EventHandler(this.Doc_Click);
            // 
            // Xoa
            // 
            this.Xoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Xoa.Location = new System.Drawing.Point(16, 124);
            this.Xoa.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Xoa.Name = "Xoa";
            this.Xoa.Size = new System.Drawing.Size(112, 52);
            this.Xoa.TabIndex = 3;
            this.Xoa.Text = "Xóa";
            this.Xoa.Click += new System.EventHandler(this.Xoa_Click);
            // 
            // Thoat
            // 
            this.Thoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Thoat.Location = new System.Drawing.Point(16, 208);
            this.Thoat.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Thoat.Name = "Thoat";
            this.Thoat.Size = new System.Drawing.Size(112, 52);
            this.Thoat.TabIndex = 4;
            this.Thoat.Text = "Thoát";
            this.Thoat.Click += new System.EventHandler(this.Thoat_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.Doc);
            this.groupBox1.Controls.Add(this.Xoa);
            this.groupBox1.Controls.Add(this.Thoat);
            this.groupBox1.Location = new System.Drawing.Point(894, 60);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Size = new System.Drawing.Size(158, 266);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Nút Bấm";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.NhapSo);
            this.groupBox2.Controls.Add(this.InNhapSo);
            this.groupBox2.Location = new System.Drawing.Point(9, 47);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox2.Size = new System.Drawing.Size(861, 88);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Nhập thông tin";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.OutKetQua);
            this.groupBox3.Location = new System.Drawing.Point(9, 204);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox3.Size = new System.Drawing.Size(861, 88);
            this.groupBox3.TabIndex = 7;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Kết Quả";
            // 
            // Lab01_Bai03_nâng_cao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1101, 352);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Lab01_Bai03_nâng_cao";
            this.Text = "Lab01_Bai03_nâng_cao";
            this.Load += new System.EventHandler(this.Lab01_Bai03_nâng_cao_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label NhapSo;
        private System.Windows.Forms.TextBox InNhapSo;
        private System.Windows.Forms.TextBox OutKetQua;
        private System.Windows.Forms.Button Doc;
        private System.Windows.Forms.Button Thoat;
        private System.Windows.Forms.Button Xoa;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
    }
}