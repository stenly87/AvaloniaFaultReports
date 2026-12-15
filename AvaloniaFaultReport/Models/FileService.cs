using System;
using System.IO;
using System.Text.Json;
using HarfBuzzSharp;

namespace AvaloniaFaultReport.Models;

public class FileService
{
    public void SaveFaultReport(FaultReport faultReport)
    {
        faultReport.CreatedAt = DateTime.Now;
        if (!Directory.Exists("reports"))
            Directory.CreateDirectory("reports");
        string file = $"reports/fault_report{DateTime.Today.ToString("yy.MM.dd")}.json";
        if (File.Exists(file))
            file = $"reports/fault_report{DateTime.Today.ToString("yy.MM.dd") + DateTime.Now.Microsecond}.json";
        using (var fs = File.Create(file))
        {
            JsonSerializer.Serialize(fs, faultReport);
        }
    }
}