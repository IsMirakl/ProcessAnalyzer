using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ProcessAnalyzer.Models;

public class ProcessInfo : INotifyPropertyChanged
{
    private string _name = "";
    private double _cpu;
    private int _pid;

    public ProcessInfo(int id, string name, long? memoryBytes, string? companyName)
    {
        Id = id;
        Name = name;
        MemoryBytes = memoryBytes;
        CompanyName = companyName;
    }

    public int Id { get; }
    public long? MemoryBytes { get; }
     public string? CompanyName { get; } 

    public string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(); }
    }

    public double Cpu
    {
        get => _cpu;
        set { _cpu = value; OnPropertyChanged(); }
    }

    public int Pid
    {
        get => _pid;
        set { _pid = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? prop = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
}