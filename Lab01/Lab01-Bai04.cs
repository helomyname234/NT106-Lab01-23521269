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
    public partial class Lab01_Bai04 : Form
    {
        // Khai báo các biến quản lý dữ liệu theo phong cách của bạn
        private Dictionary<string, Phim> DanhSachPhim;
        private Dictionary<int, List<GheNgoi>> DanhSachGheTheoPhong;

        public Lab01_Bai04()
        {
            InitializeComponent();
            KhoiTaoDuLieu(); // Gọi hàm khởi tạo
        }

        private void KhoiTaoDuLieu()
        {
            // --- Khởi tạo danh sách phim ---
            DanhSachPhim = new Dictionary<string, Phim>();
            DanhSachPhim.Add("Đào, phở và piano", new Phim("Đào, phở và piano", 45000, new List<int> { 1, 2, 3 }));
            DanhSachPhim.Add("Mai", new Phim("Mai", 100000, new List<int> { 2, 3 }));
            DanhSachPhim.Add("Gặp lại chị bầu", new Phim("Gặp lại chị bầu", 70000, new List<int> { 1 }));
            DanhSachPhim.Add("Tarot", new Phim("Tarot", 90000, new List<int> { 3 }));

            // Hiển thị phim lên ComboBox
            foreach (var phim in DanhSachPhim.Values)
            {
                this.LuaChonPhim.Items.Add(phim);
            }

            // --- Khởi tạo danh sách ghế cho 3 phòng ---
            DanhSachGheTheoPhong = new Dictionary<int, List<GheNgoi>>();
            for (int i = 1; i <= 3; i++)
            {
                DanhSachGheTheoPhong.Add(i, TaoDanhSachGhe());
            }
        }

        // Hàm trợ giúp để tạo ra một bộ 15 ghế mới cho mỗi phòng
        private List<GheNgoi> TaoDanhSachGhe()
        {
            var danhSachGhe = new List<GheNgoi>();
            string[] hangGhe = { "A", "B", "C" };
            foreach (var hang in hangGhe)
            {
                for (int i = 1; i <= 5; i++)
                {
                    string soGhe = hang + i;
                    if (soGhe == "A1" || soGhe == "A5" || soGhe == "C1" || soGhe == "C5")
                    {
                        danhSachGhe.Add(new GheNgoi(soGhe, "Vé vớt", 0.25));
                    }
                    else if (hang == "B")
                    {
                        danhSachGhe.Add(new GheNgoi(soGhe, "VIP", 2.0));
                    }
                    else
                    {
                        danhSachGhe.Add(new GheNgoi(soGhe, "Thường", 1.0));
                    }
                }
            }
            return danhSachGhe;
        }


        // Sự kiện khi người dùng chọn một phim
        private void LuaChonPhim_SelectedIndexChanged(object sender, EventArgs e)
        {
            Phim phimDaChon = this.LuaChonPhim.SelectedItem as Phim;
            if (phimDaChon == null) return;

            this.LuaChonPhong.Items.Clear();
            foreach (var phong in phimDaChon.PhongChieu)
            {
                this.LuaChonPhong.Items.Add(phong);
            }

            this.LuaChonPhong.Text = "";
            this.LuaChonGhe.Items.Clear();
            this.OutKetQua.Clear();
        }

        // Sự kiện khi người dùng chọn một phòng chiếu
        private void LuaChonPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.LuaChonPhong.SelectedItem == null || this.LuaChonPhim.SelectedItem == null) return;

            int phongDaChon = (int)this.LuaChonPhong.SelectedItem;
            Phim phimDaChon = this.LuaChonPhim.SelectedItem as Phim;

            List<GheNgoi> danhSachGheCuaPhong = DanhSachGheTheoPhong[phongDaChon];

            this.LuaChonGhe.Items.Clear();
            for (int i = 0; i < danhSachGheCuaPhong.Count; i++)
            {
                var ghe = danhSachGheCuaPhong[i];
                string trangThai = ghe.DaDat ? "[ĐÃ ĐẶT]" : $"(Giá: {(ghe.HeSoGia * phimDaChon.GiaVeChuan):N0}đ)";
                this.LuaChonGhe.Items.Add($"{ghe.SoGhe} - {ghe.LoaiVe} {trangThai}");

                // Đặt trạng thái check và vô hiệu hóa nếu ghế đã được đặt
                this.LuaChonGhe.SetItemChecked(i, ghe.DaDat);
            }
        }

        // Sự kiện khi người dùng nhấn nút "Thanh toán"
        private void ThanhToan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(this.InHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ và tên khách hàng!");
                return;
            }
            if (this.LuaChonPhim.SelectedItem == null || this.LuaChonPhong.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ phim và phòng chiếu!");
                return;
            }
            if (this.LuaChonGhe.CheckedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một ghế!");
                return;
            }

            Phim phimDaChon = this.LuaChonPhim.SelectedItem as Phim;
            int phongDaChon = (int)this.LuaChonPhong.SelectedItem;
            List<GheNgoi> danhSachGheCuaPhong = DanhSachGheTheoPhong[phongDaChon];

            double tongTien = 0;
            List<string> veDaChon = new List<string>();

            foreach (int index in this.LuaChonGhe.CheckedIndices)
            {
                GheNgoi gheDaChon = danhSachGheCuaPhong[index];

                if (gheDaChon.DaDat)
                {
                    MessageBox.Show($"Ghế {gheDaChon.SoGhe} đã được đặt từ trước. Vui lòng bỏ chọn ghế này.");
                    return;
                }

                tongTien += gheDaChon.HeSoGia * phimDaChon.GiaVeChuan;
                veDaChon.Add(gheDaChon.SoGhe);
            }

            StringBuilder ketQua = new StringBuilder();
            ketQua.AppendLine("--- VÉ XEM PHIM ---");
            ketQua.AppendLine($"Họ và tên: {this.InHoTen.Text.Trim()}");
            ketQua.AppendLine($"Tên phim: {phimDaChon.TenPhim}");
            ketQua.AppendLine($"Phòng chiếu: {phongDaChon}");
            ketQua.AppendLine($"Ghế đã chọn: {string.Join(", ", veDaChon)}");
            ketQua.AppendLine("--------------------");
            ketQua.AppendLine($"TỔNG TIỀN: {tongTien:N0} VNĐ");

            this.OutKetQua.Text = ketQua.ToString();

            // Cập nhật trạng thái "Đã đặt" cho các ghế vừa chọn
            foreach (int index in this.LuaChonGhe.CheckedIndices)
            {
                danhSachGheCuaPhong[index].DaDat = true;
            }

            // Tải lại danh sách ghế để hiển thị trạng thái [ĐÃ ĐẶT]
            LuaChonPhong_SelectedIndexChanged(sender, e);
        }
    }
}