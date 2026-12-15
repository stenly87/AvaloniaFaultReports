using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using AvaloniaFaultReport.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaFaultReport.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    // net core 9
    [ObservableProperty] private string _username;
    
    // net core 10
    [ObservableProperty] public partial string Password { get; set; }
    [ObservableProperty] public partial string ErrorMessage { get; set; }

    [RelayCommand]
    public void Login()
    {
        if (Username == "Student" && Password == "12345")
        {
            OpenFaultReportWindow();
        }
        else
        {
            ErrorMessage = "Неверно указан логин или пароль!";
        }
    }
    
    private void OpenFaultReportWindow()
    {
        // Создаем новое окно
        var faultReportWindow = new FaultReportView
        {   // установка вьюмодели в контекст окна для привязок
            DataContext = new FaultReportViewModel(Username)
        };

        // Закрываем текущее окно (окно входа)
        // Получаем ссылку на текущее окно через главное окно приложения
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime  desktop)
        {
            var old = desktop.MainWindow;
            // Устанавливаем новое окно как главное
            desktop.MainWindow = faultReportWindow;
            // Показываем новое окно
            faultReportWindow.Show();
            // Закрываем старое окно
            old?.Close();
        }
    }
}