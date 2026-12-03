namespace GDGL.CommandRegistry;

public delegate object? CommandHandler(
    CommandContext context,
    IReadOnlyList<object?> arguments
);

public sealed class CommandInfo
{
    public string Name { get; }

    public CommandHandler Handler { get; }

    internal CommandInfo(
        string name,
        CommandHandler handler)
    {
        Name = name;
        Handler = handler;
    }
}

public class CommandRegistry
{
    readonly Dictionary<string, CommandInfo> _commands = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyCollection<CommandInfo> Commands => _commands.Values;

    public void Register(
        string name,
        CommandHandler handler)
    {
        RegisterCore(
            name,
            handler
        );
    }

    public void RegisterVariadic(
        string name,
        CommandHandler handler)
    {
        RegisterCore(
            name,
            handler
        );
    }

    public bool TryGet(string name, out CommandInfo? command)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return _commands.TryGetValue(name, out command);
    }

    public object? Execute(
        string name,
        CommandContext context,
        IReadOnlyList<object?> arguments)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(arguments);

        if (!_commands.TryGetValue(name, out CommandInfo? command))
        {
            context.Output.WriteLine($"指令 '{name}' 尚未註冊");
            return null;
        }

        return command.Handler(context, arguments);
    }

    void RegisterCore(
        string name,
        CommandHandler handler)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(handler);

        if (_commands.ContainsKey(name))
        {
            throw new CommandException(
                $"指令 '{name}' 已經註冊過了"
            );
        }

        _commands.Add(
            name,
            new CommandInfo(
                name,
                handler
            )
        );
    }
}
