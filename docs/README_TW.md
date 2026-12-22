# Godot GalGame Language
又稱 GDG Language 或 GDGL

一種專為 GalGame 劇本設計而開發的腳本語言

我們提供的指令集僅適用於 CLI 環境

然而 Runtime 僅依賴 `CommandRegistry` 運作

因此你可以自行實作一套指令集，而不必使用我們提供的指令集

只要將自行實作的指令註冊至 `CommandRegistry` 即可

詳細教學請到[官網](https://gdgl.alus.tw/zh-tw/)查看

## 專案組成（Project Composition）

### GDGL.Runtime

包含狀態機、符號表以及直譯器

負責將 `ASTNode` 轉換為指令與參數

接著透過 `CommandRegistry` 查找該指令所對應的實作函式 並執行該函式

### GDGL.Language

定義 Token 與 AST

負責完成 Lexer 與 Parser 的實作

此模組不會實際執行任何指令

### GDGL.CommandRegistry

一個用於註冊與管理指令的註冊表

負責記錄每個指令的目標函式、名稱、參數型別等資訊

同時也提供註冊自定義指令集的功能

### GDGL.CommandSet

負責實作指令
