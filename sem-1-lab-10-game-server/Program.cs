using System;
using System.Diagnostics;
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

    private static void Benchmark(GameServer server, string login)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        for (int i = 0; i < 10000; i++)
            server.FindByLoginInList(login);
        stopwatch.Stop();
        double listTime = stopwatch.Elapsed.TotalMilliseconds;

        stopwatch.Restart();
        for (int i = 0; i < 10000; i++)
            server.FindByLogin(login);
        stopwatch.Stop();

        Console.WriteLine("Поиск в списке: " + listTime + " мс");
        Console.WriteLine("Поиск в словаре: " + stopwatch.Elapsed.TotalMilliseconds + " мс");
    }

    public static void Main()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "players.csv");
        GameServer server = GameServer.Load(path);

        while (true)
        {
            Console.WriteLine("\n1 - Подключить игрока");
            Console.WriteLine("2 - Отключить игрока");
            Console.WriteLine("3 - Показать всех игроков");
            Console.WriteLine("4 - Найти игрока");
            Console.WriteLine("5 - Изменить характеристики");
            Console.WriteLine("6 - Показать информацию об игроке");
            Console.WriteLine("7 - Сравнить скорость поиска");
            Console.WriteLine("0 - Выход");
            int choice = ReadInt("Команда: ");
            if (choice == 0) break;

            try
            {
                if (choice == 1)
                {
                    Console.Write("Логин: ");
                    string login = Console.ReadLine();
                    int level = ReadInt("Уровень: ");
                    int health = ReadInt("Здоровье: ");
                    server.ConnectPlayer(login, level, health);
                }
                else if (choice == 2)
                {
                    Console.Write("Логин: ");
                    if (!server.DisconnectPlayer(Console.ReadLine()))
                        Console.WriteLine("Игрок не найден.");
                }
                else if (choice == 3)
                {
                    foreach (Player player in server.Players)
                        Console.WriteLine(player);
                }
                else if (choice == 4 || choice == 6)
                {
                    Console.Write("Логин: ");
                    Player player = server.FindByLogin(Console.ReadLine());
                    if (player == null) Console.WriteLine("Игрок не найден.");
                    else Console.WriteLine(player);
                }
                else if (choice == 5)
                {
                    Console.Write("Логин: ");
                    string login = Console.ReadLine();
                    int level = ReadInt("Новый уровень: ");
                    int health = ReadInt("Новое здоровье: ");
                    if (!server.ChangePlayer(login, level, health))
                        Console.WriteLine("Игрок не найден.");
                }
                else if (choice == 7)
                {
                    Console.Write("Логин для проверки (например PixelMage): ");
                    string login = Console.ReadLine();
                    Benchmark(server, login);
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
