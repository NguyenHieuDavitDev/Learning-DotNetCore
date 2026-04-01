using System;
using System.Collections.Generic;
using B3_TongHop;

class Program
{
    static void Main(string[] args)
    {
        List<SinhVien> sinhViens = new List<SinhVien>();

        sinhViens.Add(new SinhVienTrongNuoc
        {
            Id = "SV001",
            HoTen = "Nguyễn Văn An",
            Tuoi = 20,
            SoTinchi = 10
        });

        sinhViens.Add(new SinhVienNuocNgoai
        {
            Id = "SVNN001",
            HoTen = "John Henry",
            Tuoi = 18,
            SoTinchi = 10
        });

        Console.WriteLine("=== DANH SÁCH SINH VIÊN ===");

        foreach (var a in sinhViens)
        {
            a.Show();
            Console.WriteLine("-------------------");
        }

        Console.WriteLine("Nhập tên cần tìm:");
        string keyWord = Console.ReadLine();

        Console.WriteLine("=== KẾT QUẢ ===");
        foreach (var s in sinhViens)
        {
            if (s.HoTen.ToLower().Contains(keyWord.ToLower()))
            {
                s.Show();
            }
        }
    }
}