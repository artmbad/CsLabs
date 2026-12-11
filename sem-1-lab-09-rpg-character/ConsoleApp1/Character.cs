using System;

public class Character
{
    private readonly string _name;
    private readonly int _maxHealth;
    private string _characterClass;
    private int _level;
    private int _experience;
    private int _health;
    private int _gold;
    private int _strength;
    private int _defense;

    public string Name { get { return _name; } }
    public string CharacterClass { get { return _characterClass; } }
    public int Level { get { return _level; } }
    public int Experience { get { return _experience; } }
    public int Health { get { return _health; } }
    public int MaxHealth { get { return _maxHealth; } }
    public int Gold { get { return _gold; } }
    public int Strength { get { return _strength; } }
    public int Defense { get { return _defense; } }

    public Character(string name, int maxHealth)
        : this(name, "Unknown", maxHealth, 1, 0, 0, 1, 0)
    {
    }

    public Character(string name, string characterClass, int maxHealth, int level,
        int experience, int gold, int strength, int defense)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя персонажа не может быть пустым.", nameof(name));
        if (maxHealth <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxHealth));
        if (level < 1 || experience < 0 || gold < 0 || strength < 0 || defense < 0)
            throw new ArgumentOutOfRangeException("Характеристики не могут иметь отрицательные значения.");

        _name = name;
        _characterClass = characterClass;
        _maxHealth = maxHealth;
        _health = maxHealth;
        _level = level;
        _experience = experience;
        _gold = gold;
        _strength = strength;
        _defense = defense;
    }

    public void TakeDamage(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Урон не может быть отрицательным.");
        if (amount >= _health)
            _health = 0;
        else
            _health -= amount;
    }

    public void Heal(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Лечение не может быть отрицательным.");
        if (amount > _maxHealth - _health)
            _health = _maxHealth;
        else
            _health += amount;
    }

    public void GainExperience(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Опыт не может быть отрицательным.");
        _experience = checked(_experience + amount);
    }

    public void AddGold(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Количество золота не может быть отрицательным.");
        _gold = checked(_gold + amount);
    }

    public void SpendGold(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));
        if (amount > _gold)
            throw new InvalidOperationException("Недостаточно золота.");
        _gold -= amount;
    }

    public void LevelUp()
    {
        _level = checked(_level + 1);
    }

    public void PrintInfo()
    {
        Console.WriteLine("Имя: " + Name);
        Console.WriteLine("Класс: " + CharacterClass);
        Console.WriteLine("Уровень: " + Level);
        Console.WriteLine("Опыт: " + Experience);
        Console.WriteLine("Здоровье: " + Health + "/" + MaxHealth);
        Console.WriteLine("Золото: " + Gold);
        Console.WriteLine("Сила: " + Strength);
        Console.WriteLine("Защита: " + Defense);
    }
}
