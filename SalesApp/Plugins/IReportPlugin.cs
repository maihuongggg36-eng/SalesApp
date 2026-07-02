using System;

namespace SalesApp.Plugins
{
    public interface IReportPlugin
    {
        string ReportName { get; }
        void GenerateReport();
    }
}