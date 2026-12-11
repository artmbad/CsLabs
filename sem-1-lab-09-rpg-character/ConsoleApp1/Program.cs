using System;
using System.IO;

public class Program
{
    private static int ReadInt(string message)
    {
        Console.Write(message);
        int value;
        while (!int.TryParse(Console.ReadLine(), out value))
            Console.Write("Введите целое число: ");
        return value;
    }

    private static Character LoadCharacter(string path)
    {
        string[] parts = File.ReadAllText(path).Trim().Split('|');
        if (parts.Length != 8)
            throw new FormatException("В character.txt должно быть 8 полей.");

        return new Character(parts[0], parts[1], int.Parse(parts[2]), int.Parse(parts[3]),
            int.Parse(parts[4]), int.Parse(parts[5]), int.Parse(parts[6]), int.Parse(parts[7]));
    }

    public static void Main()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "character.txt");
        Character character = LoadCharacter(path);

        while (true)
        {
            Console.WriteLine("\n1 - Информация о персонаже");
            Console.WriteLine("2 - Получить урон");
            Console.WriteLine("3 - Восстановить здоровье");
            Console.WriteLine("4 - Получить опыт");
            Console.WriteLine("5 - Получить золото");
            Console.WriteLine("6 - Потратить золото");
            Console.WriteLine("7 - Повысить уровень");
            Console.WriteLine("0 - Выход");
            int choice = ReadInt("Команда: ");
            if (choice == 0) break;

            try
            {
                if (choice == 1) character.PrintInfo();
                else if (choice == 2) character.TakeDamage(ReadInt("Урон: "));
                else if (choice == 3) character.Heal(ReadInt("Количество лечения: "));
                else if (choice == 4) character.GainExperience(ReadInt("Опыт: "));
                else if (choice == 5) character.AddGold(ReadInt("Золото: "));
                else if (choice == 6) character.SpendGold(ReadInt("Сколько потратить: "));
                else if (choice == 7) character.LevelUp();
                else Console.WriteLine("Неизвестная команда.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Операция не выполнена: " + ex.Message);
            }
        }
    }
}
