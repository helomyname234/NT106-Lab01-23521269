using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab01
{
    public partial class Lab01_Bai03: Form
    {
        public Lab01_Bai03()
        {
            InitializeComponent();
        }

        private void OutKetQua_TextChanged(object sender, EventArgs e)
        {

        }

        private enum PhatAm
        {
            Không,
            Một,
            Hai,
            Ba,
            Bốn,
            Năm,
            Sáu,
            Bảy,
            Tám,
            Chín
        }

        private void Doc_Click(object sender, EventArgs e)
        {
            int number;
            if (string.IsNullOrWhiteSpace(InNhapSo.Text))
            {
                MessageBox.Show("Vui lòng nhập một số. Ô nhập không được để trống!");
                this.OutKetQua.Text = "";
                return;
            }
            bool isNumeric = Int32.TryParse(this.InNhapSo.Text.Trim(), out number);
            if (!isNumeric)
            {
                MessageBox.Show("Vui lòng chỉ nhập số, không nhập ký tự!");
                this.OutKetQua.Text = ""; // Xóa kết quả cũ nếu có
                return; // Dừng thực thi
            }

            // Bước 2: Kiểm tra xem số có nằm trong phạm vi hợp lệ không.
            // Nếu số nằm ngoài khoảng 0-9, thông báo lỗi và dừng lại.
            if (number < 0 || number > 9)
            {
                MessageBox.Show("Vui lòng nhập số nguyên từ 0 đến 9!");
                this.OutKetQua.Text = ""; 
                return; 
            }

            this.OutKetQua.Text = ((PhatAm)number).ToString();
        }

        private void Xoa_Click(object sender, EventArgs e)
        {
            this.InNhapSo.Text = "";
            this.OutKetQua.Text = "";
        }

        private void Thoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình không ?",
                "Xác Nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
