## 可視化語法樹
非正式語法描述語言
僅為溝通與可視化描述使用

### 主圖
```mermaid
flowchart TD
    script --> opt_nls
    script --> stmts
    
    opt_nls -->|OR| E2["ε"]
    opt_nls -->|OR| nls
    
    nls -->|OR| N1["multiple_newline"]
    nls -->|OR| NEWLINE
    
    N1 --> N2["nls"]
    N1 --> N3["NEWLINE"]
    
    stmts -->|OR| E1["ε"]
    stmts -->|OR| multiple_stmt
    
    multiple_stmt --> stmt
    multiple_stmt --> N4["nls"]
    multiple_stmt --> stmts1["stmts"]
    
    subgraph stmt_stmts_group[" "]
        stmts1
        stmt
        N4
    end
    
    stmt -->|OR| func
    stmt -->|OR| dclr
    stmt -->|OR| assign
    stmt -->|OR| branch
    stmt -->|OR| cond
```

### 子圖
func
```mermaid
flowchart TD
    func -->|OR| say_func
    func -->|OR| del_func
    func -->|OR| load_func
    func -->|OR| place_func
    func -->|OR| display_func
    
    del_func --> DELETE
    del_func --> ID0["IDENTIFIER"]
    
    load_func --> LOAD
    load_func --> ID7["IDENTIFIER"]
    load_func --> FROM
    load_func --> STRING5["STRING"]
    
    place_func --> PLACE
    place_func --> ID8["IDENTIFIER"]
    place_func --> TO1["TO"]
    place_func --> INTEGER1["INTEGER"]
    place_func --> INTEGER2["INTEGER"]
    
    display_func --> display_cmd
    display_func --> displable

    displable -->|OR| ID9["IDENTIFIER"]
    displable -->|OR| TEXTBAR
    
    display_cmd -->|OR| SHOW
    display_cmd -->|OR| HIDE
    
    subgraph display_cmd_group[" "]
        SHOW
        HIDE
    end
    style display_cmd_group fill:transparent,stroke:transparent
```

say_func
```mermaid
flowchart TD
    say_func --> speaker
    say_func --> COLON
    say_func --> sentences
    
    speaker -->|OR| ID2["IDENTIFIER"]
    speaker -->|OR| STRING6["STRING"]
    
    subgraph say_func_stmt_group[" "]
        speaker
        COLON
        sentences
    end
    
    sentences -->|OR| sentences_row
    sentences -->|OR| STRING1["STRING"]
    
    sentences_row --> sentences_row_r["STRING"]
    sentences_row --> sentences_row_l["sentences"]
    
    subgraph sentences_row_group[" "]
        sentences_row_l
        sentences_row_r
    end
```

dclr
```mermaid
flowchart TD
    dclr --> obj_type
    dclr --> IDENTIFIER
    
    subgraph dclr_stmt_group[" "]
        obj_type
        IDENTIFIER
    end
    
    obj_type -->|OR| CHARACTER
    obj_type -->|OR| IMAGE
    obj_type -->|OR| PART
```

assign
```mermaid
flowchart TD
    assign -->|OR| value_assign
    assign -->|OR| name_assign
    
    value_assign --> ID6["IDENTIFIER"]
    value_assign --> POSSESSIVE
    value_assign --> ID1["IDENTIFIER"]
    value_assign --> IS
    value_assign --> value_type
    
    name_assign --> ID5["IDENTIFIER"]
    name_assign --> NAMED
    name_assign --> STRING4["STRING"]

    subgraph assign_stmt_group[" "]
        ID6
        POSSESSIVE
        ID1
        IS
        value_type
    end
    
    value_type -->|OR| add_expr
    value_type -->|OR| STRING
    
    subgraph value_type_group[" "]
        add_expr
        STRING
    end
    style value_type_group fill:transparent,stroke:transparent
```

