using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace Lab01
{
    public partial class Lab01_Bai07: Form
    {
        public Lab01_Bai07()
        {
            InitializeComponent();
        }

        private void XuLiDuLieu_Click(object sender, EventArgs e)
        {
            string InThongTin = InThongTinMang.Text;
            if(String.IsNullOrEmpty(InThongTin)) 
            {
                MessageBox.Show("Vui lòng nhập thông tin sinh viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string[] parts = InThongTin.Split(',');
            if(parts.Length < 2)
            {
                MessageBox.Show("Đã nhập sai format. Phải có ít nhất tên và một điểm.", "Lỗi Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string potentialName = parts[0].Trim();
            double tempScore;
            
            if (double.TryParse(potentialName, out tempScore))
            {
                MessageBox.Show("Đã nhập sai format. Phần đầu tiên phải là tên sinh viên, không phải là số.", "Lỗi Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }

            try
            {
                string studentName = parts[0].Trim();
                List<double> scores = new List<double>();

                for (int i = 1; i < parts.Length; i++)
                {
                   
                    double score = double.Parse(parts[i].Trim(), CultureInfo.InvariantCulture);

                    
                    if (score < 0 || score > 10)
                    {
                       
                        throw new ArgumentOutOfRangeException($"Điểm '{score}' không hợp lệ. Điểm phải nằm trong khoảng từ 0 đến 10.");
                    }
                    scores.Add(score);
                }

                OutTenSinhVien.Text = studentName;
                OutDiemCaoNhat.Text = Convert.ToString(scores.Max());
                double minScore = scores.Min();
                OutDiemThapNhat.Text = Convert.ToString(minScore);
                double averageScore = scores.Average();
                OutDiemTrungBinh.Text = Convert.ToString(averageScore.ToString("F2"),CultureInfo.InvariantCulture);
                string DanhSachDiem = ""; 
                for (int i = 0; i < scores.Count(); i++)
                {
                    DanhSachDiem += $"Môn {i + 1}: {scores[i]} ";
                    //String.Join(DanhSachDiem, $"Môn {i + 1}: {scores[i]} ");
                }
                OutDanhSachDiem.Text = DanhSachDiem;

                int SoMonDau = scores.Count(s => s >= 5);
                int SoMonRot = scores.Count - SoMonDau;
                OutDau_KoDau.Text = $"{SoMonDau}/{SoMonRot}";

                string XepLoai = "";
                if (averageScore >= 8 && minScore >= 6.5) XepLoai = "Giỏi";
                else if (averageScore >= 6.5 && minScore >= 5) XepLoai = "Khá";
                else if (averageScore >= 5 && minScore >= 3.5) XepLoai = "Trung bình";
                else if (averageScore >= 3.5 && minScore >= 2) XepLoai = "Yếu";
                else XepLoai = "Kém";
                OutXepLoai.Text = XepLoai;

            }
            catch (FormatException) 
            {
                MessageBox.Show("Dữ liệu điểm chứa ký tự không hợp lệ. Vui lòng chỉ nhập số.", "Lỗi Định Dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentOutOfRangeException ex) 
            {
                MessageBox.Show(ex.ParamName, "Lỗi Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Đã có lỗi xảy ra: {ex.Message}", "Lỗi Chung", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Xoa_Click(object sender, EventArgs e)
        {
            this.OutDanhSachDiem.Text = "";
            this.InThongTinMang.Text = "";
            this.OutDau_KoDau.Text = "";
            this.OutDiemCaoNhat.Text = "";
            this.OutDiemThapNhat.Text = "";
            this.OutDiemTrungBinh.Text = "";
            this.OutTenSinhVien.Text = "";
            this.OutXepLoai.Text = "";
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
