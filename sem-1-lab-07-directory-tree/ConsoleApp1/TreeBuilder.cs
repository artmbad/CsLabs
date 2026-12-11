using System;
using System.Text;

public class TreeBuilder
{
    private int _lineIndex;
    private int _depth;

    public static TreeNode Build(string[] lines)
    {
        if (lines == null || lines.Length == 0 || string.IsNullOrWhiteSpace(lines[0]))
            throw new FormatException("В файле не указано имя корневого каталога.");

        TreeBuilder builder = new TreeBuilder();
        builder._lineIndex = 1;
        builder._depth = 0;

        TreeNode root = new TreeNode(lines[0].Trim());
        builder.ReadChildren(root, lines, false);
        return root;
    }

    private void ReadChildren(TreeNode parent, string[] lines, bool expectEnd)
    {
        while (_lineIndex < lines.Length)
        {
            string line = lines[_lineIndex].Trim();
            if (line == "")
            {
                _lineIndex++;
                continue;
            }

            if (line == "END")
            {
                if (!expectEnd)
                    throw new FormatException("Найден лишний END в строке " + (_lineIndex + 1));
                _lineIndex++;
                return;
            }

            if (line.StartsWith("BEGIN ", StringComparison.Ordinal))
            {
                string childName = line.Substring(6).Trim();
                if (childName == "")
                    throw new FormatException("Не указано имя каталога в строке " + (_lineIndex + 1));

                _lineIndex++;
                _depth++;
                TreeNode child = new TreeNode(childName);
                ReadChildren(child, lines, true);
                _depth--;
                parent.Children.Add(child);
            }
            else
            {
                throw new FormatException("Неизвестная команда в строке " + (_lineIndex + 1) + ": " + line);
            }
        }

        if (expectEnd)
            throw new FormatException("Не найден END для вложенного каталога.");
    }

    public static string Format(TreeNode root)
    {
        StringBuilder result = new StringBuilder();
        result.AppendLine(root.Name);
        AddChildren(result, root, "");
        return result.ToString().TrimEnd();
    }

    private static void AddChildren(StringBuilder result, TreeNode parent, string prefix)
    {
        for (int i = 0; i < parent.Children.Count; i++)
        {
            bool isLast = i == parent.Children.Count - 1;
            TreeNode child = parent.Children[i];
            result.Append(prefix);
            result.Append(isLast ? "└─" : "├─");
            result.AppendLine(child.Name);

            string nextPrefix = prefix + (isLast ? "  " : "│ ");
            AddChildren(result, child, nextPrefix);
        }
    }
}
