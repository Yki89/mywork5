using System;

public class ReportDirector
{
    public Report Construct(IReportBuilder builder, string title, string body, string footerNote)
    {
        builder.SetHeader(title);
        builder.SetContent(body);
        builder.SetFooter(footerNote);

        return builder.GetReport();
    }
}