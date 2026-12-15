using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using AvaloniaFaultReport.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaFaultReport.ViewModels;

public partial class FaultReportListViewModel : ViewModelBase
{
    [ObservableProperty] private ObservableCollection<FaultReport> _faults;

    public FaultReportListViewModel()
    {
        Faults = new ObservableCollection<FaultReport>();
        string[] files = Directory.GetFiles("reports");
        foreach (string file in files)
        {
            Faults.Add(
                JsonSerializer.Deserialize<FaultReport>(
                    File.ReadAllText(file)
                    ));
        }
    }
}