using System;
using System.Collections.Generic;
using Avalonia.Controls;
using CoffeeShop.Models;

namespace CoffeeShop;

public partial class MainWindow : Window
{
    Beverage beverage;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void Display()
    {
        OutputText.Text =
            $"{beverage.GetDescription()}\n" +
            $"Cost: ${beverage.Cost():0.00}";
    }

    private void HouseBlend_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        beverage = new HouseBlend();
        EnableCondiments();
        Display();
    }

    private void DarkRoast_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        beverage = new DarkRoast();
        EnableCondiments();
        Display();
    }

    private void Decaf_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        beverage = new Decaf();
        EnableCondiments();
        Display();
    }

    private void Espresso_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        beverage = new Espresso();
        EnableCondiments();
        Display();
    }

    private void Soy_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        beverage = new Soy(beverage);
        Display();
    }

    private void Milk_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        beverage = new Milk(beverage);
        Display();
    }

    private void Whip_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        beverage = new Whip(beverage);
        Display();
    }

    private void Mocha_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        beverage = new Mocha(beverage);
        Display();
    }

    private void EnableCondiments()
    {
        MilkButton.IsEnabled = true;
        SoyButton.IsEnabled = true;
        MochaButton.IsEnabled = true;
        WhipButton.IsEnabled = true;
    }
}
