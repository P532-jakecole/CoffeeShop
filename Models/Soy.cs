namespace CoffeeShop.Models;

public class Soy : Condiments
{
    Beverage beverage;
    public Soy(Beverage bev)
    {
        beverage = bev;
        description = beverage.GetDescription() + " Soy";
    }

    public override string GetDescription()
    {
        return description;
    }

    public override double Cost()
    {
        return beverage.Cost() + 0.49;
    }

}