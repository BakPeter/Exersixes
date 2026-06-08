namespace Exercises.Exercises;

public static class TreePrinter
{
    public static void Print(TreeNode? root)
    {
        Print(root, "", true);
    }

    private static void Print(
        TreeNode? node,
        string indent,
        bool isLast)
    {
        if (node == null)
        {
            return;
        }

        Console.Write(indent);

        Console.Write(isLast ? "└── " : "├── ");

        Console.WriteLine(node.Value);

        indent += isLast
            ? "    "
            : "│   ";

        bool hasLeft = node.Left != null;
        bool hasRight = node.Right != null;

        if (hasLeft && hasRight)
        {
            Print(node.Left, indent, false);
            Print(node.Right, indent, true);
        }
        else if (hasLeft)
        {
            Print(node.Left, indent, true);
        }
        else if (hasRight)
        {
            Print(node.Right, indent, true);
        }
    }

}

public class TreeNode
{
    public string Value { get; set; }

    public TreeNode? Left { get; set; }

    public TreeNode? Right { get; set; }

    public TreeNode(string value)
    {
        Value = value;
    }
}