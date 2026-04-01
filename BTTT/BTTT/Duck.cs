using System;
namespace BTTT
{
	public class Duck : IFly, ISwim
	{
		public void Fly()
		{
			Console.WriteLine("Bơi được");
		}
		public void Swim()
		{
            Console.WriteLine("Bay được luôn");
        }
	}
}

