using System;
namespace B2TH
{
	public class Calculate
	{
        public void Calculates(int a, int b, Func<int, int, int> operation)
        {
            Console.WriteLine(operation(a, b));
        }
    }
}

