using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia.Media;
using AvaloniaFaultReport.Models;
using AvaloniaFaultReport.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaFaultReport.ViewModels;

public partial class FaultReportViewModel : ViewModelBase
{
    private readonly string _username;
    private readonly FileService fileService;

    
    [ObservableProperty] private string _title;
    [ObservableProperty] private string _message;
    [ObservableProperty] private string _severity;
    [ObservableProperty] private string _cabinet;
    [ObservableProperty] private string _successMessage;
    [ObservableProperty] private SolidColorBrush _foregroundMessage = new SolidColorBrush(Colors.Red);
    [ObservableProperty] private ObservableCollection<string> _severities;
    public FaultReportViewModel(string username)
    {
        _username = username;
        fileService = new FileService();
        Severities = new(["Низкая", "Средняя", "Важная"]);
    }

    [RelayCommand]
    private void SubmitReport()
    {
        if (string.IsNullOrEmpty(Title))
        {
            ForegroundMessage =  new SolidColorBrush(Colors.Red);
            SuccessMessage = "Укажите заголовок сообщения!";
            return;
        }
        if (string.IsNullOrEmpty(Message))
        {
            ForegroundMessage =  new SolidColorBrush(Colors.Red);
            SuccessMessage = "Укажите текст сообщения!";
            return;
        }
        if (string.IsNullOrEmpty(Cabinet))
        {
            ForegroundMessage =  new SolidColorBrush(Colors.Red);
            SuccessMessage = "Укажите кабинет с проблемой!";
            return;
        }

        FaultReport report = new FaultReport
        {
            Title = Title,
            Description = Message,
            Cabinet = Cabinet,
            Severity = Severity,
            User = _username
        };
        
        fileService.SaveFaultReport(report);
        ForegroundMessage =  new SolidColorBrush(Colors.Green);
        SuccessMessage = "Сообщение об успехе";

        Title = null;
        Message = null;
        Severity = null;
        Cabinet = null;
    }

    [RelayCommand]

    private void ViewAllFaultReports()
    {
        var window = new FaultReportListView()
        {
            DataContext = new FaultReportListViewModel()
        };
        window.Show();
    }
}