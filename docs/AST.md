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
    
    value_type -->|OR| expr
    value_type -->|OR| STRING
    
    subgraph value_type_group[" "]
        expr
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

expr
```mermaid
flowchart TD
    expr -->|OR| unary_expr
    expr -->|OR| expr_row
    
    unary_expr -->|OR| primary_expr
    unary_expr -->|OR| minus_primary_expr
    
    minus_primary_expr --> MINUS1["MINUS"]
    minus_primary_expr --> primary_expr2["primary_expr"]
    
    primary_expr --> |OR| INTEGER3["INTEGER"]
    primary_expr --> |OR| paren_expr
    primary_expr --> |OR| value_ref
    
    paren_expr --> LPAREN
    paren_expr --> expr1["expr"]
    paren_expr --> RPAREN
    
    expr_row --> expr2["expr"]
    expr_row --> op
    expr_row --> primary_expr1["primary_expr"]
    
    op -->|OR| PLUS
    op -->|OR| MINUS
    
    value_ref --> ID10["IDENTIFIER"]
    value_ref --> POSSESSIVE0["POSSESSIVE"]
    value_ref --> ID11["IDENTIFIER"]
```
