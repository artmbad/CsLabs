public class MapSnapshot
{
    internal Cell[,] Cells { get; private set; }
    public Position PlayerPosition { get; private set; }

    internal MapSnapshot(Cell[,] cells, Position playerPosition)
    {
        Cells = cells;
        PlayerPosition = playerPosition;
    }
}
