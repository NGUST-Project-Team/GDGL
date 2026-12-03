namespace GDGL.Language.AST;

public sealed class StmtsNode : ASTNode
{
    public IReadOnlyList<ASTNode> Statements { get; }

    public StmtsNode(IEnumerable<ASTNode> statements)
    {
        Statements = statements.ToArray();
    }
}

public sealed class DeleteNode : ASTNode
{
    public string Name { get; }

    public DeleteNode(string name)
    {
        Name = name;
    }
}

public sealed class LoadNode : ASTNode
{
    public string Name { get; }
    public string Source { get; }

    public LoadNode(string name, string source)
    {
        Name = name;
        Source = source;
    }
}

public sealed class PlaceNode : ASTNode
{
    public string Name { get; }
    public int X { get; }
    public int Y { get; }

    public PlaceNode(string name, int x, int y)
    {
        Name = name;
        X = x;
        Y = y;
    }
}

public enum DisplayCommand
{
    Show,
    Hide,
}

public sealed class DisplayNode : ASTNode
{
    public DisplayCommand Command { get; }

    // null 代表 textbar
    public string? Target { get; }

    public bool IsTextBar => Target is null;

    public DisplayNode(DisplayCommand command, string? target)
    {
        Command = command;
        Target = target;
    }
}

public sealed class JumpNode : ASTNode
{
    public string Target { get; }

    public JumpNode(string target)
    {
        Target = target;
    }
}

public sealed class ChooseOptionNode : ASTNode
{
    public string Text { get; }

    // null 代表選擇後繼續往下執行
    public string? Target { get; }

    public ChooseOptionNode(string text, string? target)
    {
        Text = text;
        Target = target;
    }
}

public sealed class ChooseNode : ASTNode
{
    public IReadOnlyList<ChooseOptionNode> Options { get; }

    public ChooseNode(IEnumerable<ChooseOptionNode> options)
    {
        Options = options.ToArray();
    }
}
