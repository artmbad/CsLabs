public class Monster : GameObject
{
    public Monster(int x, int y) : base(x, y)
    {
    }

    public override char MapSymbol => 'M';

    public override string Interact(Player player)
    {
        player.TakeDamage(10);

        if (player.Health == 0)
        {
            return "Монстр атаковал. Здоровье: 0.";
        }

        return "Монстр нанёс 10 урона. Здоровье: " + player.Health + ".";
    }
}
