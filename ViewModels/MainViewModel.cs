using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProcessAnalyzer.Models;

namespace ProcessAnalyzer.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public ObservableCollection<ProcessInfo> Processes { get; } = new();

    public MainViewModel()
    {
        LoadProcesses();
    }

    [RelayCommand]
    private void LoadProcesses()
    {
        Processes.Clear();

        foreach (var process in Process.GetProcesses())
        {
            try
            {
                Processes.Add(new ProcessInfo(
                    process.Id,
                    process.ProcessName,
                    TryGetMemory(process),
                    TryGetCompany(process)));
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception)
            {
            }
            finally
            {
                process.Dispose();
            }
        }
    }

    private static long? TryGetMemory(Process process)
    {
        try { return process.WorkingSet64; }
        catch { return null; }
    }

    private static string? TryGetCompany(Process process)
    {
        try
        {
            return process.MainModule?.FileVersionInfo.CompanyName;
        }
        catch
        {
            return null;
        }
    }

    [ObservableProperty] private bool _isBold;
    [ObservableProperty] private bool _isItalic;
    [ObservableProperty] private double _fontSize = 14;

    [RelayCommand]
    private void IncreaseFont() { if (FontSize < 18) FontSize += 2; }

    [RelayCommand]
    private void DecreaseFont() { if (FontSize > 10) FontSize -= 2; }
}