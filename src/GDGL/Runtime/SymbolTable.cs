namespace GDGL.Runtime;

using GDGL.Language.AST;

public sealed class Symbol
{
    public string Name { get; }
    public ObjectType Type { get; }

    public IDictionary<string, object?> Properties { get; } =
        new Dictionary<string, object?>(StringComparer.Ordinal);

    public Symbol(string name, ObjectType type)
    {
        Name = name;
        Type = type;
    }
}

public class SymbolTable
{
    readonly Dictionary<string, Symbol> _symbols =
        new(StringComparer.Ordinal);

    public IReadOnlyCollection<Symbol> Symbols => _symbols.Values;

    public int Count => _symbols.Count;

    public bool Contains(string name)
    {
        return _symbols.ContainsKey(name);
    }

    public bool TryGet(string name, out Symbol symbol)
    {
        if (_symbols.TryGetValue(name, out Symbol? value))
        {
            symbol = value;
            return true;
        }

        symbol = null!;
        return false;
    }

    public Symbol Declare(string name, ObjectType type)
    {
        if (_symbols.ContainsKey(name))
        {
            throw new RuntimeException(
                $"識別字 '{name}' 已經被宣告過了"
            );
        }

        Symbol symbol = new(name, type);

        _symbols.Add(name, symbol);

        return symbol;
    }

    public bool Remove(string name)
    {
        return _symbols.Remove(name);
    }

    public void Clear()
    {
        _symbols.Clear();
    }
}
