using System;
using System.Collections.Generic;
using System.IO;

public class GameServer
{
    private readonly List<Player> _players = new List<Player>();
    private readonly Dictionary<string, Player> _playersByLogin =
        new Dictionary<string, Player>(StringComparer.OrdinalIgnoreCase);

    public List<Player> Players
    {
        get { return new List<Player>(_players); }
    }

    public static GameServer Load(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("Файл игроков не найден.", path);

        GameServer server = new GameServer();
        string[] lines = File.ReadAllLines(path);
        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] parts = line.Split('|');
            int level;
            int health;
            bool isOnline;
            if (parts.Length != 4 || !int.TryParse(parts[1], out level) ||
                !int.TryParse(parts[2], out health) || !bool.TryParse(parts[3], out isOnline))
                throw new FormatException("Неверный формат строки игроков: " + line);

            server.AddPlayer(new Player(parts[0], level, health, isOnline));
        }
        return server;
    }

    public void AddPlayer(Player player)
    {
        if (_playersByLogin.ContainsKey(player.Login))
            throw new InvalidOperationException("Игрок с таким логином уже существует.");
        _players.Add(player);
        _playersByLogin.Add(player.Login, player);
    }

    public void ConnectPlayer(string login, int level, int health)
    {
        AddPlayer(new Player(login, level, health, true));
    }

    public bool DisconnectPlayer(string login)
    {
        Player player = FindByLogin(login);
        if (player == null)
            return false;
        player.SetOnline(false);
        return true;
    }

    public Player FindByLogin(string login)
    {
        Player player;
        if (_playersByLogin.TryGetValue(login, out player))
            return player;
        return null;
    }

    public Player FindByLoginInList(string login)
    {
        foreach (Player player in _players)
        {
            if (string.Equals(player.Login, login, StringComparison.OrdinalIgnoreCase))
                return player;
        }
        return null;
    }

    public bool ChangePlayer(string login, int level, int health)
    {
        Player player = FindByLogin(login);
        if (player == null)
            return false;
        player.ChangeCharacteristics(level, health);
        return true;
    }
}
