namespace CoffeeShop.Models;

public class Whip : Condiments
{

    Beverage beverage;
    public Whip(Beverage bev)
    {
        beverage = bev;
        description = beverage.GetDescription() + " Whip";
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