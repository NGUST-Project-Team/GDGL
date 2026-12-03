namespace GDGL.CommandSet;

using GDGL.CommandRegistry;

public static class CommandSet
{
    public static void Register(CommandRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);

        registry.Register(
            CommandNames.Character,
            HandleCharacter
        );

        registry.Register(
            CommandNames.Image,
            HandleImage
        );

        registry.Register(
            CommandNames.Part,
            HandlePart
        );

        registry.Register(
            CommandNames.Set,
            HandleSet
        );

        registry.Register(
            CommandNames.Named,
            HandleNamed
        );

        registry.RegisterVariadic(
            CommandNames.Say,
            HandleSay
        );

        registry.Register(
            CommandNames.Delete,
            HandleDelete
        );

        registry.Register(
            CommandNames.Load,
            HandleLoad
        );

        registry.Register(
            CommandNames.Place,
            HandlePlace
        );

        registry.Register(
            CommandNames.Show,
            HandleShow
        );

        registry.Register(
            CommandNames.Hide,
            HandleHide
        );

        registry.Register(
            CommandNames.Jump,
            HandleJump
        );

        registry.RegisterVariadic(
            CommandNames.Choose,
            HandleChoose
        );
    }

    static object? HandleCharacter(
        CommandContext context,
        IReadOnlyList<object?> arguments)
    {
        context.Output.WriteLine($"[character] {arguments[0]}");

        return null;
    }

    static object? HandleImage(
        CommandContext context,
        IReadOnlyList<object?> arguments)
    {
        context.Output.WriteLine($"[image] {arguments[0]}");

        return null;
    }

    static object? HandlePart(
        CommandContext context,
        IReadOnlyList<object?> arguments)
    {
        context.Output.WriteLine($"[part] {arguments[0]}");

        return null;
    }

    static object? HandleSet(
        CommandContext context,
        IReadOnlyList<object?> arguments)
    {
        context.Output.WriteLine(
            $"[set] {arguments[0]}.{arguments[1]} = {arguments[2]}"
        );

        return null;
    }

    static object? HandleNamed(
        CommandContext context,
        IReadOnlyList<object?> arguments)
    {
        context.Output.WriteLine(
            $"[named] {arguments[0]} = {arguments[1]}"
        );

        return null;
    }

    static object? HandleSay(
        CommandContext context,
        IReadOnlyList<object?> arguments)
    {
        string message = string.Join(" ", arguments.Skip(1));

        context.Output.WriteLine($"{arguments[0]}: {message}");

        return null;
    }

    static object? HandleDelete(
        CommandContext context,
        IReadOnlyList<object?> arguments)
    {
        context.Output.WriteLine($"[delete] {arguments[0]}");

        return null;
    }

    static object? HandleLoad(
        CommandContext context,
        IReadOnlyList<object?> arguments)
    {
        context.Output.WriteLine(
            $"[load] {arguments[0]} from {arguments[1]}"
        );

        return null;
    }

    static object? HandlePlace(
        CommandContext context,
        IReadOnlyList<object?> arguments)
    {
        context.Output.WriteLine(
            $"[place] {arguments[0]} to {arguments[1]} {arguments[2]}"
        );

        return null;
    }

    static object? HandleShow(
        CommandContext context,
        IReadOnlyList<object?> arguments)
    {
        context.Output.WriteLine($"[show] {arguments[0]}");

        return null;
    }

    static object? HandleHide(
        CommandContext context,
        IReadOnlyList<object?> arguments)
    {
        context.Output.WriteLine($"[hide] {arguments[0]}");

        return null;
    }

    static object? HandleJump(
        CommandContext context,
        IReadOnlyList<object?> arguments)
    {
        context.Output.WriteLine($"[jump] {arguments[0]}");

        return null;
    }

    static object? HandleChoose(
        CommandContext context,
        IReadOnlyList<object?> arguments)
    {
        string[] options = arguments
            .Select(argument => (string)argument!)
            .ToArray();

        context.Output.WriteLine("[choose]");

        for (int i = 0; i < options.Length; i++)
        {
            context.Output.WriteLine($"  {i + 1}. {options[i]}");
        }

        int selected = int.Parse(context.Input.ReadLine()!);

        if (selected < 0 || selected >= options.Length)
        {
            throw new CommandException(
                $"選項索引 {selected} 超出範圍"
            );
        }

        context.Output.WriteLine(
            $"[choose] {selected + 1}. {options[selected]}"
        );

        return selected;
    }
}
