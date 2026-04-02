using System;
namespace B2TH
{
    public class Developer : Employee, IBonus
    {

        public double GetBonus()
        {
            return 1000000; // thưởng dev
        }

        public override double CalculateSalary()
        {
            return BaseSalary + 2000000 + GetBonus();
        }
        public override void Show()
        {
            base.Show();
            Console.WriteLine($"Position: Deverloper");
            Console.WriteLine($"Salary: {CalculateSalary()}");
        }
    }
}
