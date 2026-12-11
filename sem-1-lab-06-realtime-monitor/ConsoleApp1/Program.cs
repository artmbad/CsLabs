using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        string measurementsPath = Path.Combine(AppContext.BaseDirectory, "measurements.txt");
        Monitor.LoadMeasurements(measurementsPath);

        ServerMonitor monitor = new ServerMonitor();
        monitor.DataReceived += Monitor.OnDataReceived;
        Console.WriteLine("Мониторинг запущен.");
        Console.WriteLine("Для завершения нажмите Enter.");
        monitor.Start();
        Console.ReadLine();
        monitor.Stop();
    }
}
