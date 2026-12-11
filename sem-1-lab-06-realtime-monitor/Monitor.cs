using System;
using System.Globalization;
using System.IO;

public class Monitor
{
    private static readonly int[] CpuHistory = new int[20];
    private static readonly int[] RamHistory = new int[20];
    private static readonly int[] TemperatureHistory = new int[20];
    private static readonly object Sync = new object();

    public static void AddMeasurement(int[] history, int value)
    {
        for (int i = 0; i < history.Length - 1; i++)
            history[i] = history[i + 1];
        history[history.Length - 1] = value;
    }

    public static string RenderGraph(int[] values)
    {
        int value = 0;
        if (values != null && values.Length > 0)
            value = values[values.Length - 1];

        if (value < 0)
            value = 0;
        if (value > 100)
            value = 100;

        int filled = (int)Math.Round(value / 5.0, MidpointRounding.AwayFromZero);
        return new string('#', filled) + new string('.', 20 - filled);
    }

    public static void LoadMeasurements(string path)
    {
        if (!File.Exists(path))
            return;

        string[] lines = File.ReadAllLines(path);
        foreach (string line in lines)
        {
            string[] parts = line.Split('|');
            int cpu;
            int ram;
            int temperature;
            if (parts.Length == 3 &&
                int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out cpu) &&
                int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out ram) &&
                int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out temperature))
            {
                AddMeasurement(CpuHistory, cpu);
                AddMeasurement(RamHistory, ram);
                AddMeasurement(TemperatureHistory, temperature);
            }
        }
    }

    public static void OnDataReceived(double cpu, double ram, double temperature)
    {
        lock (Sync)
        {
            AddMeasurement(CpuHistory, (int)Math.Round(cpu));
            AddMeasurement(RamHistory, (int)Math.Round(ram));
            AddMeasurement(TemperatureHistory, (int)Math.Round(temperature));
            PrintStatusInsideLock(cpu, ram, temperature);
        }
    }

    public static void PrintStatus()
    {
        lock (Sync)
        {
            PrintStatusInsideLock(CpuHistory[19], RamHistory[19], TemperatureHistory[19]);
        }
    }

    private static void PrintStatusInsideLock(double cpu, double ram, double temperature)
    {
        Console.Clear();
        Console.WriteLine("МОНИТОРИНГ СЕРВЕРА — последние 20 измерений");
        Console.WriteLine("Для завершения нажмите Enter.\n");
        Console.WriteLine("CPU:         " + cpu + "%  " + RenderGraph(CpuHistory));
        Console.WriteLine("RAM:         " + ram + "%  " + RenderGraph(RamHistory));
        Console.WriteLine("Temperature: " + temperature + " C  " + RenderGraph(TemperatureHistory));
        Console.WriteLine();
        Console.WriteLine("CPU history: " + string.Join(" ", CpuHistory));
        Console.WriteLine("RAM history: " + string.Join(" ", RamHistory));
        Console.WriteLine("Temp history: " + string.Join(" ", TemperatureHistory));
    }
}
