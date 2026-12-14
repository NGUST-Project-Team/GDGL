namespace GDGL.Runtime;

using GDGL.Language;
using GDGL.Language.AST;
using GDGL.CommandRegistry;

using Superpower;
using Superpower.Model;

public class Interpreter
{
    Tokenizer<TokenType> tokenizer = Lexer.Build();
    Parser parser = new Parser();
    public CommandRegistry Registry = new CommandRegistry();
    readonly SymbolTable _symbols = new();
    readonly StateMachine _state = new();
    readonly CommandContext _context;
    readonly Dictionary<string, int> _labels = new(StringComparer.Ordinal);

    ChooseNode? _pendingChoice;

    public Interpreter(
        CommandRegistry? registry = null,
        TextWriter? output = null,
        TextReader? input = null)
    {
        if (registry is not null)
        {
            Registry = registry;
        }

        _context = new CommandContext(output, input);
    }

    public SymbolTable Symbols => _symbols;

    public StateMachine State => _state;

    public CommandContext Context => _context;

    public bool IsWaitingForChoice =>
        _state.State == ExecutionState.WaitInput
        && _pendingChoice is not null;

    public IReadOnlyList<ChooseOptionNode>? PendingOptions =>
        _pendingChoice?.Options;

    public void Load(StmtsNode script)
    {
        ArgumentNullException.ThrowIfNull(script);

        _symbols.Clear();
        _labels.Clear();
        _pendingChoice = null;

        CollectLabels(script.Statements);

        _state.Load(script.Statements);
    }

    public void LoadFromString(string script)
    {
        ArgumentNullException.ThrowIfNull(script);

        Result<TokenList<TokenType>> tokens = tokenizer.TryTokenize(script);
        if (!tokens.HasValue)
        {
            throw new RuntimeException(
                $"腳本詞法解析失敗：{tokens.FormatErrorMessageFragment()}"
            );
        }

        TokenListParserResult<TokenType, StmtsNode> result =
            parser.Script.TryParse(tokens.Value);

        if (!result.HasValue)
        {
            throw new RuntimeException(
                $"腳本語法解析失敗：{result.FormatErrorMessageFragment()}"
            );
        }

        Load(result.Value);
    }

