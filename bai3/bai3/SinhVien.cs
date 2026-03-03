using System;

public class SinhVien
{
    private string maSV;
    private string hoTen;
    private DateTime ngaySinh;

    public SinhVien(string maSV, string hoTen, DateTime ngaySinh)
    {
        this.maSV = maSV;
        this.hoTen = hoTen;
        this.ngaySinh = ngaySinh;
    }

    public string GetInfor()
    {
        return "Ma SV: " + maSV +"\nHo ten: " + hoTen +"\nNgay sinh: " + ngaySinh.ToShortDateString();
    }
}