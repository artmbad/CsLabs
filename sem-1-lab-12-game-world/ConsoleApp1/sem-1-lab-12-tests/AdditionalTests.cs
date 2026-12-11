using GameReplay;
using System.IO;
using NUnit.Framework;

public class GameSessionTests
{
    [Test]
    public void FindAt_ReturnsNullForCoordinatesOutsideMap()
    {
        World world = LoadWorld();
        Assert.That(world.FindAt(12, 2), Is.Null);
        Assert.That(world.FindAt(-1, 0), Is.Null);
    }

    [Test]
    public void Chest_ChangesItsMapSymbolAfterOpening()
    {
        World world = LoadWorld();
        GameObject chest = world.FindAt(7, 3)!;
        Assert.That(chest.MapSymbol, Is.EqualTo('C'));
        chest.Interact(world.Player);
        Assert.That(chest.MapSymbol, Is.EqualTo('c'));
    }

    [Test]
    public void Session_CompletesScenarioAndSavesLog()
    {
        string directory = TestContext.CurrentContext.TestDirectory;
        World world = World.Load(Path.Combine(directory, "world.txt"));
        string interactionsPath = Path.Combine(directory, "interactions.txt");
        string logPath = Path.Combine(Path.GetTempPath(), "game-world-test-" + System.Guid.NewGuid() + ".log");

        try
        {
            GameSession session = new GameSession(world, interactionsPath, logPath);
            ReplayFrame frame = session.GetFrame();
            Assert.That(frame.CompletedSteps, Is.EqualTo(0));
            Assert.That(frame.LastTarget, Is.Null);
            Assert.That(frame.LogText, Is.Empty);

            for (int i = 0; i < frame.TotalSteps; i++)
            {
                session.Step();
            }

            frame = session.GetFrame();
            Assert.That(frame.CompletedSteps, Is.EqualTo(18));
            Assert.That(frame.Health, Is.EqualTo(10));
            Assert.That(frame.LogText, Does.Contain("Итоговое здоровье: 10."));
            Assert.That(File.Exists(logPath), Is.True);
            Assert.That(File.ReadAllText(logPath), Is.EqualTo(frame.LogText));

            session.Step();
            Assert.That(session.GetFrame().CompletedSteps, Is.EqualTo(18));
        }
        finally
        {
            if (File.Exists(logPath))
            {
                File.Delete(logPath);
            }
        }
    }

    private static World LoadWorld()
    {
        string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "world.txt");
        return World.Load(path);
    }
}
