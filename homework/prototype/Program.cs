using System;
using System.Collections.Generic;

public class Item : ICloneable
{
    public string Name { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }

    public object Clone()
    {
        return new Item
        {
            Name = this.Name,
            UnitPrice = this.UnitPrice,
            Quantity = this.Quantity
        };
    }

    public override string ToString() => $"{Name} x{Quantity} ({UnitPrice} each)";
}

public class Promo : ICloneable
{
    public string Description { get; set; }
    public decimal Amount { get; set; }

    public object Clone()
    {
        return new Promo
        {
            Description = this.Description,
            Amount = this.Amount
        };
    }

    public override string ToString() => $"{Description}: -{Amount}";
}

public class PurchaseOrder : ICloneable
{
    public List<Item> Items { get; set; } = new List<Item>();
    public decimal ShippingFee { get; set; }
    public List<Promo> Promotions { get; set; } = new List<Promo>();
    public string PaymentType { get; set; }

    public object Clone()
    {
        var copy = new PurchaseOrder
        {
            ShippingFee = this.ShippingFee,
            PaymentType = this.PaymentType
        };

        foreach (var item in this.Items)
            copy.Items.Add((Item)item.Clone());

        foreach (var promo in this.Promotions)
            copy.Promotions.Add((Promo)promo.Clone());

        return copy;
    }

    public decimal CalculateTotal()
    {
        decimal total = 0;
        foreach (var item in Items)
            total += item.UnitPrice * item.Quantity;

        total += ShippingFee;

        foreach (var promo in Promotions)
            total -= promo.Amount;

        return total;
    }

    public void PrintOrder(string title)
    {
        Console.WriteLine($"===== {title} =====");
        Console.WriteLine($"Payment Method: {PaymentType}");
        Console.WriteLine($"Shipping Fee: {ShippingFee}");
        Console.WriteLine("Items:");
        foreach (var item in Items)
            Console.WriteLine(" - " + item);

        Console.WriteLine("Promotions:");
        if (Promotions.Count == 0) Console.WriteLine(" - (none)");
        foreach (var promo in Promotions)
            Console.WriteLine(" - " + promo);

        Console.WriteLine($"TOTAL = {CalculateTotal()}");
        Console.WriteLine();
    }
}

class Program_PrototypeOrder
{
    static void Main()
    {
        var originalOrder = new PurchaseOrder();
        originalOrder.Items.Add(new Item { Name = "Laptop", UnitPrice = 1000m, Quantity = 1 });
        originalOrder.Items.Add(new Item { Name = "Mouse", UnitPrice = 20m, Quantity = 2 });

        originalOrder.ShippingFee = 15m;
        originalOrder.Promotions.Add(new Promo { Description = "Welcome Promo", Amount = 30m });
        originalOrder.PaymentType = "Card";

        originalOrder.PrintOrder("ORIGINAL ORDER");

        var clonedOrder = (PurchaseOrder)originalOrder.Clone();
        clonedOrder.PaymentType = "Cash";
        clonedOrder.Promotions.Add(new Promo { Description = "Extra Promo", Amount = 10m });

        clonedOrder.Items[0].Quantity = 2;

        clonedOrder.PrintOrder("CLONED ORDER (modified)");

        originalOrder.PrintOrder("ORIGINAL ORDER (after clone changes)");
    }
}