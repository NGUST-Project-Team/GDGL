namespace GDGL.Language;

using Superpower;
using Superpower.Model;
using Superpower.Parsers;

using GDGL.Language.AST;

public class Parser
{
    // 物件類型
    readonly TokenListParser<TokenType, ObjectType> ObjectTypeParser;

    // 識別字
    readonly TokenListParser<TokenType, string> IdentifierParser;

    // 字串
    readonly TokenListParser<TokenType, LiteralNode> StringLiteralParser;

    readonly TokenListParser<TokenType, int> UIntegerLiteralParser;

    // 整數
    readonly TokenListParser<TokenType, LiteralNode> IntegerLiteralParser;

    // 資料類型
    //readonly TokenListParser<TokenType, LiteralNode> ValueTypeParser;

    // 句子
    readonly TokenListParser<TokenType, LiteralNode[]> Sentences;

    // 跳躍目標
    readonly TokenListParser<TokenType, string> JumpTargetParser;

    // 宣告
    readonly TokenListParser<TokenType, ASTNode> Declaration;

    // 函式
    readonly TokenListParser<TokenType, ASTNode> Function;

    // 賦值
    readonly TokenListParser<TokenType, ASTNode> Assignment;

    //運算式
    readonly TokenListParser<TokenType, ExprNode> ExprParser; 
    readonly TokenListParser<TokenType, SingleExprNode> ParenExprParser; //()

    // 分支
    readonly TokenListParser<TokenType, ASTNode> Branch;

    // 單一語句
    readonly TokenListParser<TokenType, ASTNode> Statement;

    // 換行
    readonly TokenListParser<TokenType, Token<TokenType>[]> NLS;

    // 單一語句（含換行）
    readonly TokenListParser<TokenType, ASTNode> StatementLine;

    // 語句列表
    readonly TokenListParser<TokenType, StmtsNode> Stmts;

    // 完整解析器
    public readonly TokenListParser<TokenType, StmtsNode> Script;

    // 以 ASTNode 形式回傳的解析入口
    public readonly TokenListParser<TokenType, ASTNode> Parse;

