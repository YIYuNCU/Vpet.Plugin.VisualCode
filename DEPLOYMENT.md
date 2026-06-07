# VisualCode 部署方案

## 目标

部署分为两个部分：

- 编辑器部署：给 Mod 作者使用，用于创建和导出 `.vclps` 脚本。
- 运行时部署：给 VPet 玩家使用，用于在游戏中执行脚本 Mod。

脚本 Mod 不自带运行时代码，只依赖共享运行时 `VisualCodeRunner`。

## 前置条件

- Windows 10 或更高版本。
- .NET 8 Desktop Runtime。
- Microsoft Edge WebView2 Runtime。
- VPet 主程序可以正常加载代码插件 Mod。

开发机需要 .NET SDK 8 或更高版本。

## 构建产物

在仓库根目录执行：

```powershell
dotnet restore VisualCode.sln
dotnet build VisualCode.sln -c Release
```

生成的主要产物：

```text
VisualCode.Editor/bin/Release/net8.0-windows/
  VisualCode.Editor.exe
  VisualCode.Core.dll
  Microsoft.Web.WebView2.*.dll
  runtimes/
  Assets/Blockly/index.html

VisualCode.Runner.Mod/
  info.lps
  plugin/
    load.lps
    VisualCode.Runner.dll
    VisualCode.Core.dll
```

## 部署编辑器

1. 构建 Release。
2. 将 `VisualCode.Editor/bin/Release/net8.0-windows/` 整个目录打包为 `VisualCode.Editor`。
3. 分发给 Mod 作者。
4. Mod 作者运行 `VisualCode.Editor.exe`。
5. 在编辑器中选择“New Mod”或“Open Mod”，保存后会生成：

```text
YourMod/
  info.lps
  visualcode/
    scripts/
      ScriptName.vclps
```

说明：当前 Blockly 页面从 CDN 加载 Blockly。如果目标机器离线，需要后续把 Blockly 静态资源下载到 `Assets/Blockly/` 并改为本地引用。

## 部署 Runner 运行时

1. 构建 `VisualCode.Runner`。
2. 确认 `VisualCode.Runner.Mod/plugin/` 下已有：

```text
load.lps
VisualCode.Runner.dll
VisualCode.Core.dll
```

3. 将 `VisualCode.Runner.Mod` 复制到 VPet 的 `mod` 目录。
4. 建议复制后重命名为：

```text
VisualCodeRunner
```

5. 启动 VPet。
6. 在 Mod 设置中启用 `VisualCodeRunner`。
7. 如果 VPet 对代码插件有安全确认，需要允许该插件加载。

## 部署脚本 Mod

1. 使用 VisualCode Editor 创建或打开一个标准 VPet Mod。
2. 保存脚本，确认生成：

```text
visualcode/scripts/*.vclps
```

3. 将该 Mod 放入 VPet 的 `mod` 目录。
4. 在 VPet 中启用该脚本 Mod。
5. 确认 `VisualCodeRunner` 同时已启用。
6. 重启 VPet 或重新加载 Mod 后，Runner 会扫描并执行脚本。

## 验证步骤

构建验证：

```powershell
dotnet build VisualCode.sln -c Release
```

测试验证：

```powershell
dotnet run --project VisualCode.Tests -c Release
```

游戏内验证：

1. 安装并启用 `VisualCodeRunner`。
2. 安装 `samples/TouchHeadSayMod`。
3. 启用示例 Mod。
4. 触发摸头事件。
5. 桌宠应执行示例说话脚本。
6. 打开 Runner 设置窗口，确认能看到脚本加载状态和错误日志。

## 更新策略

- Runner 更新：替换 `VisualCodeRunner/plugin/VisualCode.Runner.dll` 和 `VisualCode.Core.dll`。
- 编辑器更新：替换整个 `VisualCode.Editor` 发布目录。
- 脚本格式更新：提高 `.vclps` 内的 `version`，Runner 遇到高版本脚本会跳过并提示升级。

## 回滚策略

- 禁用脚本 Mod：在 VPet Mod 设置中关闭对应脚本 Mod。
- 禁用运行时：关闭 `VisualCodeRunner`。
- 完全移除：从 VPet `mod` 目录删除 `VisualCodeRunner` 和对应脚本 Mod。

## 注意事项

- 脚本 Mod 依赖 `VisualCodeRunner`，单独安装不会执行。
- Runner 不执行任意 C#，只执行白名单积木动作。
- 涉及存档、公平性或经济数值的动作会调用 `HashCheckOff()`。
- 单个脚本连续异常 3 次后会被自动暂停，避免影响 VPet 主循环。
