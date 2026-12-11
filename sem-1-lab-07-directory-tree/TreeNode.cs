using System.Collections.Generic;

public class TreeNode
{
    public string Name { get; set; }
    public List<TreeNode> Children { get; set; }

    public TreeNode(string name)
    {
        Name = name;
        Children = new List<TreeNode>();
    }
}
