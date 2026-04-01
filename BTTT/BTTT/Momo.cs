using System;
namespace BTTT
{
	public class Momo : IPayment
	{
		public void Pay(double amount)
		{
			Console.WriteLine($"Thanh toán với ví điện tử momo {amount}");
		}
	}
}

