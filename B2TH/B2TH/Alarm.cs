using System;
namespace B2TH
{
	public class Alarm
	{
		public event Action OnRing;
		public void Ring()
		{
			Console.WriteLine("Chuông reo");
			OnRing?.Invoke();
		}
	}
}

