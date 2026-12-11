using System;
using System.Collections.Generic;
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

    private static List<ItemStack> LoadStacks(string path)
    {
        List<ItemStack> stacks = new List<ItemStack>();
        foreach (string line in File.ReadAllLines(path))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] parts = line.Split('|');
            int count;
            if (parts.Length != 2 || !int.TryParse(parts[1], out count))
                throw new FormatException("Неверная строка файла: " + line);
            stacks.Add(new ItemStack(parts[0], count));
        }
        return stacks;
    }

    private static void ShowStacks(List<ItemStack> stacks)
    {
        for (int i = 0; i < stacks.Count; i++)
            Console.WriteLine((i + 1) + " - " + stacks[i]);
    }

    public static void Main()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "stacks.txt");
        List<ItemStack> stacks = LoadStacks(path);

        while (true)
        {
            Console.WriteLine("\n1 - Создать стопку");
            Console.WriteLine("2 - Объединить стопки");
            Console.WriteLine("3 - Разделить стопку");
            Console.WriteLine("4 - Сравнить стопки");
            Console.WriteLine("5 - Показать все стопки");
            Console.WriteLine("6 - Уменьшить стопку");
            Console.WriteLine("0 - Выход");
            int choice = ReadInt("Команда: ");
            if (choice == 0) break;

            try
            {
                if (choice == 1)
                {
                    Console.Write("Название предмета: ");
                    string item = Console.ReadLine();
                    int count = ReadInt("Количество: ");
                    stacks.Add(new ItemStack(item, count));
                }
                else if (choice == 2)
                {
                    ShowStacks(stacks);
                    int first = ReadInt("Номер первой стопки: ") - 1;
                    int second = ReadInt("Номер второй стопки: ") - 1;
                    ItemStack result = stacks[first] + stacks[second];
                    int max = Math.Max(first, second);
                    int min = Math.Min(first, second);
                    stacks.RemoveAt(max);
                    stacks.RemoveAt(min);
                    stacks.Add(result);
                }
                else if (choice == 3)
                {
                    ShowStacks(stacks);
                    int index = ReadInt("Номер стопки: ") - 1;
                    int parts = ReadInt("На сколько частей разделить: ");
                    List<ItemStack> result = stacks[index].Split(parts);
                    stacks.RemoveAt(index);
                    stacks.AddRange(result);
                }
                else if (choice == 4)
                {
                    ShowStacks(stacks);
                    int first = ReadInt("Первая стопка: ") - 1;
                    int second = ReadInt("Вторая стопка: ") - 1;
                    Console.WriteLine(stacks[first] == stacks[second] ? "Стопки равны." : "Стопки не равны.");
                }
                else if (choice == 5)
                    ShowStacks(stacks);
                else if (choice == 6)
                {
                    ShowStacks(stacks);
                    int index = ReadInt("Номер стопки: ") - 1;
                    int amount = ReadInt("Сколько предметов убрать: ");
                    ItemStack result = stacks[index] - amount;
                    if (result.Count == 0)
                        stacks.RemoveAt(index);
                    else
                        stacks[index] = result;
                }
                else
                    Console.WriteLine("Неизвестная команда.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Операция не выполнена: " + ex.Message);
            }
        }
    }
}
