using System.Windows;
using ProcessAnalyzer.Interfaces;

namespace ProcessAnalyzer.Services;

public class DialogService : IDialogInterface
{
    public bool Confirm(string message, string title)
        => MessageBox.Show(message, title,
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Question) == MessageBoxResult.Yes;


    public void ShowError(string message, string title)
        => MessageBox.Show(message, title,
                           MessageBoxButton.OK,
                           MessageBoxImage.Warning);
}