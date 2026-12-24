// Author: Alus
//
// Descript:
// Test script for GDGL.Language.Lexer.cs
//
// Warnning:
// Don't use Console.Write
// Use Logger.WriteLine for print information
//

namespace GDGL.Tests.Language;

using GDGL.Language;
using GDGL.Language.AST;

using Superpower;
using Superpower.Model;
using Xunit.Abstractions;

public class LexerTests
{
    private readonly ITestOutputHelper Logger;
    private readonly Tokenizer<TokenType> tokenizer = Lexer.Build();
    private readonly Parser parser = new Parser();

    public LexerTests(ITestOutputHelper output)
    {
        Logger = output;
    }

    [Fact]
    public void OneLineSTMTTest()
    {
        
    }

    [Fact]
    public void SingleLineAndTrailingCommentTest()
    {
        string input =
            "// 檔案開頭單行註解\n" +
            "character a1 // 行尾註解\n" +
            "    // 有縮排的單行註解\n" +
            "a1: \"https://example.com\" // 字串內的 // 不應被忽略\n" +
            "// 註解內有未閉合引號 \" 與關鍵字 character delete\n" +
            "//\n" +
            "// 檔尾註解沒有換行";

        TokenList<TokenType> tokens = tokenizer.Tokenize(input);

        TokenType[] expected =
        [
            TokenType.NL,
            TokenType.CHARACTER, TokenType.IDENTIFIER, TokenType.NL,
            TokenType.NL,
            TokenType.IDENTIFIER, TokenType.COLON, TokenType.STRING, TokenType.NL,
            TokenType.NL,
            TokenType.NL,
        ];

        Assert.Equal(expected, tokens.Select(t => t.Kind).ToArray());

        ASTNode ast = parser.Parse(tokens).Value;
        var stmts = Assert.IsType<StmtsNode>(ast);
        Assert.Equal(2, stmts.Statements.Count);
    }

    [Theory]
    [InlineData("character a1 // lf\na1: \"hi\"")]
    [InlineData("character a1 // crlf\r\na1: \"hi\"")]
    [InlineData("character a1 // cr\ra1: \"hi\"")]
    public void CommentWithDifferentLineEndingsTest(string input)
    {
        TokenList<TokenType> tokens = tokenizer.Tokenize(input);
        var stmts = Assert.IsType<StmtsNode>(parser.Parse(tokens).Value);
        Assert.Equal(2, stmts.Statements.Count);
    }

    [Theory]
    [InlineData("// 只有註解")]
    [InlineData("// 只有註解\n// 第二行註解\n")]
    [InlineData("//")]
    public void CommentOnlyScriptTest(string input)
    {
        TokenList<TokenType> tokens = tokenizer.Tokenize(input);
        var stmts = Assert.IsType<StmtsNode>(parser.Parse(tokens).Value);
        Assert.Empty(stmts.Statements);
    }
}