namespace Exercises.Exercises;

public static class NotBinaryTreeTraversal
{
    public static int Calculate()
}


public class TreeNode1
{
    public string Value { get; set; }

    public List<TreeNode1> Children { get; set; } = new();

    public TreeNode1(string value)
    {
        Value = value;
    }

    public static int CountLeafs(TreeNode1? root)
    {
        if (root == null)
        {
            return 0;
        }

        if (root.Children.Count == 0)
        {
            return 1;
        }

        var count = 0;

        foreach (var child in root.Children)
        {
            count += CountLeafs(child);
        }

        return count;
    }
}