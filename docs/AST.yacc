
script
    : opt_nls stmts
    ;

opt_nls
    :
    | nls
    ;

nls
    : nls NEWLINE
    | NEWLINE
    ;

stmts
    :
    | stmt nls stmts
    ;

stmt
    : func
    | dclr
    | assign
    | branch
    ;

func
    : del_func
    | say_func
    | load_func
    | place_func
    | display_func
    ;

// IDENTIFIER type need to be IMAGE or CHARACTER
del_func
    : DELETE IDENTIFIER
    ;

// IDENTIFIER type need to be CHARACTER
say_func
    : IDENTIFIER COLON sentences
    | STRING COLON sentences
    ;

sentences
    : sentences STRING
    | STRING
    ;

// IDENTIFIER type need to be IMAGE
load_func
    : LOAD IDENTIFIER FROM STRING
    ;

// IDENTIFIER type need to be IMAGE
place_func
    : PLACE IDENTIFIER TO INTEGER INTEGER
    ;

// IDENTIFIER type need to be IMAGE
display_func
    : display_cmd IDENTIFIER
    | display_cmd TEXTBAR
    ;

display_cmd
    : SHOW
    | HIDE
    ;

dclr
    : obj_type IDENTIFIER
    ;

obj_type
    : CHARACTER
    | IMAGE
    | PART
    ;

assign
    : value_assign
    | name_assign
    ;

// first IDENTIFIER type need to be CHARACTER
value_assign
    : IDENTIFIER POSSESSIVE IDENTIFIER IS value_type
    ;

// IDENTIFIER type need to be CHARACTER
name_assign
    : IDENTIFIER NAMED STRING
    ;

value_type
    : expr
    | STRING
    ;

branch
    : jump
    | choose
    ;

// IDENTIFIER type need to be PART 
jump
    : TO IDENTIFIER
    ;

choose
    : CHOOSE choose_args
    ;

choose_args
    : choose_arg
    | choose_arg choose_args
    ;

choose_arg
    : STRING opt_jump
    ;

opt_jump
    : jump
    |
    ;

expr
    : unary_expr
    | expr op primary_expr
    ;

op
    : PLUS
    | MINUS
    ;

unary_expr
    : primary_expr
    | MINUS primary_expr
    ;

primary_expr
    : INTEGER
    | value_ref
    | LPAREN expr RPAREN
    ;

// first IDENTIFIER must be CHARACTER
// second IDENTIFIER must be assignment
value_ref
    : IDENTIFIER POSSESSIVE IDENTIFIER
    ;
