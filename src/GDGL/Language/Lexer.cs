namespace GDGL.Language;

using Superpower;
using Superpower.Model;
using Superpower.Parsers;
using Superpower.Tokenizers;

public static class Lexer
{
    public static Tokenizer<TokenType> Build()
    {
        return new TokenizerBuilder<TokenType>()
            // ignore white space and Tab but keep new line
            .Ignore(
                Character.EqualTo(' ')
                    .Or(Character.EqualTo('\t'))
                    .AtLeastOnce()
            )
            // ignore single-line and trailing comments (// ...) while keeping new line
            .Ignore(Comment.CPlusPlusStyle)
            .Ignore(ExplicitLineContinuation())
            .Match(Span.EqualTo('('), TokenType.LPAREN)
            .Match(Span.EqualTo(')'), TokenType.RPAREN)
            .Match(Span.EqualTo('-'), TokenType.MINUS)
            .Match(Span.EqualTo('+'), TokenType.PLUS)
            .Match(Span.EqualToIgnoreCase("'s"), TokenType.POSSESSIVE)
            .Match(QuotedString.CStyle, TokenType.STRING)
            .Match(Numerics.Natural, TokenType.INTEGER)
            .Match(Character.EqualTo(':'), TokenType.COLON)
            .Match(Keyword("character"), TokenType.CHARACTER)
            .Match(Keyword("textbar"), TokenType.TEXTBAR)
            .Match(Keyword("choose"), TokenType.CHOOSE)
            .Match(Keyword("delete"), TokenType.DELETE)
            .Match(Keyword("named"), TokenType.NAMED)
            .Match(Keyword("image"), TokenType.IMAGE)
            .Match(Keyword("place"), TokenType.PLACE)
            .Match(Keyword("part"), TokenType.PART)
            .Match(Keyword("load"), TokenType.LOAD)
            .Match(Keyword("from"), TokenType.FROM)
            .Match(Keyword("show"), TokenType.SHOW)
            .Match(Keyword("hide"), TokenType.HIDE)
            .Match(Keyword("is"), TokenType.IS)
            .Match(Keyword("to"), TokenType.TO)
            .Match(Keyword("at"), TokenType.AT)
            .Match(Identifier.CStyle, TokenType.IDENTIFIER)
            .Match( // New Line (support for LF, CRLF and CR)
                Span.EqualTo("\r\n").Try()
                    .Or(Span.EqualTo("\n"))
                    .Or(Span.EqualTo("\r")),
                TokenType.NL
            )
            .Build();
    }

    // Match a whole word so that "character1" is still an identifier
    static TextParser<TextSpan> Keyword(string keyword)
    {
        return Span.MatchedBy(
            Span.EqualToIgnoreCase(keyword)
                .IgnoreThen(
                    Parse.Not(
                        Character.Matching(
                            c => char.IsLetterOrDigit(c) || c == '_',
                            "identifier character"
                        )
                    )
                )
        );
    }

    static TextParser<TextSpan> ExplicitLineContinuation()
    {
        var horizontalSpace =
            Character.EqualTo(' ').Or(Character.EqualTo('\t')).Many();

        var newline =
            Span.EqualTo("\r\n").Try()
                .Or(Span.EqualTo("\n"))
                .Or(Span.EqualTo("\r"));

        return Span.EqualTo("\\")
            .IgnoreThen(horizontalSpace)
            .IgnoreThen(Comment.CPlusPlusStyle.Many())
            .IgnoreThen(horizontalSpace)
            .IgnoreThen(newline);
    }
}
