public class Chest : GameObject
{
    private bool _isOpen;

    public Chest(int x, int y) : base(x, y)
    {
        _isOpen = false;
    }

    public override char MapSymbol
    {
        get
        {
            if (_isOpen)
            {
                return 'c';
            }

            return 'C';
        }
    }

    public override string Interact(Player player)
    {
        if (_isOpen)
        {
            return "Сундук уже открыт.";
        }

        _isOpen = true;
        return "Сундук открыт.";
    }
}
