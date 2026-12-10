using System.Reflection.Emit;

namespace GDGL.Language.AST;

public sealed class LiteralNode : ASTNode
{
    public DataType Type { get; }
    public object Value { get; }

    public LiteralNode(DataType type, object value)
    {
        Type = type;
        Value = value;
    }
}
public sealed class OPNode : ASTNode
{
    public OPType Type { get; }
    public ASTNode Left { get; }
    public ASTNode Right { get; }
    public OPNode(OPType type, ASTNode left, ASTNode right)
    {
        Type = type;
        Left = left;
        Right = right;
    }
}
public sealed class VariableParser : ASTNode
{
    public string Master { get; }
    public string Name { get; }
    public VariableParser(string master, string name)
    {
        Master = master;
        Name = name;
    }
}
public sealed class SayNode : ASTNode
{
    public string Speaker { get; }
    public IReadOnlyList<LiteralNode> Arguments { get; }

    public SayNode(
        string speaker,
        IEnumerable<LiteralNode> arguments)
    {
        Speaker = speaker;
        Arguments = arguments.ToArray();
    }
}
