# RememberJumpDistance

Beat Saber `1.40.8_7379` PC 端 mod 原型。

## 功能

在谱面详情页增加一排快速按钮，用来切换 `noteJumpStartBeatOffset`：

```text
近 / 较近 / 默认 / 较远 / 远
```

选择会按 `谱面 + 特征 + 难度` 记忆。切换到没有保存过设置的谱面或难度时，会自动恢复默认值。

点击任意按钮时，mod 会把玩家设置中的跳跃时长模式切到 `Dynamic`，并写入对应的跳跃距离偏移。

## 编译环境

不需要安装 Visual Studio，只需要 .NET SDK 10：

```cmd
winget install Microsoft.DotNet.SDK.10
```

## 配置 Beat Saber 路径

```cmd
copy local.props.example local.props
```

然后编辑 `local.props`，把 `BeatSaberDir` 改成你的 Beat Saber 安装目录。

## 构建

```cmd
build.cmd
```

## 安装

```cmd
install.cmd
```
