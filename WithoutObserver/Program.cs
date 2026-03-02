using System;

//We have a Stock class.

//When price changes, we manually notify investors
public class Investor
{
    public string Name { get; set; }

    public void Update(string message)
    {
        Console.WriteLine($"{Name} received update: {message}");
    }
}

public class Stock
{
    public void SetPrice(double price, Investor investor1, Investor investor2)
    {
        Console.WriteLine($"Stock price changed to {price}");

        // Manually notifying investors
        investor1.Update($"New price is {price}");
        investor2.Update($"New price is {price}");
    }
}

class Program
{
    static void Main()
    {
        var investor1 = new Investor { Name = "Alice" };
        var investor2 = new Investor { Name = "Bob" };

        var stock = new Stock();

        stock.SetPrice(500, investor1, investor2);
    }
}
//Problems Here

//Stock must know all investors.

//If new investor joins → change SetPrice() method.

//Tight coupling.

//Not scalable.