    public void LoadFromFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        LoadFromString(File.ReadAllText(path));
    }

    public void LoadFromAST(ASTNode script)
    {
        if (script is not StmtsNode stmts)
        {
            throw new ArgumentException(
                "腳本根節點必須是 StmtsNode",
                nameof(script)
            );
        }

        Load(stmts);
    }

    public void Run()
    {
        EnsureRunnable();

        try
        {
            while (_state.HasNext
                && _state.State != ExecutionState.WaitInput
                && _state.State != ExecutionState.Pause)
            {
                Execute(_state.Advance());
            }

            if (_state.State != ExecutionState.WaitInput
                && _state.State != ExecutionState.Pause)
            {
                _state.Complete();
            }
        }
        catch
        {
            _state.Fail();
            throw;
        }
    }

    public bool Step()
    {
        EnsureRunnable();

        if (_state.State == ExecutionState.WaitInput)
        {
            throw new RuntimeException("目前正在等待選擇");
        }

        if (!_state.HasNext)
        {
            _state.Complete();
            return false;
        }

        try
        {
            Execute(_state.Advance());

            if (_state.State == ExecutionState.WaitInput)
            {
                return true;
            }

            if (!_state.HasNext)
            {
                _state.Complete();
            }

            return true;
        }
        catch
        {
            _state.Fail();
            throw;
        }
    }

    public void SelectChoice(int index)
    {
        if (!IsWaitingForChoice || _pendingChoice is null)
        {
            throw new RuntimeException("目前沒有等待中的選擇");
        }

        if (index < 0 || index >= _pendingChoice.Options.Count)
        {
            throw new RuntimeException(
                $"選項索引 {index} 超出範圍"
            );
        }

        ChooseNode choice = _pendingChoice;
        ChooseOptionNode option = choice.Options[index];

        _pendingChoice = null;
        _state.Resume();

        if (option.Target is not null)
        {
            ApplyJump(option.Target);
        }
    }

    public void Pause()
    {
        _state.Pause();
    }

    public void Continue()
    {
        _state.Continue();
    }

    public void Reset()
    {
        _symbols.Clear();
        _pendingChoice = null;
        _state.Reset();
    }

    void EnsureRunnable()
    {
        if (_state.State == ExecutionState.Idle)
        {
            throw new RuntimeException("尚未載入任何腳本");
        }

        if (_state.State == ExecutionState.Failed)
        {
            throw new RuntimeException("腳本執行失敗，請先重設");
        }

        if (_state.State == ExecutionState.Pause)
        {
            throw new RuntimeException("腳本已暫停，請先繼續");
        }
    }

    void CollectLabels(IReadOnlyList<ASTNode> statements)
    {
        for (int i = 0; i < statements.Count; i++)
        {
            if (statements[i] is not DeclarationNode declaration
                || declaration.ObjectType != ObjectType.Part)
            {
                continue;
            }

            if (_labels.ContainsKey(declaration.Name))
            {
                throw new RuntimeException(
                    $"段落 '{declaration.Name}' 已經被宣告過了"
                );
            }

            _labels.Add(declaration.Name, i);
        }
    }

    void Execute(ASTNode statement)
    {
        switch (statement)
        {
            case DeclarationNode declaration:
                ExecuteDeclaration(declaration);
                break;

            case AssignmentNode assignment:
                ExecuteAssignment(assignment);
                break;

            case NameAssignmentNode nameAssignment:
                ExecuteNameAssignment(nameAssignment);
                break;

            case SayNode say:
                ExecuteSay(say);
                break;

            case DeleteNode delete:
                ExecuteDelete(delete);
                break;

            case LoadNode load:
                ExecuteLoad(load);
                break;

            case PlaceNode place:
                ExecutePlace(place);
                break;

            case DisplayNode display:
                ExecuteDisplay(display);
                break;

            case JumpNode jump:
                ExecuteJump(jump);
                break;

            case ChooseNode choose:
                ExecuteChoose(choose);
                break;

            case ExprNode expr:
                //_expr_heap.Clear();
                ExecuteExpr(expr);
                break;

            default:
                throw new RuntimeException(
                    $"不支援的 AST 節點：{statement.GetType().Name}"
                );
        }
    }

    void ExecuteDeclaration(DeclarationNode declaration)
    {
        if (_symbols.Contains(declaration.Name))
        {
            throw new RuntimeException(
                $"識別字 '{declaration.Name}' 已經被宣告過了"
            );
        }

        _symbols.Declare(declaration.Name, declaration.ObjectType);

        Dispatch(
            declaration.ObjectType switch
            {
                ObjectType.Character => CommandNames.Character,
                ObjectType.Image => CommandNames.Image,
                ObjectType.Part => CommandNames.Part,
                _ => throw new RuntimeException(
                    $"不支援的物件類型：{declaration.ObjectType}"
                ),
            },
            new object?[] { declaration.Name }
        );
    }

    void ExecuteAssignment(AssignmentNode assignment)
    {
        Symbol symbol = RequireSymbol(
            assignment.Target.Target,
            ObjectType.Character
        );

        symbol.Properties[assignment.Target.Property] = ExecuteExpr(assignment.Value);

        Dispatch(
            CommandNames.Set,
            new object?[]
            {
                assignment.Target.Target,
                assignment.Target.Property,
                symbol.Properties[assignment.Target.Property],
            }
        );
    }

    void ExecuteNameAssignment(NameAssignmentNode assignment)
    {
        Symbol symbol = RequireSymbol(
            assignment.Target,
            ObjectType.Character
        );

        symbol.Properties["name"] = ExecuteExpr(assignment.Name).ToString();

        Dispatch(
            CommandNames.Named,
            new object?[]
            {
                assignment.Target,
                symbol.Properties["name"]
            }
        );
    }

    void ExecuteSay(SayNode say)
    {
        RequireSymbol(say.Speaker, ObjectType.Character);

        object?[] arguments = new object?[say.Arguments.Count + 1];

        arguments[0] = say.Speaker;

        for (int i = 0; i < say.Arguments.Count; i++)
        {
            arguments[i + 1] = say.Arguments[i].Value;
        }

        Dispatch(CommandNames.Say, arguments);
    }

    void ExecuteDelete(DeleteNode delete)
    {
        Symbol symbol = RequireSymbol(delete.Name);

        if (symbol.Type != ObjectType.Character
            && symbol.Type != ObjectType.Image)
        {
            throw new RuntimeException(
                $"識別字 '{delete.Name}' 不是 character 或 image，無法刪除"
            );
        }

        _symbols.Remove(delete.Name);

        Dispatch(
            CommandNames.Delete,
            new object?[] { delete.Name }
        );
    }

    void ExecuteLoad(LoadNode load)
    {
        RequireSymbol(load.Name, ObjectType.Image);

        Dispatch(
            CommandNames.Load,
            new object?[]
            {
                load.Name,
                load.Source,
            }
        );
    }

    void ExecutePlace(PlaceNode place)
    {
        RequireSymbol(place.Name, ObjectType.Image);

        Dispatch(
            CommandNames.Place,
            new object?[]
            {
                place.Name,
                place.X,
                place.Y,
            }
        );
    }

    void ExecuteDisplay(DisplayNode display)
    {
        string target = display.Target ?? CommandNames.TextBar;

        if (display.Target is not null)
        {
            RequireSymbol(display.Target, ObjectType.Image);
        }

        Dispatch(
            display.Command == DisplayCommand.Show
                ? CommandNames.Show
                : CommandNames.Hide,
            new object?[] { target }
        );
    }

    void ExecuteJump(JumpNode jump)
    {
        Dispatch(
            CommandNames.Jump,
            new object?[] { jump.Target }
        );

        ApplyJump(jump.Target);
    }

    void ExecuteChoose(ChooseNode choose)
    {
        foreach (ChooseOptionNode option in choose.Options)
        {
            if (option.Target is not null
                && !_labels.ContainsKey(option.Target))
            {
                throw new RuntimeException(
                    $"找不到段落 '{option.Target}'"
                );
            }
        }

        string[] options = choose.Options
            .Select(option => option.Text)
            .ToArray();

        bool registered = Registry.TryGet(
            CommandNames.Choose,
            out _
        );

        object? result = Dispatch(
            CommandNames.Choose,
            options.Cast<object?>().ToArray()
        );

        if (result is null && registered)
        {
            _pendingChoice = choose;
            _state.WaitInput();
            return;
        }

        // 若指令集沒有實作 choose，預設選擇第一個選項
        int selected = result is null
            ? 0
            : result is int index
                ? index
                : throw new RuntimeException(
                    $"指令 '{CommandNames.Choose}' 的回傳值必須是選項索引"
                );

        ApplyChoice(choose, selected);
    }

    //readonly Stack<object?> _expr_heap = new();
    object ExecuteExpr(ExprNode expr)
    {
        switch(expr)
        {
            case BinaryExprNode binary:
                return ApplyExpr(
                    binary.Type,
                    ExecuteExpr(binary.Left),
                    ApplyExprSingleValue(binary.Right)
                );
            case SingleExprNode single:
                return ApplyExprSingleValue(single);
            default:
                throw new RuntimeException(
                    $"{expr.GetType()}是違法型別"
                );
        }
    }
    object ApplyExpr(OPType oP, object left, object right)
    {
        if(left is string || right is string)
            return StringCalculate(oP, left.ToString(), right.ToString());
        else if(left is int l && right is int r)
            return IntCalculate(oP, l, r);
        throw new RuntimeException(
            $"{left.GetType()} 或 {right.GetType()} 有違法型別"
        );
    }
    object ApplySign(bool possitive, object value)
    {
        if(possitive)
            return value;
        if(value is int INT)
            return -INT;
        throw new RuntimeException(
            $"不能對 {value.GetType()} 進行正負附值"
        );
    }
    object ApplyExprSingleValue(SingleExprNode single)
    {
        switch(single.Value)
        {
            case VariableNode variable: 
                return ApplySign(
                        single.Possitive,
                        RequireSymbol(variable.Target)?.Properties[variable.Property]
                        ?? throw new RuntimeException(
                            $"變數 {variable.Target} 未宣告 {variable.Property}"
                        )
                    );
            case LiteralNode literal:
                return ApplySign(single.Possitive, literal.Value);
            case SingleExprNode node:
                return ApplySign(single.Possitive, ApplyExprSingleValue(node));
            case BinaryExprNode binary:
                return ApplySign(single.Possitive, ExecuteExpr(binary));
            default:
                throw new RuntimeException(
                    $"{single.Value.GetType()} 不是合法型別"
                );
        }
    }
    object StringCalculate(OPType oP, string? left, string? right)
    {
        switch(oP)
        {
            case OPType.Add:
                return left + right;
            default:
                throw new RuntimeException(
                    $"String not Action: {oP}" //不知道該寫什麼
                );
        }
    }
    object IntCalculate(OPType oP, int left, int right)
    {
        switch(oP)
        {
            case OPType.Add:
                return left + right;
            case OPType.Sub:
                return left - right;
            /*case OPType.Mul:
                heap.Push(left*right);
                break;
            case OPType.Div:
                heap.Push(left/right);
                break;*/
            default:
                throw new RuntimeException(
                    $"Int not Action: {oP}" //不知道該寫什麼
                );
        }
    }
    void ApplyChoice(ChooseNode choose, int index)
    {
        if (index < 0 || index >= choose.Options.Count)
        {
            throw new RuntimeException(
                $"選項索引 {index} 超出範圍"
            );
        }

        ChooseOptionNode option = choose.Options[index];

        if (option.Target is not null)
        {
            ApplyJump(option.Target);
        }
    }

    void ApplyJump(string target)
    {
        if (!_labels.TryGetValue(target, out int position))
        {
            throw new RuntimeException(
                $"找不到段落 '{target}'"
            );
        }

        // 跳過 part 宣告本身，避免重複宣告
        _state.JumpTo(position + 1);
    }

    Symbol RequireSymbol(string name)
    {
        if (!_symbols.TryGet(name, out Symbol symbol))
        {
            throw new RuntimeException(
                $"識別字 '{name}' 必須先被宣告"
            );
        }

        return symbol;
    }

    Symbol RequireSymbol(string name, ObjectType type)
    {
        Symbol symbol = RequireSymbol(name);

        if (symbol.Type != type)
        {
            throw new RuntimeException(
                $"識別字 '{name}' 的型別必須是 {type}"
            );
        }

        return symbol;
    }

    object? Dispatch(string command, IReadOnlyList<object?> arguments)
    {
        return Registry.Execute(command, _context, arguments);
    }
}
