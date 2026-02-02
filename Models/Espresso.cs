namespace CoffeeShop.Models;

public class Espresso : Beverage
{
    public Espresso()
    {
        description = "Espresso";
    }

    public override double Cost()
    {
        return 2.99;
    }
}
