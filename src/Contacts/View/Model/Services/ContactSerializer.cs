using System.IO;

using Newtonsoft.Json;

namespace View.Model.Services;

/// <summary>
/// Сервис для сериализации и десериализации контакта в формат JSON.
/// </summary>
public class ContactSerializer
{
    /// <summary>
    /// Путь к файлу сохранения по умолчанию.
    /// </summary>
    public string FilePath { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        "Contacts",
        "contacts.json");

    /// <summary>
    /// Сохраняет контакт в файл.
    /// </summary>
    /// <param name="contact">Сохраняемый контакт.</param>
    public void Save(Contact contact)
    {
        string directory = Path.GetDirectoryName(FilePath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonConvert.SerializeObject(contact, Formatting.Indented);
        File.WriteAllText(FilePath, json);
    }

    /// <summary>
    /// Загружает контакт из файла.
    /// </summary>
    /// <returns>Загруженный контакт или новый пустой контакт, если файл не найден.</returns>
    public Contact Load()
    {
        if (!File.Exists(FilePath))
        {
            return new Contact();
        }

        string json = File.ReadAllText(FilePath);
        return JsonConvert.DeserializeObject<Contact>(json) ?? new Contact();
    }
}
