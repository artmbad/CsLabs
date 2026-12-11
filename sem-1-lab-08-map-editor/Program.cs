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

    public static void Main()
    {
        string mapPath = Path.Combine(AppContext.BaseDirectory, "map.txt");
        Map map = Map.Load(mapPath);
        MapSnapshot snapshot = null;
        string savedMapPath = Path.Combine(AppContext.BaseDirectory, "map-save.txt");

        while (true)
        {
            Console.WriteLine("\n1 - Показать карту");
            Console.WriteLine("2 - Изменить клетку");
            Console.WriteLine("3 - Переместить игрока");
            Console.WriteLine("4 - Создать снимок карты");
            Console.WriteLine("5 - Восстановить снимок");
            Console.WriteLine("6 - Сохранить карту в файл");
            Console.WriteLine("7 - Загрузить карту из файла");
            Console.WriteLine("0 - Выход");
            int choice = ReadInt("Выберите команду: ");

            try
            {
                if (choice == 0) break;
                if (choice == 1) map.Print();
                else if (choice == 2)
                {
                    int x = ReadInt("X: ");
                    int y = ReadInt("Y: ");
                    Console.WriteLine("1 - Земля, 2 - Стена, 3 - Вода, 4 - Лава");
                    int type = ReadInt("Тип: ");
                    if (type < 1 || type > 4)
                        Console.WriteLine("Неизвестный тип клетки.");
                    else
                        map.SetCell(new Position(x, y), (CellType)(type - 1));
                }
                else if (choice == 3)
                {
                    int x = ReadInt("Новая X: ");
                    int y = ReadInt("Новая Y: ");
                    map.MovePlayer(new Position(x, y));
                }
                else if (choice == 4)
                {
                    snapshot = map.CreateSnapshot();
                    Console.WriteLine("Снимок создан.");
                }
                else if (choice == 5)
                {
                    if (snapshot == null) Console.WriteLine("Сначала создайте снимок.");
                    else map.Restore(snapshot);
                }
                else if (choice == 6)
                {
                    map.Save(savedMapPath);
                    Console.WriteLine("Карта сохранена: " + savedMapPath);
                }
                else if (choice == 7)
                {
                    if (File.Exists(savedMapPath)) map = Map.Load(savedMapPath);
                    else Console.WriteLine("Файл сохранения карты не найден.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }
    }
}
