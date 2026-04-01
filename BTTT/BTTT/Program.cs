using BTTT;
class Program
{
    static void Main()
    {
        Animal animals = new Dog();
        animals.Speak();

        Duck ducks = new Duck();
        ducks.Fly();
        ducks.Swim();


        List<IPayment> payments = new List<IPayment>
        {
            new Cash(),
            new Momo(),
            new Card()
        };
        foreach (var a in payments)
        {
            a.Pay(10000);
        }
    }
}