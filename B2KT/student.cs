
namespace B2KT
{
    public class student : Person
    {
        public int score { get; set; }
        public override void show ()
        {
            Console.WriteLine("Ten: " + Name);
            Console.WriteLine("Diem: " + score);
        }
    }
}