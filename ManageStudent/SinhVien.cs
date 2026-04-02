using System;

namespace ManageStudent
{
    public abstract class SinhVien
    {
        public string id { get; set; }
        public string name { get; set; }

        private int age;
        public int Age
        {
            get { return age; }
            set
            {
                if (value > 0)
                    age = value;
                else
                    Console.WriteLine("Tuổi phải lớn hơn 0");
            }
        }

        public double BaseSalary { get; set; }

        public abstract double CalculateSalary();

        public virtual void Show()
        {
            Console.WriteLine($"ID: {id}, Tên: {name}, Tuổi: {Age}, Salary: {CalculateSalary()}");
        }
    }
}