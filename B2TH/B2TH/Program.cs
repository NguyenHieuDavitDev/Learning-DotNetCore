using B2TH;
using System.Linq;
using System.IO;
class Program
{
    static void Main()
    {
        //List<Employee> employees = new List<Employee>();

        //employees.Add(new Developer
        //{
        //    Id = "DV001",
        //    Name = "An",
        //    Age = 20,
        //    BaseSalary = 10000000

        //});

        //employees.Add(new Manager
        //{
        //    Id = "QL001",
        //    Name = "Huy",
        //    Age = 20,
        //    BaseSalary = 30000000
        //});


        //// hiển thị

        //foreach(var n in employees)
        //{
        //    n.Show();
        //}

        //Func<int, int, int> tongHaiSo = (a, b) => a + b;
        //Console.WriteLine(tongHaiSo(2, 3));

        //Calculate cal = new Calculate();

        //cal.Calculates(5, 3, (x, y) => x + y);
        //cal.Calculates(5, 3, (x, y) => x - y);
        //cal.Calculates(5, 3, (x, y) => x * y);


        //Console.WriteLine("===========================");
        //Alarm a = new Alarm();
        //a.OnRing += () => Console.WriteLine("Dậy đi học");
        //a.OnRing += () => Console.WriteLine("Tắt báo thức");
        //a.Ring();


        //Console.WriteLine("===========================");

        //List<Student> students = new List<Student>
        //{
        //    new Student{name = "An",age = 18},
        //    new Student{name = "son",age = 22},
        //    new Student{name = "loi",age = 23},
        //};

        //students.Where(students => students.age > 20)
        //        .OrderBy(students => students.name)
        //        .Select(students => students.name)
        //        .ToList()
        //        .ForEach(Console.WriteLine);


        List<Student> st = new List<Student>
        {
            new Student { name = "Nguyễn Văn An" },
            new Student { name = "Bùi Đức Huy" }
        };



        // Xoá nội dung file cũ
        File.WriteAllText("students.txt", "");

        // Ghi file
        foreach (var s in st)
        {
            File.AppendAllText("students.txt", s.name + "\n");
        }

        // Đọc file
        var lines = File.ReadAllLines("students.txt");

        Console.WriteLine("=== DANH SÁCH SINH VIÊN ===");

        foreach (var line in lines)
        {
            Console.WriteLine(line);
        }
    }

}
