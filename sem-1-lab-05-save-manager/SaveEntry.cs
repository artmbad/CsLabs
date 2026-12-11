using System;
using Newtonsoft.Json;

public class SaveEntry
{
    public string Name { get; set; }

    [JsonProperty("file")]
    public string FileName { get; set; }

    public DateTime UpdatedAt { get; set; }

    public SaveEntry()
    {
        Name = "";
        FileName = "";
    }
}
