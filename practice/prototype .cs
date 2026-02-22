using System;
using System.Collections.Generic;

public class WeaponItem : ICloneable
{
    public string Title { get; set; } = "";
    public int DamageValue { get; set; }

    public object Clone()
    {
        return new WeaponItem { Title = this.Title, DamageValue = this.DamageValue };
    }
}

public class ArmorItem : ICloneable
{
    public string Title { get; set; } = "";
    public int DefenseValue { get; set; }

    public object Clone()
    {
        return new ArmorItem { Title = this.Title, DefenseValue = this.DefenseValue };
    }
}

public class Ability : ICloneable
{
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public int PowerValue { get; set; }

    public object Clone()
    {
        return new Ability { Name = this.Name, Category = this.Category, PowerValue = this.PowerValue };
    }
}

public class GameCharacter : ICloneable
{
    public int HP { get; set; }
    public int STR { get; set; }
    public int AGI { get; set; }
    public int INT { get; set; }

    public WeaponItem Weapon { get; set; } = new WeaponItem();
    public ArmorItem Armor { get; set; } = new ArmorItem();
    public List<Ability> Abilities { get; set; } = new List<Ability>();

    public object Clone()
    {
        var clone = new GameCharacter
        {
            HP = this.HP,
            STR = this.STR,
            AGI = this.AGI,
            INT = this.INT,
            Weapon = (WeaponItem)this.Weapon.Clone(),
            Armor = (ArmorItem)this.Armor.Clone()
        };

        foreach (var ability in this.Abilities)
            clone.Abilities.Add((Ability)ability.Clone());

        return clone;
    }

    public void DisplayStatus(string title)
    {
        Console.WriteLine($"=== {title} ===");
        Console.WriteLine($"HP={HP} STR={STR} AGI={AGI} INT={INT}");
        Console.WriteLine($"Weapon: {Weapon.Title} dmg={Weapon.DamageValue}");
        Console.WriteLine($"Armor: {Armor.Title} def={Armor.DefenseValue}");
        Console.WriteLine("Abilities:");
        foreach (var a in Abilities)
            Console.WriteLine($" - {a.Category}: {a.Name} power={a.PowerValue}");
        Console.WriteLine();
    }
}

public class Program_Prototype
{
    public static void Main()
    {
        var hero = new GameCharacter
        {
            HP = 200,
            STR = 20,
            AGI = 10,
            INT = 5,
            Weapon = new WeaponItem { Title = "Sword", DamageValue = 25 },
            Armor = new ArmorItem { Title = "Iron Armor", DefenseValue = 15 }
        };

        hero.Abilities.Add(new Ability { Category = "Physical", Name = "Slash", PowerValue = 10 });
        hero.Abilities.Add(new Ability { Category = "Physical", Name = "Block", PowerValue = 5 });

        hero.DisplayStatus("HERO (prototype)");

        var heroClone = (GameCharacter)hero.Clone();
        heroClone.HP = 180;
        heroClone.Weapon.Title = "Axe";
        heroClone.Weapon.DamageValue = 30;
        heroClone.Abilities[0].Name = "Heavy Slash";

        heroClone.DisplayStatus("HERO CLONE (modified)");
        hero.DisplayStatus("HERO (after clone changes)");
    }
}