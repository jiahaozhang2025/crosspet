# CrossPet Windows 版

[English](README.md) · **简体中文**

![Claude、GPT、DeepSeek 和 Gemini 四个桌宠角色](docs/images/cover.webp)

CrossPet 让桌宠在桌面上陪你使用 AI。支持的应用开始工作、等你回复或完成任务时，桌宠会做出对应的动作。双击桌宠即可切回她代表的应用。

此 Windows 分支跟踪 [lokicorvus/CrossPet](https://github.com/lokicorvus/crosspet) 的开发分支，默认使用英文，并提供按角色显示或隐藏桌宠以及可选的 VPet-Agent 活动状态。

## 切换语言

右键桌宠，打开 **设置 → 通用 → 语言**，选择 **English**、**简体中文**或**繁體中文**。CrossPet 会记住你的选择。

| English | 简体中文 |
| --- | --- |
| ![英文设置界面，显示语言选择为 English](docs/images/settings-en.webp) | ![简体中文设置界面，显示语言选择为简体中文](docs/images/settings-zh-cn.webp) |

## 使用桌宠

| 功能 | 操作 |
| --- | --- |
| 打开桌宠对应的应用 | 双击桌宠。可在 **设置 → 角色 → 点她打开对应应用**中修改点击方式。 |
| 每个 AI 显示一只桌宠 | 在 **设置 → 角色**中打开**几个 AI 各显示一只**。 |
| 显示或隐藏角色 | 右键任意桌宠，打开**桌宠伙伴**。带勾的角色正在显示。也可以右键额外的桌宠，选择**隐藏这只桌宠**。 |
| 更换衣服 | 打开 **设置 → 角色**，或右键有替换衣服的桌宠，选择**换衣服**。 |
| 读取 VPet-Agent 活动状态 | 在 **设置 → 通用 → 高级**中打开**使用 VPet-Agent 活动状态**。 |

## 构建 Windows 版

完整克隆仓库后，在类 Unix 的 shell 中运行以下命令。需要 .NET 8 SDK、Python 3、`rsync` 和[打包脚本](tools/build-windows.sh)中用到的其他工具。

```sh
git clone --branch english-windows --single-branch https://github.com/jiahaozhang2025/crosspet.git
cd crosspet
DOTNET="$(command -v dotnet)" sh tools/build-windows.sh
```

在 Windows 上解压 `build/CrossPet-Windows.zip`，运行其中的 `install.cmd`。更新此分支时，请重新构建并安装；应用内更新会安装上游的官方发布版。[Windows 使用说明](docs/windows.md)

## 致谢与授权

CrossPet 是 **lokicorvus** 发起的非官方同人项目，角色设计来自社区。代码采用 MIT 许可，角色立绘、设计与提示词采用 CC BY-NC-SA 4.0 许可。[代码许可](LICENSE) · [立绘许可与作者名单](characters/LICENSE.md)
