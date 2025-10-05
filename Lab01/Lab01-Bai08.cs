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
    public partial class Lab01_Bai08 : Form
    {
        private BindingList<string> DanhSachMonAn = new BindingList<string>();
        Random rnd = new Random();
        public Lab01_Bai08()
        {
            InitializeComponent();
            ThemMonAnMacDinh();

            this.OutDanhSachMonAn.DataSource = DanhSachMonAn;
        }

        private void DanhSachMonAn_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ThemMonAnMacDinh()
        {
            string[] DanhSachMacDinh = { "Bún bò", "Phở bò", "Cơm tấm sườn trứng", "Gỏi cuống", "Bún thịt nướng" };
            foreach (string MonAn in DanhSachMacDinh)
            {
                DanhSachMonAn.Add(MonAn);
            }
        }

        private void ThemMon_Click(object sender, EventArgs e)
        {
            string monAnMoi = this.InThemMonAn.Text.Trim();
            if (string.IsNullOrEmpty(monAnMoi))
            {
                MessageBox.Show("Vui lòng nhập tên món ăn!");
                return;
            }
            if (DanhSachMonAn.Any(monAn => monAn.Equals(monAnMoi, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Món ăn này đã có trong danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DanhSachMonAn.Add(  monAnMoi);

            this.InThemMonAn.Clear();


        }

        private void ChonMon_Click(object sender, EventArgs e)
        {
            if (DanhSachMonAn.Count == 0)
            {
                MessageBox.Show("Danh sách món ăn đang trống, vui lòng thêm món ăn trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int i = rnd.Next(DanhSachMonAn.Count());
            this.OutMonAnHomNay.Text = DanhSachMonAn[i];
        }

        private void Xoa_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa TOÀN BỘ danh sách món ăn không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                this.OutMonAnHomNay.Clear();
                this.InThemMonAn.Clear();
                this.DanhSachMonAn.Clear(); 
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
    }
}
