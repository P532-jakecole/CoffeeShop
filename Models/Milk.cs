namespace CoffeeShop.Models;

public class Milk : Condiments
{

    Beverage beverage;
    public Milk(Beverage bev)
    {
        beverage = bev;
        description = beverage.GetDescription() + " Milk";
    }

    public override string GetDescription()
    {
        return description;
    }

    public override double Cost()
    {
        return beverage.Cost() + 0.29;
    }

}