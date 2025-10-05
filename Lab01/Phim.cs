using System.Collections.Generic;

namespace Lab01
{
    public class Phim
    {
        public string TenPhim { get; set; }
        public double GiaVeChuan { get; set; }
        public List<int> PhongChieu { get; set; }

        public Phim(string ten, double gia, List<int> phong)
        {
            TenPhim = ten;
            GiaVeChuan = gia;
            PhongChieu = phong;
        }

        public override string ToString()
        {
            return TenPhim;
        }
    }
}