    public Parser()
    {
        ObjectTypeParser =
            Token.EqualTo(TokenType.CHARACTER).Value(ObjectType.Character)
                .Or(Token.EqualTo(TokenType.IMAGE).Value(ObjectType.Image))
                .Or(Token.EqualTo(TokenType.PART).Value(ObjectType.Part));

        IdentifierParser =
            Token.EqualTo(TokenType.IDENTIFIER)
                .Select(token => token.ToStringValue());

        StringLiteralParser =
            Token.EqualTo(TokenType.STRING)
                .Apply(QuotedString.CStyle)
                .Select(text => new LiteralNode(
                    DataType.String,
                    text
                ));

        UIntegerLiteralParser =
            Token.EqualTo(TokenType.INTEGER)
            .Apply(Numerics.IntegerInt32);

        IntegerLiteralParser =
            (
                from minus in Token.EqualTo(TokenType.MINUS)
                from number in UIntegerLiteralParser
                select new LiteralNode(
                    DataType.Integer,
                    -number
                )
            )
            .Or(
                Token.EqualTo(TokenType.INTEGER)
                    .Apply(Numerics.IntegerInt32)
                    .Select(number => new LiteralNode(
                        DataType.Integer,
                        number
                    )
                )
            );
/*
        ValueTypeParser =
            IntegerLiteralParser.Or(StringLiteralParser);
        */
        var Add = 
            Token.EqualTo(TokenType.PLUS)
                    .Select(_ => OPType.Add)
                .Or(
                    Token.EqualTo(TokenType.MINUS)
                    .Select(_ => OPType.Sub)
                );
        /*var Mul =
            Token.EqualTo(TokenType.MULTIPLE)
                    .Select(_ => OPType.Mul)
                .Or(
                    Token.EqualTo(TokenType.DIVIDE)
                    .Select(_ => OPType.Div)
                );*/
        var Unary =
            Token.EqualTo(TokenType.PLUS)
                .Select(_ => true)
                .Or(
                    Token.EqualTo(TokenType.MINUS)
                    .Select(_ => false)
                );

        ParenExprParser =
            from _ in Token.EqualTo(TokenType.LPAREN)
            from expr in Superpower.Parse.Ref(
                () => ExprParser!.Select(
                    x => new SingleExprNode(true, x)
                )
            )
            from __ in Token.EqualTo(TokenType.RPAREN)
            select expr;

        var valueRefParser = 
            (
                from target in IdentifierParser
                from possessive in Token.EqualTo(TokenType.POSSESSIVE)
                from property in IdentifierParser
                select new VariableNode(target, property)
            );

        var primaryExpr =
            IntegerLiteralParser//.Or(StringLiteralParser)
                .Select(x => (ExprNode)new SingleExprNode(true, x))
                .Or(valueRefParser.Select(x => (ExprNode)new SingleExprNode(true, x)))
                .Or(ParenExprParser.Select(x => (ExprNode)new SingleExprNode(true, x)));

        var UnaryExpr =
            from op in Unary.Optional()
            from expr in primaryExpr
            select new SingleExprNode(
                    op.GetValueOrDefault(true), 
                    expr
                );



       ExprParser =
            from first in UnaryExpr
            from rest in (from op in Add
                        from right in UnaryExpr
                        select (op, right)).Many()
            select rest.Aggregate(
                (ExprNode)first,
                (left, item) =>
                    new BinaryExprNode(item.op, left, item.right)
            );

        /*ExprParser =
            from first in Term
            from rest in (from op in Add
                        from right in Term
                        select (op, right)).Many()
            select rest.Aggregate(
                first,
                (left, item) =>
                    new BinaryExprNode(item.op, item.right, left)
            );*/
        
        Sentences = StringLiteralParser.AtLeastOnce();

        JumpTargetParser =
            Token.EqualTo(TokenType.TO)
                .IgnoreThen(IdentifierParser);

        Declaration =
            (
                from objectType in ObjectTypeParser
                from name in IdentifierParser
                select (ASTNode)new DeclarationNode(
                    objectType,
                    name
                )
            );

        TokenListParser<TokenType, ASTNode> delete =
            (
                from keyword in Token.EqualTo(TokenType.DELETE)
                from name in IdentifierParser
                select (ASTNode)new DeleteNode(name)
            );

        TokenListParser<TokenType, ASTNode> say =
            (
                from speaker in IdentifierParser
                from colon in Token.EqualTo(TokenType.COLON)
                from arguments in Sentences
                select (ASTNode)new SayNode(
                    speaker,
                    arguments
                )
            );

        TokenListParser<TokenType, ASTNode> load =
            (
                from keyword in Token.EqualTo(TokenType.LOAD)
                from name in IdentifierParser
                from preposition in Token.EqualTo(TokenType.FROM)
                from source in StringLiteralParser
                select (ASTNode)new LoadNode(
                    name,
                    (string)source.Value
                )
            );

        TokenListParser<TokenType, ASTNode> place =
            (
                from keyword in Token.EqualTo(TokenType.PLACE)
                from name in IdentifierParser
                from preposition in Token.EqualTo(TokenType.AT)
                from x in IntegerLiteralParser
                from y in IntegerLiteralParser
                select (ASTNode)new PlaceNode(
                    name,
                    (int)x.Value,
                    (int)y.Value
                )
            );

        TokenListParser<TokenType, ASTNode> display =
            (
                from command in
                    Token.EqualTo(TokenType.SHOW)
                        .Value(DisplayCommand.Show)
                        .Or(
                            Token.EqualTo(TokenType.HIDE)
                                .Value(DisplayCommand.Hide)
                        )
                from target in
                    IdentifierParser
                        .Select(name => (string?)name)
                        .Or(
                            Token.EqualTo(TokenType.TEXTBAR)
                                .Select(_ => (string?)null)
                        )
                select (ASTNode)new DisplayNode(command, target)
            );

        Function =
            delete.Try()
                .Or(say.Try())
                .Or(load.Try())
                .Or(place.Try())
                .Or(display);

        TokenListParser<TokenType, ASTNode> valueAssignment =
            (
                from target in valueRefParser
                from keyword in Token.EqualTo(TokenType.IS)
                from value in ExprParser
                select (ASTNode)new AssignmentNode(
                    target,
                    value
                )
            );

        TokenListParser<TokenType, ASTNode> nameAssignment =
            (
                from target in IdentifierParser
                from keyword in Token.EqualTo(TokenType.NAMED)
                from name in StringLiteralParser
                select (ASTNode)new NameAssignmentNode(
                    target,
                    (string)name.Value
                )
            );

        Assignment =
            valueAssignment.Try()
                .Or(nameAssignment);

        TokenListParser<TokenType, ASTNode> jump =
            (
                from keyword in Token.EqualTo(TokenType.TO)
                from target in IdentifierParser
                select (ASTNode)new JumpNode(target)
            );

        TokenListParser<TokenType, ChooseOptionNode> chooseOption =
            (
                from text in StringLiteralParser
                from target in JumpTargetParser.OptionalOrDefault(null!)
                select new ChooseOptionNode(
                    (string)text.Value,
                    target
                )
            );

        TokenListParser<TokenType, ASTNode> choose =
            (
                from keyword in Token.EqualTo(TokenType.CHOOSE)
                from options in chooseOption.AtLeastOnce()
                select (ASTNode)new ChooseNode(options)
            );

        Branch =
            jump.Try()
                .Or(choose);

        Statement =
            Declaration.Try()
                .Or(Function.Try())
                .Or(Assignment.Try())
                .Or(Branch);

        NLS = Token.EqualTo(TokenType.NL).AtLeastOnce();

        StatementLine =
            (
                from statement in Statement
                from nls in NLS
                select statement
            )
            .Try();

        Stmts =
            StatementLine.Many()
                .Then(
                        lines =>
                            Statement
                            .Select(last => new StmtsNode(lines.Append(last)))
                            .OptionalOrDefault(new StmtsNode(lines))
                    );

        Script =
            Token.EqualTo(TokenType.NL).Many()
                .IgnoreThen(Stmts)
                .AtEnd();

        Parse = Script.Select(script => (ASTNode)script);
    }
}
