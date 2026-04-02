using System;
using System.Collections.Generic;
using ManageStudent;

class Program
{
    static void Main(string[] args)
    {
        List<SinhVien> st = new List<SinhVien>();

        st.Add(new StudentTN
        {
            id = "SV001",
            name = "An",
            Age = 18,
            BaseSalary = 2000000
        });

        foreach (var s in st)
        {
            s.Show();
            Console.WriteLine("------------------");
        }
    }
}