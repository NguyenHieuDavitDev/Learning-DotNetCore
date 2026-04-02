using System;
namespace B2TH
{
	public class Manager : Employee, IBonus
	{
		public double GetBonus()
		{
			return 3000000; // thưởng quản lý
		}

        public override double CalculateSalary()
        {
			return BaseSalary + 5000000 + GetBonus();
        }
        public override void Show()
        {
            base.Show();
            Console.WriteLine("Position: Manager");
            Console.WriteLine($"Salary: {CalculateSalary()}");
        }
    }
}

