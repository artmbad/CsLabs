using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            string path = Path.Combine(AppContext.BaseDirectory, "tree.txt");
            string[] lines = File.ReadAllLines(path);
            TreeNode tree = TreeBuilder.Build(lines);
            Console.WriteLine(TreeBuilder.Format(tree));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Не удалось построить дерево: " + ex.Message);
        }
    }
}
