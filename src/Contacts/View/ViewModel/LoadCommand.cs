using System.Windows.Input;

using View.Model;

using View.Model.Services;

namespace View.ViewModel;

/// <summary>
/// Команда загрузки контакта из файла.
/// </summary>
public class LoadCommand : ICommand
{
    private readonly MainVM _mainVM;
    private readonly ContactSerializer _serializer;

    public event EventHandler CanExecuteChanged;

    public LoadCommand(MainVM mainVM, ContactSerializer serializer)
    {
        _mainVM = mainVM;
        _serializer = serializer;
    }

    public bool CanExecute(object parameter) => true;

    public void Execute(object parameter)
    {
        Contact loadedContact = _serializer.Load();
        _mainVM.Name = loadedContact.Name;
        _mainVM.PhoneNumber = loadedContact.PhoneNumber;
        _mainVM.Email = loadedContact.Email;
    }
}
