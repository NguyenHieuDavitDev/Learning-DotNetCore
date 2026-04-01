using System;

namespace B3_TongHop
{
    public abstract class SinhVien
    {
        public string Id { get; set; }
        public string HoTen { get; set; }

        private int tuoi;

        public int Tuoi
        {
            get { return tuoi; }
            set
            {
                if (value > 0)
                    tuoi = value;
                else
                    Console.WriteLine("Tuổi không hợp lệ");
            }
        }

        public int SoTinchi { get; set; }

        public abstract double TienHocPhi();

        public virtual void Show()
        {
            Console.WriteLine($"Họ tên: {HoTen}, Tuổi: {Tuoi}, Học phí: {TienHocPhi()}");
        }
    }
}