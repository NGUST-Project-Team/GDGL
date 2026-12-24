[中文](https://github.com/NGUST-Project-Team/GDGL/blob/main/docs/README_TW.md)
[文言華夏](https://github.com/NGUST-Project-Team/GDGL/blob/main/docs/README_WY.md)

# Godot GalGame Language
AKA GDG Language or GDGL

A script language that create for galgame script design

Our command set is only useful on cli

But the Runtime is only depend on CommandRegistry

So you can implement your own command set and not use our command set

Then register it in CommandRegistry

Read our [tutorial](https://gdgl.alus.tw/en/) for more

## Project Composition

### GDGL.Runtime
Include state machine, symbol table and the interpreter

Transfer the ASTNode to command and arguments

Then find the implementation function of this command in CommandRegistry

### GDGL.Language
Define the token and AST

Complete the lexer and parser

No code is executed here

### GDGL.CommandRegistry
A registry of commands

Record the target function of every commands

Including the name, target function, argument type, etc.

And you can register your command implementation here

### GDGL.CommandSet
Implementation of commands

## License
This project is licensed under the Apache License 2.0. See [LICENSE](https://github.com/NGUST-Project-Team/GDGL/blob/main/LICENSE) for details.
Third-party notices are listed in [THIRD-PARTY-NOTICES.txt](https://github.com/NGUST-Project-Team/GDGL/blob/main/THIRD-PARTY-NOTICES.txt).
