using System.Windows.Input;

using View.Model.Services;

namespace View.ViewModel;

/// <summary>
/// Команда сохранения контакта в файл.
/// </summary>
public class SaveCommand : ICommand
{
    private readonly MainVM _mainVM;
    private readonly ContactSerializer _serializer;

    public event EventHandler CanExecuteChanged;

    public SaveCommand(MainVM mainVM, ContactSerializer serializer)
    {
        _mainVM = mainVM;
        _serializer = serializer;
    }

    public void Execute(object parameter)
    {
        _serializer.Save(_mainVM.Contact);
    }

    public bool CanExecute(object parameter) => true;
}
