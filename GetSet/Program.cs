using System;
using GetSet;
class Program
{
    static int Main( string[] args )
    {
        Person p = new Person();
        p.Name = "An";
        Console.WriteLine(p.Name);
        return 0;
    }
}