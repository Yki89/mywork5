using System;
using System.Collections.Generic;
using System.IO;

public class ReportAppearance
{
    public string BgColor { get; set; } = "white";
    public string TextColor { get; set; } = "black";
    public int TextSize { get; set; } = 14;
    public string Font { get; set; } = "Arial";
}

public class ReportDocument
{
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
    public string FooterNote { get; set; } = "";
    public List<(string SectionName, string SectionBody)> Sections { get; set; } = new();
    public ReportAppearance Appearance { get; set; } = new ReportAppearance();

    public string RenderedContent { get; set; } = "";
    public string OutputFormat { get; set; } = "TEXT";

    public void SaveToFile(string filePath)
    {
        File.WriteAllText(filePath, RenderedContent);
    }
}

public interface IReportBuilder
{
    void SetTitle(string title);
    void SetBody(string body);
    void SetFooter(string footer);
    void AddSection(string sectionName, string sectionBody);
    void ApplyAppearance(ReportAppearance appearance);
    ReportDocument Build();
}

public class TextReportBuilder : IReportBuilder
{
    private readonly ReportDocument report = new();

    public void SetTitle(string title) => report.Title = title;
    public void SetBody(string body) => report.Body = body;
    public void SetFooter(string footer) => report.FooterNote = footer;
    public void AddSection(string sectionName, string sectionBody)
        => report.Sections.Add((sectionName, sectionBody));
    public void ApplyAppearance(ReportAppearance appearance) => report.Appearance = appearance;

    public ReportDocument Build()
    {
        report.OutputFormat = "TEXT";
        var content = new List<string>
        {
            "===== REPORT =====",
            report.Title,
            "",
            report.Body,
            ""
        };

        foreach (var sec in report.Sections)
        {
            content.Add($"--- {sec.SectionName} ---");
            content.Add(sec.SectionBody);
            content.Add("");
        }

        content.Add(report.FooterNote);
        content.Add("==================");

        report.RenderedContent = string.Join(Environment.NewLine, content);
        return report;
    }
}

public class HtmlReportBuilder : IReportBuilder
{
    private readonly ReportDocument report = new();

    public void SetTitle(string title) => report.Title = title;
    public void SetBody(string body) => report.Body = body;
    public void SetFooter(string footer) => report.FooterNote = footer;
    public void AddSection(string sectionName, string sectionBody)
        => report.Sections.Add((sectionName, sectionBody));
    public void ApplyAppearance(ReportAppearance appearance) => report.Appearance = appearance;

    public ReportDocument Build()
    {
        report.OutputFormat = "HTML";

        string style = $"background:{report.Appearance.BgColor};" +
                       $"color:{report.Appearance.TextColor};" +
                       $"font-size:{report.Appearance.TextSize}px;" +
                       $"font-family:{report.Appearance.Font};";

        var htmlLines = new List<string>
        {
            "<!DOCTYPE html>",
            "<html><head><meta charset='utf-8'></head>",
            $"<body style='{style}'>",
            $"<h1>{EscapeHtml(report.Title)}</h1>",
            $"<p>{EscapeHtml(report.Body)}</p>"
        };

        foreach (var sec in report.Sections)
        {
            htmlLines.Add($"<h2>{EscapeHtml(sec.SectionName)}</h2>");
            htmlLines.Add($"<p>{EscapeHtml(sec.SectionBody)}</p>");
        }

        htmlLines.Add($"<footer><small>{EscapeHtml(report.FooterNote)}</small></footer>");
        htmlLines.Add("</body></html>");

        report.RenderedContent = string.Join(Environment.NewLine, htmlLines);
        return report;
    }

    private static string EscapeHtml(string text)
        => text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
}

public class PdfReportBuilder : IReportBuilder
{
    private readonly ReportDocument report = new();

    public void SetTitle(string title) => report.Title = title;
    public void SetBody(string body) => report.Body = body;
    public void SetFooter(string footer) => report.FooterNote = footer;
    public void AddSection(string sectionName, string sectionBody)
        => report.Sections.Add((sectionName, sectionBody));
    public void ApplyAppearance(ReportAppearance appearance) => report.Appearance = appearance;

    public ReportDocument Build()
    {
        report.OutputFormat = "PDF";
        var pdfLines = new List<string>
        {
            "[PDF REPORT]",
            report.Title,
            report.Body
        };

        foreach (var sec in report.Sections)
        {
            pdfLines.Add($"## {sec.SectionName}");
            pdfLines.Add(sec.SectionBody);
        }

        pdfLines.Add(report.FooterNote);
        report.RenderedContent = string.Join(Environment.NewLine, pdfLines);
        return report;
    }
}

public class ReportManager
{
    public void Construct(IReportBuilder builder, ReportAppearance appearance)
    {
        builder.ApplyAppearance(appearance);

        builder.SetTitle("Monthly Report");
        builder.SetBody("This is the main content of the report.");

        builder.AddSection("Sales", "Sales increased by 10%.");
        builder.AddSection("Issues", "2 bugs found, 1 fixed.");

        builder.SetFooter("Generated via Builder Pattern");
    }
}

public class Program
{
    public static void Main()
    {
        var manager = new ReportManager();

        var defaultAppearance = new ReportAppearance
        {
            BgColor = "white",
            TextColor = "black",
            TextSize = 14,
            Font = "Arial"
        };

        IReportBuilder textBuilder = new TextReportBuilder();
        manager.Construct(textBuilder, defaultAppearance);
        var textReport = textBuilder.Build();
        textReport.SaveToFile("report.txt");

        IReportBuilder htmlBuilder = new HtmlReportBuilder();
        manager.Construct(htmlBuilder, new ReportAppearance
        {
            BgColor = "#111",
            TextColor = "#eee",
            TextSize = 16,
            Font = "Verdana"
        });
        var htmlReport = htmlBuilder.Build();
        htmlReport.SaveToFile("report.html");

        IReportBuilder pdfBuilder = new PdfReportBuilder();
        manager.Construct(pdfBuilder, defaultAppearance);
        var pdfReport = pdfBuilder.Build();
        pdfReport.SaveToFile("report.pdf");

        Console.WriteLine("Reports exported: report.txt, report.html, report.pdf");
    }
}