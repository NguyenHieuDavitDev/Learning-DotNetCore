namespace OrderApp.Models
{
    public class DiscountProduct : Product
    {
        public double DiscountPercent { get; set; }

        public DiscountProduct(string name, double price, double discount)
            : base(name, price)
        {
            DiscountPercent = discount;
        }

        public override double GetPrice()
        {
            return Price * (1 - DiscountPercent / 100);
        }
    }
}