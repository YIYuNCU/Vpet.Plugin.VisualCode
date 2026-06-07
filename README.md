# VisualCode

VisualCode 是一个独立的 VPet 可视化 Mod 脚本编辑器，目标是提供类似 Scratch 的积木式编辑体验。它不修改 VPet 主程序主体，也不并入现有 `VPet.ModMaker`。

## 项目结构

- `VisualCode.Core`：脚本文档模型、`.vclps` 序列化、校验器和受限解释器。
- `VisualCode.Editor`：WPF + WebView2 编辑器，内嵌 Blockly 工作区。
- `VisualCode.Runner`：共享 VPet 代码插件，继承 `MainPlugin`，负责执行已启用 Mod 中的 `visualcode/scripts/*.vclps`。
- `VisualCode.Runner.Mod`：Runner 的标准 VPet Mod 包目录。
- `VisualCode.Tests`：无额外测试框架依赖的基础冒烟测试。
- `samples`：示例脚本 Mod。

## 构建

```powershell
dotnet restore VisualCode.sln
dotnet build VisualCode.sln
```

## 运行编辑器

```powershell
dotnet run --project VisualCode.Editor
```

编辑器会把脚本保存到 VPet Mod 目录下：

```text
YourMod/
  info.lps
  visualcode/
    scripts/
      ScriptName.vclps
```

## 运行脚本

脚本 Mod 本身只包含数据文件。要在 VPet 中执行脚本，需要先安装并启用 `VisualCode.Runner.Mod` 共享运行时插件。

详细部署步骤见 [DEPLOYMENT.md](DEPLOYMENT.md)。
