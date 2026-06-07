# VisualCodeRunner Mod 包

这个目录是可放入 VPet `mod` 目录的共享运行时插件包。

## 构建后内容

构建 `VisualCode.Runner` 后，项目会自动把以下文件复制到 `plugin/`：

- `VisualCode.Runner.dll`
- `VisualCode.Core.dll`

目录结构应为：

```text
VisualCodeRunner/
  info.lps
  plugin/
    load.lps
    VisualCode.Runner.dll
    VisualCode.Core.dll
```

## 使用方式

把整个 `VisualCode.Runner.Mod` 目录复制到 VPet 的 `mod` 目录，并可按需重命名为 `VisualCodeRunner`。启动 VPet 后，在 Mod 设置中启用该运行时插件；启用后，其他包含 `visualcode/scripts/*.vclps` 的脚本 Mod 才会执行。
