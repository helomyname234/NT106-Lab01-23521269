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
    public partial class Lab01_Bai01: Form
    {
        public Lab01_Bai01()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Lab01_Bai01_Load(object sender, EventArgs e)
        {

        }

      

   

        private void TinhTongHaiSoNguyen(object sender, EventArgs e)
        {
            int num1, num2;

          
            bool isNum1Valid = Int32.TryParse(textBox1.Text.Trim(), out num1);
            if (!isNum1Valid)
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ cho số thứ nhất!");
                return; // Thoát khỏi hàm
            }

       
            bool isNum2Valid = Int32.TryParse(textBox2.Text.Trim(), out num2);
            if (!isNum2Valid)
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ cho số thứ hai!");
                return; 
            }

  
            long sum = (long)num1 + num2; 
            textBox3.Text = sum.ToString();
        }
    }
}
