using System;

public class SinhVienChuyenNganh : SinhVien
{
    private string chuyenNganh;
    private double diemTrungBinh;

    // Hàm tạo
    public SinhVienChuyenNganh(string maSV, string hoTen, DateTime ngaySinh,
                               string chuyenNganh, double diemTrungBinh)
        : base(maSV, hoTen, ngaySinh)
    {
        this.chuyenNganh = chuyenNganh;
        this.diemTrungBinh = diemTrungBinh;
    }

    public string XepLoai()
    {
        if (diemTrungBinh >= 8)
            return "Gioi";
        else if (diemTrungBinh >= 7)
            return "Kha";
        else if (diemTrungBinh >= 5)
            return "Trung binh";
        else
            return "Yeu";
    }

    public new string GetInfor()
    {
        return base.GetInfor() +
               "\nChuyen nganh: " + chuyenNganh +
               "\nDiem trung binh: " + diemTrungBinh +
               "\nXep loai: " + XepLoai();
    }
}