branch
```mermaid
flowchart TD
    branch -->|OR| jump
    branch -->|OR| choose
    
    jump --> TO
    jump --> ID3["IDENTIFIER"]
    
    choose --> choose_t["CHOOSE"]
    choose --> choose_args_row
    
    choose_args_row -->|OR| choose_arg
    choose_args_row -->|OR| choose_args
    
    choose_arg --> STRING2["STRING"]
    choose_arg --> opt_jump
    
    opt_jump -->|OR| jump1["jump"]
    opt_jump -->|OR| E2["ε"]
    
    choose_args --> choose_arg1["choose_arg"]
    choose_args --> choose_args_row1["choose_args_row"]
```

cond
```mermaid
flowchart TD
    cond --> IF1["IF"]
    cond --> expr_cond["bool_expr"]
    cond --> nls_cond["nls"]
    cond --> stmts_cond["stmts"]
    cond --> opt_else_ifs
    cond --> opt_else
    cond --> END_KW["END"]
    cond --> IF2["IF"]

    opt_else_ifs -->|OR| E_elif["ε"]
    opt_else_ifs -->|OR| else_if_row

    else_if_row --> else_if
    else_if_row --> opt_else_ifs1["opt_else_ifs"]

    else_if --> ELSE1["ELSE"]
    else_if --> IF3["IF"]
    else_if --> expr_elif["bool_expr"]
    else_if --> nls_elif["nls"]
    else_if --> stmts_elif["stmts"]

    opt_else -->|OR| E_else["ε"]
    opt_else -->|OR| else_branch

    else_branch --> ELSE2["ELSE"]
    else_branch --> nls_else["nls"]
    else_branch --> stmts_else["stmts"]
```

bool_expr
```mermaid
flowchart TD
    bool_expr -->|OR| and_expr
    bool_expr -->|OR| or_expr_row

    or_expr_row --> bool_expr_l["bool_expr"]
    or_expr_row --> OR_OP["OR"]
    or_expr_row --> and_expr_r["and_expr"]

    and_expr -->|OR| not_expr
    and_expr -->|OR| and_expr_row

    and_expr_row --> and_expr_l["and_expr"]
    and_expr_row --> AND_OP["AND"]
    and_expr_row --> not_expr_r["not_expr"]
```

not_expr
```mermaid
flowchart TD
    not_expr -->|OR| bool_primary
    not_expr -->|OR| not_expr_row

    not_expr_row --> NOT_OP["NOT"]
    not_expr_row --> not_expr1["not_expr"]

    bool_primary -->|OR| cmp_expr_row
    bool_primary -->|OR| bool_paren_expr

    bool_paren_expr --> LPAREN1["LPAREN"]
    bool_paren_expr --> bool_expr1["bool_expr"]
    bool_paren_expr --> RPAREN1["RPAREN"]

    cmp_expr_row --> add_expr_l["add_expr"]
    cmp_expr_row --> cmp_op
    cmp_expr_row --> add_expr_r["add_expr"]

    cmp_op -->|OR| EQ
    cmp_op -->|OR| NE
    cmp_op -->|OR| GT
    cmp_op -->|OR| LT
    cmp_op -->|OR| GE
    cmp_op -->|OR| LE
```

add_expr
```mermaid
flowchart TD
    add_expr -->|OR| unary_expr
    add_expr -->|OR| add_expr_row

    add_expr_row --> add_expr1["add_expr"]
    add_expr_row --> add_op
    add_expr_row --> primary_expr1["primary_expr"]

    add_op -->|OR| PLUS
    add_op -->|OR| MINUS

    unary_expr -->|OR| primary_expr
    unary_expr -->|OR| minus_primary_expr

    minus_primary_expr --> MINUS1["MINUS"]
    minus_primary_expr --> primary_expr2["primary_expr"]

    primary_expr -->|OR| INTEGER3["INTEGER"]
    primary_expr -->|OR| paren_expr
    primary_expr -->|OR| value_ref

    paren_expr --> LPAREN
    paren_expr --> add_expr2["add_expr"]
    paren_expr --> RPAREN

    value_ref --> ID10["IDENTIFIER"]
    value_ref --> POSSESSIVE0["POSSESSIVE"]
    value_ref --> ID11["IDENTIFIER"]
```
