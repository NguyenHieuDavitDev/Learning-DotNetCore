using System;

namespace B3_TongHop
{
    public class SinhVienTrongNuoc : SinhVien
    {
        public override double TienHocPhi()
        {
            return SoTinchi * 1000000;
        }

        public override void Show()
        {
            base.Show();
            Console.WriteLine("Sinh viên trong nước");
        }
    }
}