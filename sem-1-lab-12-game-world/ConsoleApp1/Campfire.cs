public class Campfire : GameObject
{
    public Campfire(int x, int y) : base(x, y)
    {
    }

    public override char MapSymbol => 'F';

    public override string Interact(Player player)
    {
        int oldHealth = player.Health;
        player.RestoreHealth(5);
        int restoredHealth = player.Health - oldHealth;

        if (restoredHealth == 0)
        {
            return "У игрока уже полное здоровье.";
        }

        return "Костёр восстановил " + restoredHealth + " здоровья. Здоровье: " + player.Health + ".";
    }
}
