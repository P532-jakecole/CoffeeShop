using Avalonia.Controls;
using CoffeeShop.Models;

namespace CoffeeShop;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Display(Beverage beverage)
    {
        OutputText.Text =
            $"{beverage.GetDescription()}\n" +
            $"Cost: ${beverage.Cost():0.00}";
    }

    private void HouseBlend_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Display(new HouseBlend());
    }

    private void DarkRoast_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Display(new DarkRoast());
    }

    private void Decaf_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Display(new Decaf());
    }

    private void Espresso_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Display(new Espresso());
    }
}
