// Author: Alus
//
// Descript:
// Test script for GDGL.Language.Runtime.cs
//
// Warnning:
// Don't use Console.Write
// Use Logger.WriteLine for print information
//

namespace GDGL.Tests.Language;

using GDGL.CommandSet;
using GDGL.Runtime;

using Xunit.Abstractions;

public class RuntimeTests
{
    private readonly ITestOutputHelper Logger;
        
    public RuntimeTests(ITestOutputHelper output)
    {
        Logger = output;
    }

    [Fact]
    public void StatementsTest()
    {
        string input = """
            
            // comment
            character ming
            
            ming's value is 0 // comment


            ming named "小明"
            ming : "abc"


            image img1
            load img1 from "path"
            hide img1
            show img1
            
            place img1 at 100 200

            hide textbar
            show textbar

            to part_a

            ming : "abc"
            ming : "abc"
            ming : "abc"

            part part_a

            choose "a" to part_b \ // comment
                   "b" to part_c \
                   "c"
            
            part part_b

            ming : "blablabla"

            part part_c
            
            delete ming

        """;

        Interpreter interpreter = new Interpreter(null, null, new StringReader("0\n"));

        CommandSet.Register(interpreter.Registry);

        interpreter.LoadFromString(input);

        interpreter.Run();
    }
}