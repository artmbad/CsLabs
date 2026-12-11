using System;

public class Player
{
    public int X { get; }
    public int Y { get; }
    public int Health { get; private set; }
    public int MaxHealth { get; } = 30;

    public Player(int x, int y)
    {
        X = x;
        Y = y;
        Health = MaxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(damage));
        }

        Health -= damage;
        if (Health < 0)
        {
            Health = 0;
        }
    }

    public void RestoreHealth(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        Health += amount;
        if (Health > MaxHealth)
        {
            Health = MaxHealth;
        }
    }
}
