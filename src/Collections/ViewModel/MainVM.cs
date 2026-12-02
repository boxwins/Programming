using System.Collections.ObjectModel;
using System.ComponentModel;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Model;
using Model.Services;

namespace View.ViewModel;

/// <summary>
/// ViewModel для главного окна приложения.
/// </summary>
public partial class MainVM : ObservableObject
{
    private readonly ContactSerializer _serializer = new ContactSerializer();
    public ObservableCollection<Contact> Contacts { get; set; }

    [ObservableProperty]
    private Contact _editableContact;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanEdit))]
    [NotifyPropertyChangedFor(nameof(CanRemove))]
    [NotifyCanExecuteChangedFor(nameof(EditCommand))]
    [NotifyCanExecuteChangedFor(nameof(RemoveCommand))]
    private Contact _selectedContact;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEditMode))]
    [NotifyPropertyChangedFor(nameof(IsReadOnly))]
    [NotifyPropertyChangedFor(nameof(CanAdd))]
    [NotifyPropertyChangedFor(nameof(CanEdit))]
    [NotifyPropertyChangedFor(nameof(CanRemove))]
    [NotifyCanExecuteChangedFor(nameof(AddCommand))]
    [NotifyCanExecuteChangedFor(nameof(EditCommand))]
    [NotifyCanExecuteChangedFor(nameof(RemoveCommand))]
    [NotifyCanExecuteChangedFor(nameof(ApplyCommand))]
    private bool _isAdding;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEditMode))]
    [NotifyPropertyChangedFor(nameof(IsReadOnly))]
    [NotifyPropertyChangedFor(nameof(CanAdd))]
    [NotifyPropertyChangedFor(nameof(CanEdit))]
    [NotifyPropertyChangedFor(nameof(CanRemove))]
    [NotifyCanExecuteChangedFor(nameof(AddCommand))]
    [NotifyCanExecuteChangedFor(nameof(EditCommand))]
    [NotifyCanExecuteChangedFor(nameof(RemoveCommand))]
    [NotifyCanExecuteChangedFor(nameof(ApplyCommand))]
    private bool _isEditing;

    // Вычисляемые свойства для привязки View

    /// <summary>
    /// Возвращает true если состояние редактирования, иначе false.
    /// </summary>
    public bool IsEditMode => IsAdding || IsEditing;
    /// <summary>
    /// Возвращает true если состояние только для чтения, иначе false.
    /// </summary>
    public bool IsReadOnly => !IsEditMode;
    /// <summary>
    /// Возвращает true если можно добавить новый контакт, иначе false.
    /// </summary>
    public bool CanAdd => !IsEditMode;
    /// <summary>
    /// Возвращает true если можно начать редактировать, иначе false.
    /// </summary>
    public bool CanEdit => !IsEditMode && SelectedContact != null;
    /// <summary>
    /// Возвращает true если можно удалить контакт, иначе false.
    /// </summary>
    public bool CanRemove => !IsEditMode && SelectedContact != null;

    public MainVM()
    {
        Contacts = _serializer.Load();
        EditableContact = new Contact();
    }

    /// <summary>
    /// Вызывается при изменении SelectedContact.
    /// </summary>
    /// <param name="value">Значение.</param>
    partial void OnSelectedContactChanged(Contact value)
    {
        IsAdding = false;
        IsEditing = false;

        EditableContact = value != null
            ? (Contact)value.Clone()
            : new Contact();
        EditableContact.ValidateAll();
    }

    /// <summary>
    /// Вызывается при изменении EditableContact.
    /// </summary>
    /// <param name="oldValue">Ставое значение.</param>
    /// <param name="newValue">Новое значение.</param>
    partial void OnEditableContactChanged(Contact oldValue, Contact newValue)
    {
        if (oldValue != null)
            oldValue.ErrorsChanged -= EditableContact_ErrorsChanged;

        if (newValue != null)
            newValue.ErrorsChanged += EditableContact_ErrorsChanged;

        ApplyCommand.NotifyCanExecuteChanged();
    }

    /// <summary>
    /// Вызывается при изменении ошибок изменяемого контакта.
    /// </summary>
    private void EditableContact_ErrorsChanged(object sender, DataErrorsChangedEventArgs e)
    {
        ApplyCommand.NotifyCanExecuteChanged();
    }

    /// <summary>
    /// Команда добавить новый контакт.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanAdd))]
    private void Add()
    {
        SelectedContact = null;
        EditableContact = new Contact();
        EditableContact.ValidateAll();
        IsEditing = false;
        IsAdding = true;
    }

    /// <summary>
    /// Команда изменить выбранный контакт.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanEdit))]
    private void Edit()
    {
        if (SelectedContact == null) return;
        EditableContact = (Contact)SelectedContact.Clone();
        EditableContact.ValidateAll();
        IsAdding = false;
        IsEditing = true;
    }

    /// <summary>
    /// Команда удалить выбранный контакт.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanRemove))]
    private void Remove()
    {
        if (SelectedContact == null) return;

        int index = Contacts.IndexOf(SelectedContact);
        Contacts.Remove(SelectedContact);
        _serializer.Save(Contacts);

        if (Contacts.Count == 0)
            SelectedContact = null;
        else if (index < Contacts.Count)
            SelectedContact = Contacts[index];
        else
            SelectedContact = Contacts[Contacts.Count - 1];
    }

    /// <summary>
    /// Возвращает true если можно применить изменения, иначе false.
    /// </summary>
    private bool CanApply() => IsEditMode && EditableContact != null && !EditableContact.HasErrors;

    /// <summary>
    /// Команда применить изменения.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanApply))]
    private void Apply()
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
}
