# VisualCode 可视化 Mod 编辑器完整实现计划

## Summary

在 `G:\Code\Vpet\VisualCode` 新建独立可视化 Mod 编辑器和共享运行时插件。编辑器使用 WPF + WebView2 + Blockly 提供 Scratch 风格积木编程体验；运行时插件继承 VPet 的 `MainPlugin`，扫描已启用 mod 中的可视化脚本并通过受限解释器执行。

不修改 VPet 主程序主体，不并入现有 `VPet.ModMaker`。导出的脚本 mod 保持标准 VPet mod 目录结构，仅新增 `visualcode/scripts/*.vclps` 脚本文件；执行能力由单独安装并启用的 `VisualCodeRunner` 插件提供。

## Architecture

- `VisualCode.Editor`
  - WPF 桌面应用。
  - 内嵌 WebView2 承载 Blockly。
  - 负责新建、打开、编辑、校验、导出可视化脚本 mod。
- `VisualCode.Core`
  - 存放脚本文档模型、AST、校验器、LPS 序列化、能力描述。
  - 编辑器和运行时共用，避免两边各自解释格式。
- `VisualCode.Runner`
  - VPet 代码插件，继承 `VPet_Simulator.Windows.Interface.MainPlugin`。
  - `PluginName => "VisualCodeRunner"`。
  - 通过 `MW.OnModInfo` 扫描启用 mod。
  - 加载 `visualcode/scripts/*.vclps` 并绑定到 VPet 已开放事件。
- `VisualCode.BlocklyAssets`
  - Blockly 静态资源、块定义、生成器、编辑器页面。
  - 随 `VisualCode.Editor` 打包，不随现有 ModMaker 打包。

## Mod And Script Format

脚本 mod 目录继续使用 VPet 标准结构：

```text
SomeMod/
  info.lps
  icon.png
  visualcode/
    scripts/
      main.vclps
      item-events.vclps
```

`.vclps` 使用 LinePutScript 风格保存，核心字段：

- `visualcode`：文档根节点。
- `version`：脚本格式版本。
- `name`：脚本名称。
- `enabled`：是否启用。
- `event`：入口事件类型。
- `data`：Base64 UTF-8 JSON 文档，包含 Blockly 工作区和 AST。

第一版不把脚本编译成 C#，也不生成 DLL。脚本由 Runner 的受限解释器执行。

## Blockly Capabilities

第一版积木分为以下类别：

- 事件：游戏加载完成、插件加载完成、定时、新的一天、吃/使用物品、摸头、摸身体。
- 条件：事件物品名称匹配、基础比较、字符串包含。
- 动作：说话、播放动画、打开商店/设置/图库、添加物品、使用指定物品、记录日志、标记存档已修改。
- 数据：局部变量、事件上下文变量。
- 控制流：顺序执行、if/else、repeat、wait、stop script。

不提供任意 C#、反射、进程启动、网络访问、任意文件读写积木。

## Runner Behavior

`VisualCodeRunnerPlugin.LoadPlugin()`：

- 注册运行时状态。
- 扫描 `MW.OnModInfo`。
- 对每个启用 mod 查找 `visualcode/scripts/*.vclps`。
- 解析脚本并执行静态校验。
- 绑定可提前注册的事件，如定时器、`Event_TakeItem`、`Event_NewDay`、摸头、摸身体。

`VisualCodeRunnerPlugin.GameLoaded()`：

- 执行 `GameLoaded` 脚本。
- 将脚本状态写入运行时日志。

`VisualCodeRunnerPlugin.Setting()`：

- 打开运行状态窗口。
- 显示已加载脚本、所属 mod、绑定事件、最近错误。

错误处理：

- 单个脚本异常不得中断 VPet。
- 同一脚本连续异常超过 3 次后自动暂停。
- 错误信息记录脚本名、事件名、异常摘要。

## Editor UI

主界面布局：

- 左侧：脚本列表。
- 中间：Blockly 工作区。
- 右侧：脚本属性和校验结果。
- 顶部：新建、打开、保存、校验、导出。

核心功能：

- 新建 VisualCode mod。
- 打开已有 VPet mod。
- 新建脚本。
- 保存 `.vclps`。
- 校验脚本。
- 导出到当前 mod 目录。

WebView2 与 WPF 通信：

- Blockly 页面通过 `postMessage` 向 WPF 发送工作区 JSON 和 AST。
- WPF 通过 Core 校验并返回错误。
- Blockly 不直接访问文件系统。

## Security And Compatibility

- 默认不执行任意用户代码，只解释白名单积木。
- 每个可调用 VPet 接口必须在 `VPetCapabilityRegistryFactory` 显式登记。
- 修改存档、公平性、经济数值的动作必须标记为敏感能力，并由 Runner 在执行前调用 `HashCheckOff()`。
- 脚本格式使用版本号，Runner 遇到高版本脚本时跳过并提示升级。
- 第一版只兼容当前 VPet 公开接口，不修改 `IMainWindow`。

## Test Plan

- `.vclps` 读写往返不丢字段。
- Blockly JSON 转 AST。
- AST 校验能发现缺失参数、未知能力、未知事件。
- 解释器能执行顺序、条件、循环、等待和停止。
- Runner 能加载包含点击、吃东西、新一天和定时事件的测试 mod。
- 单脚本异常能被捕获并记录。
- 编辑器能新建、保存、关闭后重新打开脚本。

## Assumptions

- 使用 WebView2 + Blockly。
- VisualCode 是独立项目，不塞进现有 ModMaker。
- Runner 是独立共享插件，不修改 VPet 主程序主体。
- 第一版覆盖 VPet 已公开接口中的安全可解释调用。
- 脚本 mod 依赖用户安装并启用 `VisualCodeRunner`。
- 不支持任意 C# 生成、编译和执行。
