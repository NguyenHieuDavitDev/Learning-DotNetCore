using System;

namespace ManageStudent
{
    public class StudentTN : SinhVien, IBonus
    {
        public double GetBonus()
        {
            return 1000000;
        }

        public override double CalculateSalary()
        {
            return BaseSalary + 2000000 + GetBonus();
        }

        public override void Show()
        {
            base.Show();
            Console.WriteLine("Sinh viên trong nước");
            Console.WriteLine("Tiền học phí: " + CalculateSalary());
        }
    }
}