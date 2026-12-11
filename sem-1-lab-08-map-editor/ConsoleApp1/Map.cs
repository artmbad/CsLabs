using System;
using System.IO;
using System.Text;

public class Map
{
    private Cell[,] _cells;
    public int Width { get; private set; }
    public int Height { get; private set; }
    public Player Player { get; private set; }

    public Map(int width, int height)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentOutOfRangeException("Размер карты должен быть больше нуля.");

        Width = width;
        Height = height;
        _cells = new Cell[width, height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
                _cells[x, y] = new Cell { Type = CellType.Ground };
        }
        Player = new Player { Position = new Position(0, 0) };
    }

    public static Map Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        if (lines.Length < 2)
            throw new FormatException("Файл карты заполнен неправильно.");

        string[] size = lines[0].Split('|');
        int width;
        int height;
        if (size.Length != 2 || !int.TryParse(size[0], out width) || !int.TryParse(size[1], out height))
            throw new FormatException("Первая строка должна содержать width|height.");
        if (lines.Length < height + 1)
            throw new FormatException("В файле недостаточно строк карты.");

        Map map = new Map(width, height);
        bool playerFound = false;
        Position playerPosition = new Position(0, 0);

        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1];
            if (row.Length != width)
                throw new FormatException("Неверная ширина строки карты: " + (y + 1));

            for (int x = 0; x < width; x++)
            {
                char symbol = row[x];
                if (symbol == 'P')
                {
                    playerFound = true;
                    playerPosition = new Position(x, y);
                    map._cells[x, y] = new Cell { Type = CellType.Ground };
                }
                else
                {
                    map._cells[x, y] = new Cell { Type = ReadCellType(symbol) };
                }
            }
        }

        if (playerFound)
            map.PlacePlayer(playerPosition);
        return map;
    }

    private static CellType ReadCellType(char symbol)
    {
        if (symbol == '#') return CellType.Wall;
        if (symbol == '.' ) return CellType.Ground;
        if (symbol == 'W' || symbol == '~') return CellType.Water;
        if (symbol == '^') return CellType.Lava;
        throw new FormatException("Неизвестный символ карты: " + symbol);
    }

    private static char GetCellSymbol(CellType type)
    {
        if (type == CellType.Wall) return '#';
        if (type == CellType.Water) return '~';
        if (type == CellType.Lava) return '^';
        return '.';
    }

    private void CheckPosition(Position position)
    {
        if (position.X < 0 || position.X >= Width || position.Y < 0 || position.Y >= Height)
            throw new ArgumentOutOfRangeException("Координаты находятся за пределами карты.");
    }

    public void SetCell(Position position, CellType type)
    {
        CheckPosition(position);
        _cells[position.X, position.Y] = new Cell { Type = type };
    }

    public void MovePlayer(Position newPosition)
    {
        CheckPosition(newPosition);
        if (_cells[newPosition.X, newPosition.Y].Type == CellType.Wall)
            throw new InvalidOperationException("Нельзя переместить игрока в стену.");
        Player = new Player { Position = newPosition };
    }

    public void PlacePlayer(Position position)
    {
        MovePlayer(position);
    }

    public MapSnapshot CreateSnapshot()
    {
        return new MapSnapshot(CopyCells(), Player.Position);
    }

    public void Restore(MapSnapshot snapshot)
    {
        if (snapshot == null)
            throw new ArgumentNullException(nameof(snapshot));
        _cells = CopyCells(snapshot.Cells);
        Player = new Player { Position = snapshot.PlayerPosition };
    }

    private Cell[,] CopyCells()
    {
        return CopyCells(_cells);
    }

    private Cell[,] CopyCells(Cell[,] source)
    {
        Cell[,] copy = new Cell[Width, Height];
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
                copy[x, y] = source[x, y];
        }
        return copy;
    }

    public void Save(string path)
    {
        StringBuilder text = new StringBuilder();
        text.AppendLine(Width + "|" + Height);
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (Player.Position.X == x && Player.Position.Y == y)
                    text.Append('P');
                else
                    text.Append(GetCellSymbol(_cells[x, y].Type));
            }
            text.AppendLine();
        }
        File.WriteAllText(path, text.ToString());
    }

    public void Print()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (Player.Position.X == x && Player.Position.Y == y)
                    Console.Write('P');
                else
                    Console.Write(GetCellSymbol(_cells[x, y].Type));
            }
            Console.WriteLine();
        }
    }
}
