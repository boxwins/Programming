namespace View.Model;

/// <summary>
/// Класс, описывающий контакт.
/// </summary>
public class Contact
{
    /// <summary>
    /// Имя контакта.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Электронная почта.
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// Номер телефона.
    /// </summary>
    public string PhoneNumber { get; set; }

    /// <summary>
    /// Создаёт пустой экземпляр контакта.
    /// </summary>
    public Contact() { }

    /// <summary>
    /// Создаёт экземпляр контакта с заданными данными.
    /// </summary>
    public Contact(string name, string email, string phoneNumber)
    {
        Name = name;
        Email = email;
        PhoneNumber = phoneNumber;
    }
}
