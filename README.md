# CrossPet for Windows

**English** · [简体中文](README.zh-CN.md)

![Claude, GPT, DeepSeek, and Gemini desktop companions](docs/images/cover.webp)

CrossPet puts animated companions beside the AI apps you use. Pets react to supported apps as they work, wait for your reply, and finish. You can double-click a pet to bring its app to the front.

This Windows fork tracks the development branch of [lokicorvus/CrossPet](https://github.com/lokicorvus/crosspet). It opens in English by default and includes per-character companion visibility controls and optional VPet-Agent activity.

## Switch languages

Right-click a pet and open **Settings → General → Language**. Choose **English**, **简体中文** (Simplified Chinese), or **繁體中文** (Traditional Chinese). CrossPet remembers your choice.

| English | 简体中文 |
| --- | --- |
| ![CrossPet in English with English selected under Display language](docs/images/settings-en.webp) | ![CrossPet in Simplified Chinese with 简体中文 selected under 显示语言](docs/images/settings-zh-cn.webp) |

## Use your companions

| What you want to do | How |
| --- | --- |
| Open a pet’s app | Double-click the pet. Change the gesture under **Settings → Characters → Click her to open the app**. |
| Keep one pet per AI app | Enable **One pet per AI** under **Settings → Characters**. |
| Show or hide a character | Right-click any pet and use **Companions**. A checkmark means the character is visible. A secondary pet also has **Hide this companion** in its own menu. |
| Change an outfit | Open **Settings → Characters**, or right-click a companion and choose **Change Outfit** when it has alternate outfits. |
| Read VPet-Agent activity | Enable **Use VPet-Agent activity** under **Settings → General → Advanced**. |

## Build for Windows

Use a full checkout with the .NET 8 SDK, Python 3, and a Unix-like shell with `rsync` and the other utilities used by the [packaging script](tools/build-windows.sh).

```sh
git clone --branch english-windows --single-branch https://github.com/jiahaozhang2025/crosspet.git
cd crosspet
DOTNET="$(command -v dotnet)" sh tools/build-windows.sh
```

On Windows, extract `build/CrossPet-Windows.zip` and run `install.cmd` inside it. Build and install a fresh package from this branch to update the fork. The in-app updater installs official upstream releases. [Windows guide in Chinese](docs/windows.md)

## Credits and licenses

CrossPet is an unofficial fan project by **lokicorvus**, with character designs from the community. The code is MIT-licensed. The character artwork, designs, and prompts are licensed under CC BY-NC-SA 4.0. [Code license](LICENSE) · [Artwork license and creator credits](characters/LICENSE.md)
