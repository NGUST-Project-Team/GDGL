namespace GDGL.Language.AST;

public enum ObjectType
{
    Character,
    Image,
    Part
}

public enum DataType
{
    Integer,
    String,
}

public enum OPType
{
    Add,
    Sub,
    Mul,
    Div
}

public sealed class DeclarationNode : ASTNode
{
    public ObjectType ObjectType { get; }
    public string Name { get; }

    public DeclarationNode(ObjectType objectType, string name)
    {
        ObjectType = objectType;
        Name = name;
    }
}

public sealed class AssignmentNode : ASTNode
{
    /*public string Target { get; }
    public string Property { get; }*/
    public VariableNode Target { get; }
    public ExprNode Value { get; }

    public AssignmentNode(
        VariableNode target,
        ExprNode value)
    {
        Target = target;
        Value = value;
    }
}

public sealed class NameAssignmentNode : ASTNode
{
    public string Target { get; }
    public ExprNode Name { get; }

    public NameAssignmentNode(string target, ExprNode name)
    {
        Target = target;
        Name = name;
    }
}
