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
    public partial class Lab01_Bai06: Form
    {
        private readonly string[]  CacCungHoangDaoTheoThang = { "Ma kết", "Bảo Bình", "Song Ngư", "Bạch Dương", "Kim Ngưu", "Song Tử", "Cự Giải", "Sư Tử", "Xử Nữ", "Thiên Bình", "Thần Nông", "Nhân Mã", "Ma Kết" };
        private readonly int[] NgayGioiHanTrongThang = { 20, 19, 20, 20, 21, 21, 22, 22, 23, 23, 22, 21 };
        public Lab01_Bai06()
        {
            InitializeComponent();
        }

        private void XemCungHoangDao_Click(object sender, EventArgs e)
        {
           
                int NgaySinh = InNgayThang.Value.Day;
                int ThangSinh = InNgayThang.Value.Month;
                
                if (NgaySinh <= NgayGioiHanTrongThang[ThangSinh -1 ] )
                {
                    OutCungHoangDao.Text = CacCungHoangDaoTheoThang[ThangSinh - 1];
                }
                else
                {
                    OutCungHoangDao.Text = CacCungHoangDaoTheoThang[ThangSinh];
                }
            }
           
           
            
        

        private void Xoa_Click(object sender, EventArgs e)
        {
            InNgayThang.Value = DateTime.Now;
            OutCungHoangDao.Text = "";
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
