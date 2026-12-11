using System;

public class Player
{
    public string Login { get; private set; }
    public int Level { get; private set; }
    public int Health { get; private set; }
    public bool IsOnline { get; private set; }

    public Player(string login, int level, int health, bool isOnline)
    {
        if (string.IsNullOrWhiteSpace(login))
            throw new ArgumentException("Логин не может быть пустым.");
        if (level < 1 || health < 0)
            throw new ArgumentOutOfRangeException("Уровень или здоровье указаны неправильно.");
        Login = login;
        Level = level;
        Health = health;
        IsOnline = isOnline;
    }

    public void SetOnline(bool value)
    {
        IsOnline = value;
    }

    public void ChangeCharacteristics(int level, int health)
    {
        if (level < 1 || health < 0)
            throw new ArgumentOutOfRangeException("Уровень должен быть не меньше 1, здоровье — не меньше 0.");
        Level = level;
        Health = health;
    }

    public override string ToString()
    {
        return Login + " | уровень: " + Level + " | здоровье: " + Health + " | в сети: " + IsOnline;
    }
}
