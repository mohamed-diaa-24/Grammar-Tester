# 🧪 SyntaxPad

A real-time grammar tester built with **Avalonia UI** and the **GOLD Parser Engine**.  
Write code in your custom language and instantly see parse results and token breakdown — no button needed.

---

## ✨ Features

- 📝 **Live Parsing** — parses automatically as you type
- 🔤 **Token Table** — shows every lexeme and its token type in real time
- ✅ **Parse Output** — displays line-numbered input, success/failure, and detailed error messages
- 🎨 **Status Bar** — color-coded feedback (green / red / yellow)
- 🗑️ **Clear Button** — resets everything instantly

---

## 🖥️ UI Layout

![SyntaxPad Screenshot](Assets/SyntaxPad.png)

---

## 📖 Language Syntax

### Program Structure

Every program must start with `go` and end with `end`:

```
go
  <statements>
end
```

---

### 1. Variable Declaration

```
let <type> <name>;
let <type> <name> = <expr>;
```

**Types:** `int` · `float` · `str` · `bool`

```
go
  let int x;
  let float pi = 3.14;
  let str name = "Ahmed";
  let bool flag = true;
end
```

---

### 2. Assignment

```
set <name> = <expr>;
```

```
go
  let int x = 0;
  set x = x + 10;
end
```

---

### 3. If / If-Else

```
if (<condition>) { <statements> }
if (<condition>) { <statements> } else { <statements> }
```

**Comparison operators:** `==` · `!=` · `<` · `>` · `<=` · `>=`

```
go
  let int x = 5;
  if (x > 3) {
    let int y = 1;
  }
  if (x == 5) {
    let str msg = "five";
  } else {
    let str msg = "not five";
  }
end
```

---

### 4. For Loop

```
for (set <id> = <expr>; <condition>; <id>++) { <statements> }
```

```
go
  for (set i = 0; i < 10; i++) {
    let int x = i;
  }
end
```

---

### 5. For-Range Loop

```
for <id> in range(<expr>) { <statements> }
```

```
go
  for i in range(5) {
    let int x = i;
  }
end
```

---

### 6. Method Declaration

```
def <name>(<params>) { <statements> }
def <name>() { <statements> }
```

Parameters follow the format: `<type> <name>`

```
go
  def add(int a, int b) {
    let int result = a + b;
  }
  def greet() {
    let str msg = "hello";
  }
end
```

---

### 7. Method Call

```
call <name>(<args>);
call <name>();
```

```
go
  call add(1, 2);
  call greet();
end
```

---

### Expressions

Supports standard arithmetic with correct operator precedence:

| Operator | Description    |
| -------- | -------------- |
| `+`      | Addition       |
| `-`      | Subtraction    |
| `*`      | Multiplication |
| `/`      | Division       |
| `()`     | Grouping       |

```
go
  let int result = (3 + 4) * 2 - 1;
end
```

---

### Literals

| Type    | Example          |
| ------- | ---------------- |
| `int`   | `42`, `0`, `100` |
| `float` | `3.14`, `0.5`    |
| `str`   | `"hello world"`  |
| `bool`  | `true`, `false`  |

---

## 🔧 Full Example

```
go
  let int x = 10;
  let float pi = 3.14;

  def add(int a, int b) {
    let int result = a + b;
  }

  if (x > 5) {
    set x = x + 1;
  } else {
    set x = 0;
  }

  for (set i = 0; i < x; i++) {
    call add(i, 1);
  }

  for n in range(10) {
    let bool flag = true;
  }

  call add(3, 7);
end
```

---

## 🗂️ Project Structure

```
SyntaxPad/
├── Assets/
│   ├── avalonia-logo.ico
│   └── MyGrammer.cgt        ← GOLD Parser grammar table
├── libs/
│   ├── GoldParserEngine.dll
│   └── CalithaLib.dll
├── Models/
│   ├── MyParser.cs
│   └── RuleConstants.cs
|   └── RuleException.cs
|   └── SymbolConstants.cs
|   └── SymbolException.cs
├── ViewModels/
│   ├── MainWindowViewModel.cs
│   ├── TokenEntry.cs
│   └── ViewModelBase.cs
├── Views/
│   ├── MainWindow.axaml
│   └── MainWindow.axaml.cs
├── App.axaml
├── Program.cs
└── README.md
```

---

## 🚀 Getting Started

1. Clone the repository
2. Make sure `MyGrammer.cgt` is in the `Assets/` folder
3. Build and run:

```bash
dotnet run
```

---

## 🛠️ Built With

- [Avalonia UI](https://avaloniaui.net/) — cross-platform UI framework
- [GOLD Parser Engine](http://www.goldparser.org/) — grammar-based parser
- [CommunityToolkit.Mvvm](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/) — MVVM helpers
