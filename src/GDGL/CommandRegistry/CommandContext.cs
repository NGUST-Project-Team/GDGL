namespace GDGL.CommandRegistry;

public sealed class CommandContext
{
    public TextWriter Output { get; }
    public TextReader Input { get; }

    public CommandContext(
        TextWriter? output = null,
        TextReader? input = null)
    {
        Output = output ?? Console.Out;
        Input = input ?? Console.In;
    }
}
