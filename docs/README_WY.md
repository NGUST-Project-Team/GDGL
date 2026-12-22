# 戈多旮旯給木之言
亦稱 GDG Language 或稱 GDGL

為旮旯給木譜戲所用而造之

此案所奉之令集僅用於令臺

然樞機僅賴以 `CommandRegistry` 而行

亦可以自作令集 而不使此案所奉之令集也

籍錄自作之令集至 `CommandRegistry` 方行

望君觀其[津梁](https://gdgl.alus.tw/zh-tw/)而習之

## 輯構（Project Composition）

### GDGL.Runtime

即尚書省 亦行禮部、兵部尚書之責

含況機、符表、直譯樞機

行譯於 `ASTNode` 為令者、參者

遂尋於 `CommandRegistry` 得其令所向之式而行令也

### GDGL.Language

行禮部尚書之責

司詞法、語法之定奪

亦為 Lexer、Parser 之本

此節不行其令也

### GDGL.CommandRegistry

行戶部尚書之責

錄其令所向之式、名、參型等文訊

亦供籍錄自作令集之法

### GDGL.CommandSet

令集之本
