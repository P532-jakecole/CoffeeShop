namespace CoffeeShop.Models;

public class DarkRoast : Beverage
{
    public DarkRoast()
    {
        description = "Dark Roast Coffee";
    }

    public override double Cost()
    {
        return 2.49;
    }
}
