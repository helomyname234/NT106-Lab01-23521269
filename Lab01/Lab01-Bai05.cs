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
    public partial class Lab01_Bai05 : Form
    {
        public Lab01_Bai05()
        {
            InitializeComponent();
        }

        private void Lab01_Bai05_Load(object sender, EventArgs e)
        {
            this.LuaChonTinhToan.SelectedIndex = 0;
        }

        // --- CÁC HÀM TÍNH TOÁN ĐÃ ĐƯỢC TỐI ƯU ---

        // Tối ưu 1: Hàm này thực sự tạo ra bảng cửu chương
        private string TaoBangCuuChuong(int n)
        {

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Bảng cửu chương của {n}:");
            for (int i = 1; i <= 10; i++)
            {
                sb.AppendLine($"{n} x {i} = {n * i}");
            }
            return sb.ToString();
        }

        private long TinhGiaiThua(int n)
        {

            if (n < 0)
            {
                throw new ArgumentException("Không thể tính giai thừa của số âm.");
            }
            if (n == 0)
            {
                return 1;
            }

            long ketQua = 1;
            for (int i = 2; i <= n; i++)
            {
                ketQua *= i;
            }
            return ketQua;
        }


        private double TinhTongLuyThua(double coSoA, int soMuB)
        {
            double tong = 0;
            for (int i = 1; i <= soMuB; i++)
            {
                tong += Math.Pow(coSoA, i);
            }
            return tong;
        }


        private void TinhToan_Click(object sender, EventArgs e)
        {
            int numA, numB;


            if (!Int32.TryParse(InNumA.Text.Trim(), out numA))
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ cho A!");
                return;
            }

            if (!Int32.TryParse(InNumB.Text.Trim(), out numB))
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ cho B!");
                return;
            }


            if (LuaChonTinhToan.SelectedIndex == 0) // Mục "Bảng cửu chương (A-B)"
            {
                int hieu = numA - numB;
                OutKetQua.Text = TaoBangCuuChuong(hieu);
            }
            else 
            {

                try
                {

                    int hieu = numA - numB;
                    long giaiThua = TinhGiaiThua(hieu); 
                    double tongS = TinhTongLuyThua(numA, numB);


                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine($"({numA} - {numB})! = {hieu}! = {giaiThua}");
                    sb.AppendLine($"S = {numA}^(1) + ... + {numA}^({numB}) = {tongS}");
                    OutKetQua.Text = sb.ToString();
                }
                catch (ArgumentException ex) 
                {
                    MessageBox.Show(ex.Message); 
                }
                catch (OverflowException) 
                {
                    MessageBox.Show($"Kết quả giai thừa của {numA - numB} quá lớn để hiển thị!");
                }
            }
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


        private void InNumA_TextChanged(object sender, EventArgs e) { }
        private void LuaChonTinhToan_SelectedIndexChanged(object sender, EventArgs e) { }

        private void Xoa_Click(object sender, EventArgs e)
        {
            this.InNumA.Text = "";
            this.InNumB.Text = "";
            this.OutKetQua.Text = "";
        }
    }
}