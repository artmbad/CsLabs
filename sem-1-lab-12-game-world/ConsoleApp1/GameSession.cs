using System.IO;
using System.Text;
using GameReplay;

public class GameSession : IReplaySession
{
    private readonly World _world;
    private readonly List<ReplayCell> _targets;
    private readonly StringBuilder _log;
    private readonly string _logPath;
    private int _completedSteps;
    private ReplayCell? _lastTarget;

    public GameSession(World world, string interactionsPath, string logPath)
    {
        _world = world;
        _logPath = logPath;
        _log = new StringBuilder();
        _targets = new List<ReplayCell>();

        string[] lines = File.ReadAllLines(interactionsPath);
        foreach (string line in lines)
        {
            string[] parts = line.Split('|');
            int x = int.Parse(parts[0]);
            int y = int.Parse(parts[1]);
            _targets.Add(new ReplayCell(x, y));
        }

        _completedSteps = 0;
        _lastTarget = null;
    }

    public ReplayFrame GetFrame()
    {
        return new ReplayFrame(
            _world.GetMapRows(),
            _world.Player.Health,
            _completedSteps,
            _targets.Count,
            _lastTarget,
            _log.ToString());
    }

    public void Step()
    {
        if (_completedSteps >= _targets.Count)
        {
            return;
        }

        ReplayCell target = _targets[_completedSteps];
        _lastTarget = target;

        GameObject gameObject = _world.FindAt(target.X, target.Y);
        string result;

        if (gameObject == null)
        {
            result = "Объект для взаимодействия отсутствует.";
        }
        else
        {
            result = gameObject.Interact(_world.Player);
        }

        _completedSteps++;
        _log.AppendGameEvent(_completedSteps, target.X, target.Y, result);

        if (_completedSteps == _targets.Count)
        {
            _log.Append("Итоговое здоровье: ");
            _log.Append(_world.Player.Health);
            _log.AppendLine(".");
            File.WriteAllText(_logPath, _log.ToString());
        }
    }
}
