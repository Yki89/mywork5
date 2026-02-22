using System;

class Program_Reports
{
    static void Main()
    {
        Console.Write("Enter report title: ");
        string title = Console.ReadLine();

        Console.Write("Enter report body: ");
        string body = Console.ReadLine();

        Console.Write("Enter report footer: ");
        string footerNote = Console.ReadLine();

        var director = new ReportDirector();
        IReportConstructor builder = new BasicReportBuilder();

        Report report = director.Construct(builder, title, body, footerNote);

        Console.WriteLine();
        report.Print();
    }
}