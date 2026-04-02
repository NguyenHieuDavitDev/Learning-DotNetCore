using System;
namespace B2TH
{
    public abstract class Employee
    {
        private int age;

        public string Id { get; set; }
        public string Name { get; set; }

        public int Age
        {
            get { return age; }
            set
            {
                if (value > 0)
                    age = value;
                else
                    Console.WriteLine("Tuổi không hợp lệ");
            }
        }

        public double BaseSalary { get; set; }

        public abstract double CalculateSalary();

        public virtual void Show()
        {
            Console.WriteLine($"ID: {Id}, Name: {Name}, Age: {Age}");
        }
    }
}

