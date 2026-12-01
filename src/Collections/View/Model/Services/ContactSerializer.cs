using System.Collections.ObjectModel;
using System.IO;

using Newtonsoft.Json;

namespace View.Model.Services;

/// <summary>
/// Сервис для сериализации и десериализации контактов в формат JSON.
/// </summary>
public class ContactSerializer
{
    /// <summary>
    /// Путь к файлу сохранения по умолчанию.
    /// </summary>
    public string FilePath { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        "Contacts",
        "contacts_list.json");

    /// <summary>
    /// Сохраняет контакты в файл.
    /// </summary>
    /// <param name="contact">Сохраняемый контакт.</param>
    public void Save(ObservableCollection<Contact> contacts)
    {
        string directory = Path.GetDirectoryName(FilePath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonConvert.SerializeObject(contacts, Formatting.Indented);
        File.WriteAllText(FilePath, json);
    }

    /// <summary>
    /// Загружает контакты из файла.
    /// </summary>
    /// <returns>Загруженные контакты или новая пустая коллекция контактов, если файл не найден.</returns>
    public ObservableCollection<Contact> Load()
    {
        if (!File.Exists(FilePath))
        {
            return new ObservableCollection<Contact>();
        }

        string json = File.ReadAllText(FilePath);
        return JsonConvert.DeserializeObject<ObservableCollection<Contact>>(json)
               ?? new ObservableCollection<Contact>();
    }
}
