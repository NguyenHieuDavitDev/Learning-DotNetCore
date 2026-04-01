using System;

namespace B3_TongHop
{
    public class SinhVienNuocNgoai : SinhVien, IHocBong
    {
        public override double TienHocPhi()
        {
            double hocPhi = SoTinchi * 2000000;
            return hocPhi - hocPhi * SoTiengiam();
        }

        public double SoTiengiam()
        {
            return 0.5;
        }

        public override void Show()
        {
            base.Show();
            Console.WriteLine("Sinh viên nước ngoài (có học bổng)");
        }
    }
}