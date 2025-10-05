using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab01
{
    public partial class Lab01_Bai03_nâng_cao : Form
    {
        // Khai báo các mảng hằng số hỗ trợ
        private readonly string[] chuSo = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
        private readonly string[] donVi = { "", "ngàn", "triệu", "tỷ" };

        public Lab01_Bai03_nâng_cao()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Hàm đọc một nhóm có tối đa 3 chữ số. Đây là trái tim của thuật toán.
        /// </summary>
        /// <param name="nhom">Chuỗi 1, 2 hoặc 3 chữ số.</param>
        /// <param name="laNhomDauTien">Đánh dấu nếu đây là nhóm quan trọng nhất (bên trái cùng).</param>
        /// <returns>Cách đọc của nhóm đó.</returns>
        private string DocSoCo3ChuSo(string nhom, bool laNhomDauTien)
        {
            if (int.Parse(nhom) == 0) return ""; // Nhóm "000" không đọc gì cả

            nhom = nhom.PadLeft(3, '0');
            int tram = int.Parse(nhom[0].ToString());
            int chuc = int.Parse(nhom[1].ToString());
            int donvi = int.Parse(nhom[2].ToString());

            List<string> ketQua = new List<string>();

            // Xử lý hàng trăm: chỉ đọc "không trăm" nếu không phải nhóm đầu tiên
            if (!laNhomDauTien || tram > 0)
            {
                ketQua.Add(chuSo[tram]);
                ketQua.Add("trăm");
            }

            // Xử lý hàng chục
            if (chuc > 0)
            {
                if (chuc == 1) ketQua.Add("mười");
                else
                {
                    ketQua.Add(chuSo[chuc]);
                    ketQua.Add("mươi");
                }
            }
            // Thêm "linh" nếu hàng chục bằng 0 và có hàng đơn vị
            // và phải có hàng trăm hoặc không phải nhóm đầu tiên
            else if ((!laNhomDauTien || tram > 0) && donvi > 0)
            {
                ketQua.Add("linh");
            }

            // Xử lý hàng đơn vị
            if (donvi > 0)
            {
                if (donvi == 1 && chuc > 1) ketQua.Add("mốt");
                else if (donvi == 5 && chuc > 0) ketQua.Add("lăm");
                else
                {
                    ketQua.Add(chuSo[donvi]);
                }
            }

            return string.Join(" ", ketQua);
        }


        private void Doc_Click(object sender, EventArgs e)
        {
            string s = (InNhapSo.Text).Trim();

            // --- BƯỚC 1: XÁC THỰC ĐẦU VÀO (Mạnh mẽ, không dùng try-catch) ---
            if (string.IsNullOrWhiteSpace(s))
            {
                MessageBox.Show("Vui lòng nhập một số. Ô nhập không được để trống!");
                return;
            }
            if (s == "0")
            {
                OutKetQua.Text = "Không";
                return;
            }
            string tienTo = "";
            if (s.StartsWith("-"))
            {
                tienTo = "Âm ";
                s = s.Substring(1);
            }
            if (!s.All(char.IsDigit))
            {
                MessageBox.Show("Định dạng không hợp lệ. Vui lòng chỉ nhập số nguyên!");
                return;
            }
            if (s.Length > 12)
            {
                MessageBox.Show("Chương trình chỉ hỗ trợ đọc số đến hàng tỷ (tối đa 12 chữ số)!");
                return;
            }
            s = s.TrimStart('0');
            if (string.IsNullOrEmpty(s))
            {
                OutKetQua.Text = "Không"; // Xử lý trường hợp input là "00", "000"...
                return;
            }

            // --- BƯỚC 2: LOGIC ĐỌC SỐ (Đọc từ trái sang phải) ---
            List<string> ketQuaDoc = new List<string>();
            int length = s.Length;
            int soNhom = (int)Math.Ceiling(length / 3.0);
            int viTriCat = length % 3;
            if (viTriCat == 0) viTriCat = 3;

            // Đọc nhóm đầu tiên (quan trọng nhất)
            string nhomDauTien = s.Substring(0, viTriCat);
            ketQuaDoc.Add(DocSoCo3ChuSo(nhomDauTien, true));
            if (soNhom > 0) ketQuaDoc.Add(donVi[soNhom - 1]);

            // Đọc các nhóm 3 chữ số còn lại
            for (int i = 1; i < soNhom; i++)
            {
                string nhom = s.Substring(viTriCat, 3);
                viTriCat += 3;

                string docNhom = DocSoCo3ChuSo(nhom, false);

                if (!string.IsNullOrEmpty(docNhom))
                {
                    ketQuaDoc.Add(docNhom);
                    if ((soNhom - 1 - i) > 0) ketQuaDoc.Add(donVi[soNhom - 1 - i]);
                }
            }

            // --- BƯỚC 3: HIỂN THỊ KẾT QUẢ CUỐI CÙNG ---
            string finalResult = tienTo + string.Join(" ", ketQuaDoc);

            // Dọn dẹp các khoảng trắng thừa có thể xuất hiện
            finalResult = Regex.Replace(finalResult.Trim(), @"\s+", " ");

            this.OutKetQua.Text = char.ToUpper(finalResult[0]) + finalResult.Substring(1);
        }


        // --- CÁC HÀM SỰ KIỆN CÒN LẠI GIỮ NGUYÊN ---
        private void Xoa_Click(object sender, EventArgs e)
        {
            InNhapSo.Text = "";
            OutKetQua.Text = "";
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

        private void Lab01_Bai03_nâng_cao_Load(object sender, EventArgs e) { }
    }
}