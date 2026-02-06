# PasteTool

Windows 桌面自增值生成工具，为快速粘贴序列编号而设计。

## ✨ 功能

- **灵活的 Pattern 定义**：用 `#` 表示数字(0-9)，`@` 表示字母(A-Z)，支持混合模式
  - 例如：`ORD-####` → `ORD-0000`, `ORD-0001`, ...
  - 例如：`CODE-@@-##` → `CODE-AA-00`, `CODE-AA-01`, ...
- **智能自增**：从最右侧字符开始递增，自动进位处理
- **自定义起始值**：指定从任意值开始生成序列
- **灵活的递增频率**：设置每 N 次粘贴时递增一次
- **全局快捷键监听**：启用后自动监听 `Ctrl+V`，无需切换应用窗口即可快速粘贴
- **粘贴历史**：保留最近 50 次粘贴记录，方便查看和管理
- **现代化界面**：基于 Fluent Design System 的 WinUI 3 界面

## 系统要求

- Windows 10 (19041) 或更高版本

## 🚀 快速开始

### 基础用法

1. **定义 Pattern**：在输入框输入格式，如 `ORD-####` 表示订单号
2. **指定起始值**（可选）：输入 `ORD-0001` 从该值开始
3. **启用全局监听**：切换开关开启 `Ctrl+V` 监听
4. **快速粘贴**：在任何应用中按 `Ctrl+V`，自动粘贴并递增

## 💡 技术栈

| 技术 | 说明 |
|------|------|
| **框架** | Windows App SDK 1.x + WinUI 3 |
| **语言** | C# 12, .NET 10 |
| **设计系统** | Fluent Design System |
| **底层 API** | Win32 全局键盘钩子 (SetWindowsHookEx) |
| **开发工具** | Visual Studio 2022 或 VS Code + .NET CLI |

## 🔧 构建

### 开发环境

```powershell
dotnet build
dotnet run
```

### Release 构建

```powershell
dotnet build -c Release
```

### 发布（支持多个架构）

```powershell
dotnet publish -c Release -r win-x64
dotnet publish -c Release -r win-x86
dotnet publish -c Release -r win-arm64
```

输出文件位于 `bin/Release/net10.0-windows10.0.19041.0/publish/{rid}/` 目录。

## 📁 项目结构

```
PasteTool/
├── Services/
│   ├── PatternGenerator.cs      Pattern 解析、值生成和递增
│   └── KeyboardHook.cs          全局键盘钩子监听 Ctrl+V
├── Views/
│   ├── MainPage.xaml            主界面布局 (XAML)
│   └── MainPage.xaml.cs         UI 交互逻辑 (C#)
├── App.xaml / App.xaml.cs       应用程序入口和资源
└── PasteTool.csproj             项目配置和依赖定义
```

## 🤝 贡献

欢迎提交 Issue 和 Pull Request！

## 📄 许可证

MIT License
