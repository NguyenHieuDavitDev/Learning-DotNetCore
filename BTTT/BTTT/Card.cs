using System;
namespace BTTT
{
	public class Card : IPayment
	{
		public void Pay(double amount)
		{
			Console.WriteLine($"Thanh toán bằng thẻ visa/ masterCard {amount}");
		}
	}
}

