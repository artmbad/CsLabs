using System.Collections.Generic;

public class SaveData
{
    public string Character { get; set; }
    public string Map { get; set; }
    public Position Position { get; set; }
    public int Health { get; set; }
    public List<string> Inventory { get; set; }

    public SaveData()
    {
        Character = "";
        Map = "";
        Position = new Position();
        Health = 0;
        Inventory = new List<string>();
    }
}
