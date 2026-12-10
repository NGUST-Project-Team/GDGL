namespace GDGL.Language;

public enum TokenType
{
    // dclr
    CHARACTER,
    IMAGE,
    PART,

    // func
    COLON,
    DELETE,
    CHOOSE,
    TO,
    PLACE,
    AT,
    LOAD,
    FROM,
    SHOW,
    HIDE,

    // assign
    NAMED,
    POSSESSIVE,
    IS,

    IDENTIFIER,
    TEXTBAR,

    // data type
    STRING,
    INTEGER,

    // expr
    PLUS,
    MINUS,
    MULTIPLE,
    DIVIDE,

    // ()
    LParen,
    RParen,
    
    NL, // new line
}
