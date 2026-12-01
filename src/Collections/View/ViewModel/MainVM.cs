using System.Collections.ObjectModel;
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
    private readonly ContactSerializer _serializer = new ContactSerializer();
    private Contact _selectedContact;
    private Contact _editableContact;
    private bool _isAdding;
    private bool _isEditing;

    public ObservableCollection<Contact> Contacts { get; set; }

    /// <summary>
    /// Контакт, отображаемый и редактируемый на правой панели.
    /// </summary>
    public Contact EditableContact
    {
        get => _editableContact;
        set
        {
            _editableContact = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// Выбранный в левом списке контакт.
    /// </summary>
    public Contact SelectedContact
    {
        get => _selectedContact;
        set
        {
            if (_selectedContact == value) return;

            _selectedContact = value;

            // При выборе другого контакта отменяем режим добавления/редактирования
            IsAdding = false;
            IsEditing = false;

            // Отображаем выбранный контакт справа (или пустой, если выделение снято)
            EditableContact = _selectedContact != null
                ? (Contact)_selectedContact.Clone()
                : new Contact();

            EditableContact.ValidateAll();

            OnPropertyChanged();
            UpdateStateProperties();
        }
    }

    /// <summary>
    /// Возвращает true если происходит добавление, иначе false.
    /// </summary>
    public bool IsAdding
    {
        get => _isAdding;
        set
        {
            _isAdding = value;
            OnPropertyChanged();
            UpdateStateProperties();
        }
    }

    /// <summary>
    /// Возвращает true если происходит зименение, иначе false.
    /// </summary>
    public bool IsEditing
    {
        get => _isEditing;
        set
        {
            _isEditing = value;
            OnPropertyChanged();
            UpdateStateProperties();
        }
    }

    // Вычисляемые свойства для привязки View
    public bool IsEditMode => IsAdding || IsEditing;
    public bool IsReadOnly => !IsEditMode;
    public bool CanAdd => !IsEditMode;
    public bool CanEdit => !IsEditMode && SelectedContact != null;
    public bool CanRemove => !IsEditMode && SelectedContact != null;

    /// <summary>
    /// Команда добавления контакта.
    /// </summary>
    public ICommand AddCommand { get; }
    /// <summary>
    /// Команда изменения контакта.
    /// </summary>
    public ICommand EditCommand { get; }
    /// <summary>
    /// Команда удаления контакта.
    /// </summary>
    public ICommand RemoveCommand { get; }
    /// <summary>
    /// Команда применения изменений.
    /// </summary>
    public ICommand ApplyCommand { get; }

    public MainVM()
    {
        Contacts = _serializer.Load();
        EditableContact = new Contact();

        AddCommand = new RelayCommand(_ => StartAdd(), _ => CanAdd);
        EditCommand = new RelayCommand(_ => StartEdit(), _ => CanEdit);
        RemoveCommand = new RelayCommand(_ => RemoveContact(), _ => CanRemove);
        ApplyCommand = new RelayCommand(_ => ApplyChanges(), _ => IsEditMode 
            && EditableContact != null && !EditableContact.HasErrors);
    }

    /// <summary>
    /// Начинает добавление нового контакта.
    /// </summary>
    private void StartAdd()
    {
        _selectedContact = null;
        OnPropertyChanged(nameof(SelectedContact));

        EditableContact = new Contact();
        EditableContact.ValidateAll();

        IsEditing = false;
        IsAdding = true;
    }

    /// <summary>
    /// Начинает изменение выбранного контакта.
    /// </summary>
    private void StartEdit()
    {
        if (SelectedContact == null) return;
        EditableContact = (Contact)SelectedContact.Clone();
        IsAdding = false;
        IsEditing = true;
    }

    /// <summary>
    /// Применяет изменения.
    /// </summary>
    private void ApplyChanges()
    {
        if (IsAdding)
        {
            var newContact = (Contact)EditableContact.Clone();
            Contacts.Add(newContact);
            IsAdding = false;
            SelectedContact = newContact;
        }
        else if (IsEditing && SelectedContact != null)
        {
            SelectedContact.Name = EditableContact.Name;
            SelectedContact.PhoneNumber = EditableContact.PhoneNumber;
            SelectedContact.Email = EditableContact.Email;
            IsEditing = false;
        }

        _serializer.Save(Contacts);
    }

    /// <summary>
    /// Удаляет выбранный контакт.
    /// </summary>
    private void RemoveContact()
    {
        if (SelectedContact == null) return;

        int index = Contacts.IndexOf(SelectedContact);
        Contacts.Remove(SelectedContact);
        _serializer.Save(Contacts);

        if (Contacts.Count == 0)
        {
            SelectedContact = null;
        }
        else if (index < Contacts.Count)
        {
            SelectedContact = Contacts[index];
        }
        else
        {
            SelectedContact = Contacts[Contacts.Count - 1];
        }
    }

    /// <summary>
    /// Полностью обновляет состояние.
    /// </summary>
    private void UpdateStateProperties()
    {
        OnPropertyChanged(nameof(IsEditMode));
        OnPropertyChanged(nameof(IsReadOnly));
        OnPropertyChanged(nameof(CanAdd));
        OnPropertyChanged(nameof(CanEdit));
        OnPropertyChanged(nameof(CanRemove));
        CommandManager.InvalidateRequerySuggested();
    }

    /// <summary>
    /// Событие изменения свойств.
    /// </summary>
    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
