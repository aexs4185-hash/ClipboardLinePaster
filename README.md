# ClipboardLinePaster

一个 Windows 桌面应用，支持从剪贴板逐行粘贴内容，通过快捷键拦截和行选择窗口实现高效的多行文本输入。

## 功能特性

- **快捷键拦截**：全局快捷键监听，快速触发粘贴功能
- **逐行粘贴**：将剪贴板内容按行分割，逐行粘贴到目标应用
- **行选择窗口**：可视化选择要粘贴的行，支持鼠标交互
- **自动回车**：支持自动添加回车符，提高输入效率
- **轻量级应用**：基于 WPF 开发，资源占用少

## 快速开始

### 系统要求

- Windows 10 或更高版本
- .NET 8.0 Runtime

### 安装

1. 从 [Releases](https://github.com/aexs4185-hash/ClipboardLinePaster/releases) 下载最新版本
2. 解压文件
3. 运行 `ClipboardLinePaster.exe`

### 使用方法

1. 复制多行文本到剪贴板
2. 按下快捷键触发应用
3. 在弹出的行选择窗口中选择要粘贴的行
4. 应用会逐行粘贴内容到当前焦点窗口

## 项目结构

```
ClipboardLinePaster/
├── App.xaml                    # 应用配置
├── App.xaml.cs                 # 应用代码
├── MainWindow.xaml             # 主窗口 UI
├── MainWindow.xaml.cs          # 主窗口代码
├── LineSelectionWindow.xaml    # 行选择窗口 UI
├── LineSelectionWindow.xaml.cs # 行选择窗口代码
├── ClipboardProcessor.cs       # 剪贴板处理
├── KeyboardInterceptor.cs      # 快捷键拦截
├── LineBuffer.cs               # 行缓冲管理
├── FeatureController.cs        # 功能控制器
├── Paster.cs                   # 粘贴执行
├── ClipboardLinePaster.csproj  # 项目配置
└── README.md                   # 项目说明
```

## 依赖配置

项目基于 .NET 8.0 开发，使用 WPF 框架。

### 构建

```bash
dotnet build
```

### 发布

```bash
dotnet publish -c Release -o ./publish
```

## 许可证

MIT License - 详见 [LICENSE](LICENSE) 文件

## 贡献

欢迎提交 Issue 和 Pull Request！

## 作者

aexs4185-hash
