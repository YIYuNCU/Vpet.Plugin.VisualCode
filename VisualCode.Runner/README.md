# VisualCodeRunner

`VisualCodeRunner` 是 VisualCode 的共享 VPet 代码插件运行时。

它会扫描当前已启用 Mod 下的 `visualcode/scripts/*.vclps` 文件，校验脚本文档，并通过受限解释器执行脚本。运行时不会编译或执行任意 C# 代码。

## 主要职责

- 在 `LoadPlugin()` 中加载脚本并绑定事件。
- 在 `GameLoaded()` 中执行游戏加载完成事件脚本。
- 监听新的一天、吃/使用物品、摸头、摸身体和定时事件。
- 通过 `VPetCapabilityRegistryFactory` 显式登记可调用的 VPet 能力。
- 在 `Setting()` 中打开脚本加载状态和错误日志窗口。

## 安全边界

- 新动作必须先注册到 `VPetCapabilityRegistryFactory`。
- 修改物品、存档或经济数值的动作会先调用 `HashCheckOff()`。
- 单个脚本连续异常 3 次后会被自动暂停。
- Runner 不提供反射、进程启动、网络访问或任意文件读写能力。
