using System;

public interface IReportConstructor
{
    void SetTitle(string title);
    void SetBody(string body);
    void SetFooterNote(string footer);
    Report BuildReport();
}

public class BasicReportBuilder : IReportConstructor
{
    private readonly Report _report = new Report();

    public void SetTitle(string title) => _report.Header = title;
    public void SetBody(string body) => _report.Content = body;
    public void SetFooterNote(string footer) => _report.Footer = footer;

    public Report BuildReport() => _report;
}