public class Product
{
    public string Name { get; set; }
    public decimal Price { get; set; }

    private int _quantity;
    public int Quantity
    {
        get { return _quantity; }
        set
        {
            if (value < 0)
                _quantity = 0;
            else
                _quantity = value;
        }
    }
    public decimal TotalPrice
    {
        get { return Price * Quantity; }
    }

    public Product() { }

    public Product(string name, decimal price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }
    public void PrintProductInfo()
    {
        Console.WriteLine($"{Name} x {Quantity} = {TotalPrice} Руб.");
    }
}