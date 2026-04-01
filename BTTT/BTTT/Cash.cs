using System;
namespace BTTT
{
	public class Cash : IPayment
	{
		public void Pay(double amount)
		{
			Console.WriteLine($"Thanh toán tiền mặt {amount}");
		}
	}
}

