using System;

namespace AvaloniaFaultReport.Models;

public class FaultReport
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string Severity { get; set; }
    public string Cabinet { get; set; }
    public DateTime CreatedAt { get; set; }
    public string User { get; set; }
}