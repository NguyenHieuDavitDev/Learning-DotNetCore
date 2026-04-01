using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace B2KT
{
    public class Person
    {
        public string Name {get; set;}
        public virtual void show()
        {
            Console.WriteLine("Ten: " + Name);
        }
    }
}