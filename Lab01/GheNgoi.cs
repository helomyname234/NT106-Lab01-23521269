public class GheNgoi
{
    public string SoGhe { get; set; }     // Ví dụ: "A1", "B3"
    public string LoaiVe { get; set; }    // "Vé vớt", "Thường", "VIP"
    public double HeSoGia { get; set; }   // 0.25, 1, 2
    public bool DaDat { get; set; }       // Trạng thái ghế đã được đặt hay chưa

    public GheNgoi(string soGhe, string loaiVe, double heSo)
    {
        SoGhe = soGhe;
        LoaiVe = loaiVe;
        HeSoGia = heSo;
        DaDat = false; // Ban đầu tất cả các ghế đều chưa được đặt
    }
}