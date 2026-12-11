using System;
using System.Collections.Generic;
using System.IO;

public class World
{
    private readonly char[,] _ground;
    private readonly GameObject[,] _objects;

    public int Width { get; }
    public int Height { get; }
    public Player Player { get; }

    private World(int width, int height, char[,] ground, GameObject[,] objects, Player player)
    {
        Width = width;
        Height = height;
        _ground = ground;
        _objects = objects;
        Player = player;
    }

    public static World Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        string[] size = lines[0].Split('|');
        int width = int.Parse(size[0]);
        int height = int.Parse(size[1]);

        char[,] ground = new char[height, width];
        GameObject[,] objects = new GameObject[height, width];
        Player player = null;

        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1];

            for (int x = 0; x < width; x++)
            {
                char symbol = row[x];

                if (symbol == 'P')
                {
                    player = new Player(x, y);
                    ground[y, x] = '.';
                }
                else if (symbol == 'M')
                {
                    objects[y, x] = new Monster(x, y);
                    ground[y, x] = '.';
                }
                else if (symbol == 'F')
                {
                    objects[y, x] = new Campfire(x, y);
                    ground[y, x] = '.';
                }
                else if (symbol == 'C')
                {
                    objects[y, x] = new Chest(x, y);
                    ground[y, x] = '.';
                }
                else
                {
                    ground[y, x] = symbol;
                }
            }
        }

        if (player == null)
        {
            throw new InvalidDataException("На карте не найден игрок.");
        }

        return new World(width, height, ground, objects, player);
    }

    public GameObject FindAt(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
        {
            return null;
        }

        return _objects[y, x];
    }

    public List<string> GetMapRows()
    {
        List<string> rows = new List<string>();

        for (int y = 0; y < Height; y++)
        {
            char[] row = new char[Width];

            for (int x = 0; x < Width; x++)
            {
                if (Player.X == x && Player.Y == y)
                {
                    row[x] = 'P';
                }
                else if (_objects[y, x] != null)
                {
                    row[x] = _objects[y, x].MapSymbol;
                }
                else
                {
                    row[x] = _ground[y, x];
                }
            }

            rows.Add(new string(row));
        }

        return rows;
    }
}
