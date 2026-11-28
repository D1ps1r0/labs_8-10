namespace BinarySearchTree.Models;
public sealed class Node
{
    public int Value { get; set; }
    public Node? Left { get; set; }
    public Node? Right { get; set; }
    public Node(int value) => Value = value;
}
public sealed class InventoryTree
{
    public Node? Root { get; private set; }
    public int Count { get; private set; }
    public int Height => MeasureHeight(Root);
    public int? Min
    {
        get
        {
            var node = Root;
            if (node is null) return null;
            while (node.Left is not null) node = node.Left;
            return node.Value;
        }
    }
    public int? Max
    {
        get
        {
            var node = Root;
            if (node is null) return null;
            while (node.Right is not null) node = node.Right;
            return node.Value;
        }
    }
    public bool Add(int value)
    {
        Validate(value);
        if (Root is null) { Root = new(value); Count++; return true; }
        Node current = Root;
        while (true)
        {
            if (value == current.Value) return false;
            if (value < current.Value)
            {
                if (current.Left is null) { current.Left = new(value); Count++; return true; }
                current = current.Left;
            }
            else
            {
                if (current.Right is null) { current.Right = new(value); Count++; return true; }
                current = current.Right;
            }
        }
    }
    public bool Contains(int value) => FindPath(value, out bool found).Count > 0 && found;
    public List<int> FindPath(int value, out bool found)
    {
        List<int> path = new();
        Node? current = Root;
        while (current is not null)
        {
            path.Add(current.Value);
            if (current.Value == value) { found = true; return path; }
            current = value < current.Value ? current.Left : current.Right;
        }
        found = false;
        return path;
    }
    public bool Delete(int value)
    {
        bool removed = false;
        Root = DeleteNode(Root, value, ref removed);
        if (removed) Count--;
        return removed;
    }
    private static Node? DeleteNode(Node? current, int value, ref bool removed)
    {
        if (current is null) return null;
        if (value < current.Value) current.Left = DeleteNode(current.Left, value, ref removed);
        else if (value > current.Value) current.Right = DeleteNode(current.Right, value, ref removed);
        else
        {
            removed = true;
            if (current.Left is null) return current.Right;
            if (current.Right is null) return current.Left;
            Node successor = current.Right;
            while (successor.Left is not null) successor = successor.Left;
            current.Value = successor.Value;
            bool ignored = false;
            current.Right = DeleteNode(current.Right, successor.Value, ref ignored);
        }
        return current;
    }
    public void Clear() { Root = null; Count = 0; }
    public List<int> Inorder() { List<int> list = new(); WalkIn(Root, list); return list; }
    public List<int> Preorder() { List<int> list = new(); WalkPre(Root, list); return list; }
    public List<int> Postorder() { List<int> list = new(); WalkPost(Root, list); return list; }
    private static void WalkIn(Node? node, List<int> list)
    {
        if (node is null) return;
        WalkIn(node.Left, list); list.Add(node.Value); WalkIn(node.Right, list);
    }
    private static void WalkPre(Node? node, List<int> list)
    {
        if (node is null) return;
        list.Add(node.Value); WalkPre(node.Left, list); WalkPre(node.Right, list);
    }
    private static void WalkPost(Node? node, List<int> list)
    {
        if (node is null) return;
        WalkPost(node.Left, list); WalkPost(node.Right, list); list.Add(node.Value);
    }
    private static int MeasureHeight(Node? node) => node is null ? 0 : 1 + Math.Max(MeasureHeight(node.Left), MeasureHeight(node.Right));
    private static void Validate(int value)
    {
        if (value < 1 || value > 999999) throw new ArgumentOutOfRangeException(nameof(value), "Номер має бути 1..999999.");
    }
}
