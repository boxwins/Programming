using System.Collections;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

using Newtonsoft.Json;

namespace View.Model;

public class Contact : INotifyPropertyChanged, INotifyDataErrorInfo, ICloneable
{
    private readonly Dictionary<string, List<string>> _errors = new Dictionary<string, List<string>>();
    private string _name;
    private string _phoneNumber;
    private string _email;

    /// <summary>
    /// Имя контакта.
    /// </summary>
    public string Name
    {
        get => _name;
        set
        {
            if (_name != value)
            {
                _name = value;
                ValidateName();
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Номер телефона.
    /// </summary>
    public string PhoneNumber
    {
        get => _phoneNumber;
        set
        {
            if (_phoneNumber != value)
            {
                _phoneNumber = value;
                ValidatePhoneNumber();
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Электронная почта.
    /// </summary>
    public string Email
    {
        get => _email;
        set
        {
            if (_email != value)
            {
                _email = value;
                ValidateEmail();
                OnPropertyChanged();
            }
        }
    }

    [JsonIgnore]
    public bool HasErrors => _errors.Any();

    public event PropertyChangedEventHandler PropertyChanged;
    public event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;

    public Contact() { }

    public Contact(string name, string phoneNumber, string email)
    {
        Name = name;
        PhoneNumber = phoneNumber;
        Email = email;
    }

    /// <summary>
    /// Возвращает список ошибок для конкретного свойства.
    /// </summary>
    /// <param name="propertyName">Имя свойства.</param>
    /// <returns>Список ошибок.</returns>
    public IEnumerable GetErrors(string propertyName)
    {
        if (string.IsNullOrEmpty(propertyName) || !_errors.ContainsKey(propertyName))
            return null;
        return _errors[propertyName];
    }

    /// <summary>
    /// Проводит валидацию всех свойств.
    /// </summary>
    public void ValidateAll()
    {
        ValidateName();
        ValidatePhoneNumber();
        ValidateEmail();
    }

    /// <summary>
    /// Проводит валидацию имени.
    /// </summary>
    private void ValidateName()
    {
        ClearErrors(nameof(Name));
        if (string.IsNullOrWhiteSpace(Name))
        {
            AddError(nameof(Name), "Name cannot be empty.");
        }
        else if (Name.Length > 100)
        {
            AddError(nameof(Name), "Name cannot be longer than 100 characters.");
        }
    }

    /// <summary>
    /// Проводит валидацию номера телефона.
    /// </summary>
    private void ValidatePhoneNumber()
    {
        ClearErrors(nameof(PhoneNumber));
        if (string.IsNullOrWhiteSpace(PhoneNumber))
        {
            AddError(nameof(PhoneNumber), "Phone Number cannot be empty.");
        }
        else if (PhoneNumber.Length > 100)
        {
            AddError(nameof(PhoneNumber), "Phone Number cannot be longer than 100 characters.");
        }
        else if (!Regex.IsMatch(PhoneNumber, @"^[0-9+\-()\s]+$"))
        {
            AddError(nameof(PhoneNumber), "Phone Number can contains only digits and symbols '+-() '. Example: +7 (999) 111-22-33");
        }
    }

    /// <summary>
    /// Проводит валидацию электронной почты.
    /// </summary>
    private void ValidateEmail()
    {
        ClearErrors(nameof(Email));
        if (string.IsNullOrWhiteSpace(Email))
        {
            AddError(nameof(Email), "Email cannot be empty.");
        }
        else if (Email.Length > 100)
        {
            AddError(nameof(Email), "Email cannot be longer than 100 characters.");
        }
        else if (!Email.Contains("@"))
        {
            AddError(nameof(Email), "Email must contain '@' symbol.");
        }
    }

    /// <summary>
    /// Добавляет ошибку в список ошибок свойства.
    /// </summary>
    /// <param name="propertyName">Имя свойста.</param>
    /// <param name="error">Ошибка.</param>
    private void AddError(string propertyName, string error)
    {
        if (!_errors.ContainsKey(propertyName))
            _errors[propertyName] = new List<string>();

        if (!_errors[propertyName].Contains(error))
        {
            _errors[propertyName].Add(error);
            OnErrorsChanged(propertyName);
        }
    }

    /// <summary>
    /// Очишает список ошибок свойства.
    /// </summary>
    /// <param name="propertyName">Имя свойства.</param>
    private void ClearErrors(string propertyName)
    {
        if (_errors.Remove(propertyName))
        {
            OnErrorsChanged(propertyName);
        }
    }

    private void OnErrorsChanged(string propertyName)
    {
        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        OnPropertyChanged(nameof(HasErrors));
    }

    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public object Clone() => new Contact(Name, PhoneNumber, Email);
}
