using System.Configuration;
using System.Data;
using System.Windows;
using ProcessAnalyzer.Interfaces;
using ProcessAnalyzer.Services;
using ProcessAnalyzer.ViewModels;

namespace ProcessAnalyzer;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var window = new MainWindow();
        window.DataContext = new MainViewModel(new DialogService());
        window.Show();
    }
}

