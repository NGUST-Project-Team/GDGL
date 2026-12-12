using System.Reflection.Emit;
using GDGL.Runtime;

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
public sealed class VariableNode : ASTNode
{
    public string Target { get; }
    public string Property { get; }
    public VariableNode(string target, string property)
    {
        Target = target;
        Property = property;
    }
}
public abstract class ExprNode : ASTNode;
/*public sealed class UnsignSingalExprNode : ExprNode;*/
public sealed class SingleExprNode : ExprNode
{
    public bool Possitive { get; }
    public ASTNode Value { get; }
    public SingleExprNode(bool possitive, ASTNode value)
    {
        switch(value)
        {
            case VariableNode: case ExprNode: case LiteralNode:
                break;
            default:
                throw new ArgumentException(
                    "腳本根節點必須是 VariableNode 或 ExprNode 或 LiteralNode",
                    nameof(value)
                );
        }
        Possitive = possitive;
        Value = value;
    }
}
public sealed class BinaryExprNode : ExprNode
{
    public SingleExprNode Right { get; }
    public OPType Type { get; }
    public ExprNode Left { get; }
    public BinaryExprNode(OPType type, SingleExprNode right, ExprNode left)
    {
        Type = type;
        Left = left;
        Right = right;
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
