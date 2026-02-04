namespace CoffeeShop.Models;

public class Mocha : Condiments
{

    Beverage beverage;
    public Mocha(Beverage bev)
    {
        beverage = bev;
        description = beverage.GetDescription() + " Mocha";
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