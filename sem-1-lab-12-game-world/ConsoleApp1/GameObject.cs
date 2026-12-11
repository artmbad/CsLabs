public abstract class GameObject
{
    public int X { get; }
    public int Y { get; }

    protected GameObject(int x, int y)
    {
        X = x;
        Y = y;
    }

    public abstract string Interact(Player player);

    public abstract char MapSymbol { get; }
}
