using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

using View.Model;
using View.Model.Services;

namespace View.ViewModel;

/// <summary>
/// ViewModel для главного окна приложения.
/// </summary>
public class MainVM : INotifyPropertyChanged
{
    private readonly ContactSerializer _serializer;

    /// <summary>
    /// Экземпляр текущего контакта.
    /// </summary>
    public Contact Contact { get; private set; }

    /// <summary>
    /// Имя контакта для привязки к View.
    /// </summary>
    public string Name
    {
        get => Contact.Name;
        set
        {
            if (Contact.Name != value)
            {
                Contact.Name = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Номер телефона для привязки к View.
    /// </summary>
    public string PhoneNumber
    {
        get => Contact.PhoneNumber;
        set
        {
            if (Contact.PhoneNumber != value)
            {
                Contact.PhoneNumber = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Электронная почта для привязки к View.
    /// </summary>
    public string Email
    {
        get => Contact.Email;
        set
        {
            if (Contact.Email != value)
            {
                Contact.Email = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Команда сохранения контакта.
    /// </summary>
    public ICommand SaveCommand { get; }

    /// <summary>
    /// Команда загрузки контакта.
    /// </summary>
    public ICommand LoadCommand { get; }

    public event PropertyChangedEventHandler PropertyChanged;

    public MainVM()
    {
        Contact = new Contact();
        _serializer = new ContactSerializer();
        SaveCommand = new SaveCommand(this, _serializer);
        LoadCommand = new LoadCommand(this, _serializer);
    }

    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
