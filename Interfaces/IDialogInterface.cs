namespace ProcessAnalyzer.Interfaces
{
    public interface IDialogInterface
    {
        bool Confirm(string message, string title);
        void ShowError(string message, string title);
    }
}