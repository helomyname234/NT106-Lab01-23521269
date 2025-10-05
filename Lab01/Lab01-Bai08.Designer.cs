namespace Lab01
{
    partial class Lab01_Bai08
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
            this.LaThemMonAn = new System.Windows.Forms.Label();
            this.InThemMonAn = new System.Windows.Forms.TextBox();
            this.OutDanhSachMonAn = new System.Windows.Forms.ListBox();
            this.NutBam = new System.Windows.Forms.GroupBox();
            this.Xoa = new System.Windows.Forms.Button();
            this.Thoat = new System.Windows.Forms.Button();
            this.ChonMon = new System.Windows.Forms.Button();
            this.ThemMon = new System.Windows.Forms.Button();
            this.LaMonAnHomNay = new System.Windows.Forms.Label();
            this.OutMonAnHomNay = new System.Windows.Forms.TextBox();
            this.NutBam.SuspendLayout();
            this.SuspendLayout();
            // 
            // LaThemMonAn
            // 
            this.LaThemMonAn.AutoSize = true;
            this.LaThemMonAn.Location = new System.Drawing.Point(46, 38);
            this.LaThemMonAn.Name = "LaThemMonAn";
            this.LaThemMonAn.Size = new System.Drawing.Size(151, 23);
            this.LaThemMonAn.TabIndex = 0;
            this.LaThemMonAn.Text = "Thêm món ăn mới";
            // 
            // InThemMonAn
            // 
            this.InThemMonAn.Location = new System.Drawing.Point(212, 38);
            this.InThemMonAn.Name = "InThemMonAn";
            this.InThemMonAn.Size = new System.Drawing.Size(232, 30);
            this.InThemMonAn.TabIndex = 1;
            // 
            // OutDanhSachMonAn
            // 
            this.OutDanhSachMonAn.FormattingEnabled = true;
            this.OutDanhSachMonAn.ItemHeight = 23;
            this.OutDanhSachMonAn.Location = new System.Drawing.Point(543, 38);
            this.OutDanhSachMonAn.Name = "OutDanhSachMonAn";
            this.OutDanhSachMonAn.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.OutDanhSachMonAn.Size = new System.Drawing.Size(462, 303);
            this.OutDanhSachMonAn.TabIndex = 2;
            this.OutDanhSachMonAn.SelectedIndexChanged += new System.EventHandler(this.DanhSachMonAn_SelectedIndexChanged);
            // 
            // NutBam
            // 
            this.NutBam.Controls.Add(this.Xoa);
            this.NutBam.Controls.Add(this.Thoat);
            this.NutBam.Controls.Add(this.ChonMon);
            this.NutBam.Controls.Add(this.ThemMon);
            this.NutBam.Location = new System.Drawing.Point(51, 94);
            this.NutBam.Name = "NutBam";
            this.NutBam.Size = new System.Drawing.Size(394, 267);
            this.NutBam.TabIndex = 3;
            this.NutBam.TabStop = false;
            this.NutBam.Text = "Nút Bấm";
            // 
            // Xoa
            // 
            this.Xoa.Location = new System.Drawing.Point(230, 177);
            this.Xoa.Name = "Xoa";
            this.Xoa.Size = new System.Drawing.Size(130, 45);
            this.Xoa.TabIndex = 6;
            this.Xoa.Text = "Xóa";
            this.Xoa.UseVisualStyleBackColor = true;
            this.Xoa.Click += new System.EventHandler(this.Xoa_Click);
            // 
            // Thoat
            // 
            this.Thoat.Location = new System.Drawing.Point(32, 177);
            this.Thoat.Name = "Thoat";
            this.Thoat.Size = new System.Drawing.Size(130, 45);
            this.Thoat.TabIndex = 5;
            this.Thoat.Text = "Thoát";
            this.Thoat.UseVisualStyleBackColor = true;
            this.Thoat.Click += new System.EventHandler(this.Thoat_Click);
            // 
            // ChonMon
            // 
            this.ChonMon.Location = new System.Drawing.Point(230, 72);
            this.ChonMon.Name = "ChonMon";
            this.ChonMon.Size = new System.Drawing.Size(136, 45);
            this.ChonMon.TabIndex = 4;
            this.ChonMon.Text = "Chọn món";
            this.ChonMon.UseVisualStyleBackColor = true;
            this.ChonMon.Click += new System.EventHandler(this.ChonMon_Click);
            // 
            // ThemMon
            // 
            this.ThemMon.Location = new System.Drawing.Point(32, 72);
            this.ThemMon.Name = "ThemMon";
            this.ThemMon.Size = new System.Drawing.Size(130, 45);
            this.ThemMon.TabIndex = 4;
            this.ThemMon.Text = "Thêm món ăn";
            this.ThemMon.UseVisualStyleBackColor = true;
            this.ThemMon.Click += new System.EventHandler(this.ThemMon_Click);
            // 
            // LaMonAnHomNay
            // 
            this.LaMonAnHomNay.AutoSize = true;
            this.LaMonAnHomNay.Location = new System.Drawing.Point(454, 386);
            this.LaMonAnHomNay.Name = "LaMonAnHomNay";
            this.LaMonAnHomNay.Size = new System.Drawing.Size(159, 23);
            this.LaMonAnHomNay.TabIndex = 4;
            this.LaMonAnHomNay.Text = "Món ăn hôm nay là";
            // 
            // OutMonAnHomNay
            // 
            this.OutMonAnHomNay.BackColor = System.Drawing.SystemColors.Control;
            this.OutMonAnHomNay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.OutMonAnHomNay.Location = new System.Drawing.Point(358, 440);
            this.OutMonAnHomNay.Name = "OutMonAnHomNay";
            this.OutMonAnHomNay.ReadOnly = true;
            this.OutMonAnHomNay.Size = new System.Drawing.Size(343, 30);
            this.OutMonAnHomNay.TabIndex = 5;
            // 
            // Lab01_Bai08
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1072, 554);
            this.Controls.Add(this.OutMonAnHomNay);
            this.Controls.Add(this.LaMonAnHomNay);
            this.Controls.Add(this.NutBam);
            this.Controls.Add(this.OutDanhSachMonAn);
            this.Controls.Add(this.InThemMonAn);
            this.Controls.Add(this.LaThemMonAn);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "Lab01_Bai08";
            this.Text = "Lab01_Bai08";
            this.NutBam.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LaThemMonAn;
        private System.Windows.Forms.TextBox InThemMonAn;
        private System.Windows.Forms.ListBox OutDanhSachMonAn;
        private System.Windows.Forms.GroupBox NutBam;
        private System.Windows.Forms.Button ChonMon;
        private System.Windows.Forms.Button ThemMon;
        private System.Windows.Forms.Label LaMonAnHomNay;
        private System.Windows.Forms.TextBox OutMonAnHomNay
            ;
        private System.Windows.Forms.Button Xoa;
        private System.Windows.Forms.Button Thoat;
    }
}