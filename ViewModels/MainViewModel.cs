using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProcessAnalyzer.Interfaces;
using ProcessAnalyzer.Models;
using ProcessAnalyzer.Services;

namespace ProcessAnalyzer.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public ObservableCollection<ProcessInfo> Processes { get; } = new();
    private readonly IDialogInterface _dialogs;

    public MainViewModel(IDialogInterface dialogs)
    {
        _dialogs = dialogs;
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

    [ObservableProperty]
    private ProcessInfo? _selectedProcess;
    [RelayCommand]
    private void KillProcess(ProcessInfo? info)

    {

        if (info is null) return;

        if (!_dialogs.Confirm($"Завершить «{info.Name}» (PID {info.Id})?", "Подтверждение"))

            return;

        try
        {
            using var processItem = Process.GetProcessById(info.Id);

            if (processItem.ProcessName != info.Name) return;

            processItem.Kill();
            processItem.WaitForExit(2000);

            Processes.Remove(info);
        }
        catch (ArgumentException)
        {
            Processes.Remove(info);
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            _dialogs.ShowError($"Не удалось завершить процесс: {ex.Message}", "Ошибка");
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