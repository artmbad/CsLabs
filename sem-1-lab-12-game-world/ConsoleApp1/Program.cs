using System;
using System.IO;
using GameReplay;

internal static class Program
{
    private static void Main()
    {
        string baseDirectory = AppContext.BaseDirectory;
        string worldPath = Path.Combine(baseDirectory, "world.txt");
        string interactionsPath = Path.Combine(baseDirectory, "interactions.txt");
        string logPath = Path.Combine(Environment.CurrentDirectory, "game.log");

        World world = World.Load(worldPath);
        GameSession session = new GameSession(world, interactionsPath, logPath);

        ReplayScreen.Run(session);
    }
}
