using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

public class Program
{
    public static List<SaveEntry> LoadIndex(string indexPath)
    {
        try
        {
            if (!File.Exists(indexPath))
            {
                Console.WriteLine("Файл индекса не найден.");
                return null;
            }

            string json = File.ReadAllText(indexPath);
            List<SaveEntry> entries = JsonConvert.DeserializeObject<List<SaveEntry>>(json);
            if (entries == null)
            {
                Console.WriteLine("Не удалось прочитать список сохранений.");
                return null;
            }
            return entries;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка чтения индекса: " + ex.Message);
            return null;
        }
    }

    public static SaveData LoadSave(string savesDirectory, SaveEntry entry)
    {
        string path = Path.Combine(savesDirectory, entry.FileName);
        try
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл сохранения не найден: " + entry.FileName);
                return null;
            }

            string json = File.ReadAllText(path);
            SaveData save = JsonConvert.DeserializeObject<SaveData>(json);
            if (save == null)
            {
                Console.WriteLine("Файл сохранения имеет неправильный формат.");
                return null;
            }
            if (save.Position == null)
                save.Position = new Position();
            if (save.Inventory == null)
                save.Inventory = new List<string>();
            return save;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка чтения сохранения: " + ex.Message);
            return null;
        }
    }

    public static void PrintSave(SaveEntry entry, SaveData save)
    {
        Console.WriteLine("\nСохранение: " + entry.Name);
        Console.WriteLine("Персонаж: " + save.Character);
        Console.WriteLine("Карта: " + save.Map);
        Console.WriteLine("Координаты: X = " + save.Position.X + ", Y = " + save.Position.Y);
        Console.WriteLine("Здоровье: " + save.Health);
        Console.WriteLine("Инвентарь:");
        foreach (string item in save.Inventory)
            Console.WriteLine("- " + item);
    }

    public static SaveEntry FindByName(List<SaveEntry> entries, string name)
    {
        foreach (SaveEntry entry in entries)
        {
            if (string.Equals(entry.Name, name, StringComparison.OrdinalIgnoreCase))
                return entry;
        }
        return null;
    }

    public static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
    {
        try
        {
            Directory.CreateDirectory(savesDirectory);
            string path = Path.Combine(savesDirectory, entry.FileName);
            string json = JsonConvert.SerializeObject(save, Formatting.Indented);
            File.WriteAllText(path, json);
            Console.WriteLine("Сохранение записано.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка записи сохранения: " + ex.Message);
        }
    }

    public static void SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        try
        {
            string directory = Path.GetDirectoryName(indexPath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            JsonSerializerSettings settings = new JsonSerializerSettings();
            settings.DateFormatString = "yyyy-MM-dd'T'HH:mm:ss";
            string json = JsonConvert.SerializeObject(entries, Formatting.Indented, settings);
            File.WriteAllText(indexPath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка записи индекса: " + ex.Message);
        }
    }

    public static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string source = Path.Combine(savesDirectory, entry.FileName);
        string destination = Path.Combine(backupsDirectory, entry.FileName);
        try
        {
            if (!File.Exists(source))
            {
                Console.WriteLine("Исходное сохранение не найдено.");
                return;
            }
            Directory.CreateDirectory(backupsDirectory);
            File.Copy(source, destination, true);
            Console.WriteLine("Резервная копия создана.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка создания резервной копии: " + ex.Message);
        }
    }

    public static void RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string source = Path.Combine(backupsDirectory, entry.FileName);
        string destination = Path.Combine(savesDirectory, entry.FileName);
        try
        {
            if (!File.Exists(source))
            {
                Console.WriteLine("Резервная копия не найдена. Данные не изменены.");
                return;
            }
            Directory.CreateDirectory(savesDirectory);
            File.Copy(source, destination, true);
            Console.WriteLine("Сохранение восстановлено.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка восстановления: " + ex.Message);
        }
    }

    public static void DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
    {
        string path = Path.Combine(savesDirectory, entry.FileName);
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
                Console.WriteLine("Файл сохранения удалён.");
            }
            else
            {
                Console.WriteLine("Файл сохранения отсутствует. Запись всё равно будет удалена из индекса.");
            }

            entries.Remove(entry);
            SaveIndex(indexPath, entries);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка удаления сохранения: " + ex.Message);
        }
    }

    private static void EditSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
    {
        SaveData save = LoadSave(savesDirectory, entry);
        if (save == null)
            return;

        Console.Write("Новая карта (Enter — оставить без изменений): ");
        string map = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(map))
            save.Map = map;

        Console.Write("Новая координата X (Enter — без изменений): ");
        string x = Console.ReadLine();
        int newX;
        if (int.TryParse(x, out newX))
            save.Position.X = newX;

        Console.Write("Новая координата Y (Enter — без изменений): ");
        string y = Console.ReadLine();
        int newY;
        if (int.TryParse(y, out newY))
            save.Position.Y = newY;

        Console.Write("Новое здоровье (Enter — без изменений): ");
        string health = Console.ReadLine();
        int newHealth;
        if (int.TryParse(health, out newHealth))
            save.Health = newHealth;

        Console.Write("Новый инвентарь через запятую (Enter — без изменений): ");
        string inventory = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(inventory))
        {
            save.Inventory = inventory.Split(',').Select(item => item.Trim()).Where(item => item != "").ToList();
        }

        SaveGame(savesDirectory, entry, save);
        entry.UpdatedAt = DateTime.Now;
        SaveIndex(indexPath, entries);
    }

    private static SaveEntry AskEntry(List<SaveEntry> entries)
    {
        Console.Write("Введите имя сохранения: ");
        string name = Console.ReadLine();
        SaveEntry entry = FindByName(entries, name ?? "");
        if (entry == null)
            Console.WriteLine("Сохранение не найдено.");
        return entry;
    }

    private static void ShowList(List<SaveEntry> entries)
    {
        Console.WriteLine("\nСписок сохранений:");
        foreach (SaveEntry entry in entries)
            Console.WriteLine(entry.Name + " | " + entry.FileName + " | " + entry.UpdatedAt);
    }

    public static void Main()
    {
        string baseDirectory = AppContext.BaseDirectory;
        string indexPath = Path.Combine(baseDirectory, "index.json");
        string savesDirectory = Path.Combine(baseDirectory, "saves");
        string backupsDirectory = Path.Combine(baseDirectory, "backups");

        Directory.CreateDirectory(savesDirectory);
        Directory.CreateDirectory(backupsDirectory);
        List<SaveEntry> entries = LoadIndex(indexPath);
        if (entries == null)
            return;

        while (true)
        {
            Console.WriteLine("\n===== МЕНЕДЖЕР СОХРАНЕНИЙ =====");
            Console.WriteLine("1 - Показать список сохранений");
            Console.WriteLine("2 - Посмотреть сохранение");
            Console.WriteLine("3 - Изменить сохранение");
            Console.WriteLine("4 - Создать резервную копию");
            Console.WriteLine("5 - Восстановить резервную копию");
            Console.WriteLine("6 - Удалить сохранение");
            Console.WriteLine("0 - Выход");
            Console.Write("Выберите действие: ");
            string choice = Console.ReadLine();

            if (choice == "0")
                break;
            else if (choice == "1")
                ShowList(entries);
            else if (choice == "2")
            {
                SaveEntry entry = AskEntry(entries);
                if (entry != null)
                {
                    SaveData save = LoadSave(savesDirectory, entry);
                    if (save != null)
                        PrintSave(entry, save);
                }
            }
            else if (choice == "3")
            {
                SaveEntry entry = AskEntry(entries);
                if (entry != null)
                    EditSave(savesDirectory, indexPath, entries, entry);
            }
            else if (choice == "4")
            {
                SaveEntry entry = AskEntry(entries);
                if (entry != null)
                    CreateBackup(savesDirectory, backupsDirectory, entry);
            }
            else if (choice == "5")
            {
                SaveEntry entry = AskEntry(entries);
                if (entry != null)
                    RestoreBackup(savesDirectory, backupsDirectory, entry);
            }
            else if (choice == "6")
            {
                SaveEntry entry = AskEntry(entries);
                if (entry != null)
                    DeleteSave(savesDirectory, indexPath, entries, entry);
            }
            else
                Console.WriteLine("Неверная команда.");
        }
    }
}
