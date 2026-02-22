using System;

public class SimpleReport
{
    public string Title;
    public string Body;
    public string FooterNote;

    public void Display()
    {
        Console.WriteLine("===== REPORT =====");
        Console.WriteLine(Title);
        Console.WriteLine();
        Console.WriteLine(Body);
        Console.WriteLine();
        Console.WriteLine(FooterNote);
        Console.WriteLine("==================");
    }
}