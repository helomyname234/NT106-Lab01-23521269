using System;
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
    public partial class Lab01_Bai02: Form
    {
        public Lab01_Bai02()
        {
            InitializeComponent();
        }

        private void Lab01_Bai02_Load(object sender, EventArgs e)
        {

        }

        private void SoThuNhat_Click(object sender, EventArgs e)
        {

        }

        private void Xoa_Click(object sender, EventArgs e)
        {
            this.InSoThuNhat.Text = "";
            this.InSoThuHai.Text = "";
            this.InSoThuBa.Text = "";
            this.OutSoLonNhat.Text = "";
            this.OutSoNhoNhat.Text = "";

        }

        private void Tim_Click(object sender, EventArgs e)
        {
            float num1, num2, num3;

         

            // Kiểm tra số thứ nhất
            if (!float.TryParse(this.InSoThuNhat.Text.Trim(), out num1))
            {
                MessageBox.Show("Số thứ nhất không hợp lệ. Vui lòng nhập lại!");
                return; 
            }

            // Kiểm tra số thứ hai
            if (!float.TryParse(this.InSoThuHai.Text.Trim(), out num2))
            {
                MessageBox.Show("Số thứ hai không hợp lệ. Vui lòng nhập lại!");
                return; 
            }

            // Kiểm tra số thứ ba
            if (!float.TryParse(this.InSoThuBa.Text.Trim(), out num3))
            {
                MessageBox.Show("Số thứ ba không hợp lệ. Vui lòng nhập lại!");
                return; 
            }

    

            
            float max = Math.Max(num1, Math.Max(num2, num3));

            
            float min = Math.Min(num1, Math.Min(num2, num3));

            
            this.OutSoLonNhat.Text = max.ToString();
            this.OutSoNhoNhat.Text = min.ToString();
        }

        private void OutSoNhoNhat_TextChanged(object sender, EventArgs e)
        {

        }

        private void SoNhoNhat_Click(object sender, EventArgs e)
        {

        }

        private void Thoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình không ?",
                "Xác Nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );
            if(result == DialogResult.Yes) {
                this.Close();
           }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}
