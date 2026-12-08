# CrossPet for Windows

CrossPet puts an animated companion beside the apps you work in. Claude can wait for your reply while GPT keeps working in another window. Each pet follows its own app, and you can click the pet to bring that app to the front.

![Claude, GPT, DeepSeek, and Gemini desktop companions](docs/images/cover.webp)

This is the English Windows fork of **lokicorvus/CrossPet**, based on version **1.4.1**. The Windows menus and settings are localized here. Some character dialogue and supporting guides are still in Chinese. [Original project and Chinese README](https://github.com/lokicorvus/crosspet)

## Working with companions

| What you want to do | How |
| --- | --- |
| Open a pet’s app | Double-click the pet. To use a single click, right-click a pet and choose **Settings → Character → Open app with → Single click**. |
| Keep several pets visible | Enable multiple pets under **Settings → Character**. Right-click any pet and open **Companions** to show or hide individual characters. A checkmark means the pet is visible. |
| Dismiss one pet | Right-click a secondary pet and choose **Hide this companion**. To bring it back, select its name under **Companions**. The main pet stays on screen. |
| Change an outfit | Right-click a secondary pet and choose **Change outfit**. For the main pet, open **Switch character** and choose an outfit listed under its name. Outfit choices depend on the installed character art. |

When a supported client reports activity, its companion can show that it is thinking, running a tool, waiting for input, or finished. You can drag pets to a screen edge to tuck them away. If you already use VPet-Agent, this fork can also read its local activity feed for Claude and GPT.

## Build the English version

From a full checkout of this branch, use the included packaging script in a Unix-like shell with the .NET 8 SDK, Python 3, and the utilities listed in the script. For example, on macOS with the SDK on your path:

```sh
git clone --branch english-windows --single-branch https://github.com/jiahaozhang2025/crosspet.git
cd crosspet
DOTNET="$(command -v dotnet)" sh tools/build-windows.sh
```

Extract `build/CrossPet-Windows.zip` on Windows and run `install.cmd`. The archive includes the web interface, character art, and integration tools alongside the executable. CrossPet’s built-in updater installs official upstream releases. To keep this fork’s English interface and companion controls when updating, install a package built from this branch. [Packaging script](tools/build-windows.sh) · [Windows guide in Chinese](docs/windows.md)

## Characters, credits, and licenses

CrossPet is an unofficial fan project created by **lokicorvus** with character designs from the community. The code uses the MIT license. Character artwork, designs, and prompts use CC BY-NC-SA 4.0. The artwork credits identify each character’s original creators. [Code license](LICENSE) · [Artwork license and creator credits](characters/LICENSE.md) · [Custom character guide in Chinese](docs/自定义角色.md)
