![Keyshift — two keyboards, each with its own layout](assets/banner.svg)

<p align="center">
  <a href="https://github.com/matt0day/Keyshift/releases/latest/download/Keyshift.exe"><strong>Download for Windows x64</strong></a> &nbsp; · &nbsp;
  <a href="https://github.com/matt0day/Keyshift/releases">Release notes</a> &nbsp; · &nbsp;
  <a href="https://github.com/users/matt0day/projects/1">Roadmap</a> &nbsp; · &nbsp;
  <a href="CONTRIBUTING.md">Contribute</a>
</p>

# Keyshift

**Keyshift is a free, open-source Windows app that switches keyboard layouts as you type.** Use a Portuguese laptop keyboard at home and a US keyboard at your desk? Leave both connected. Keyshift checks which one you’re using and asks the active app to switch layouts for you.

| Keyboard | Windows layout | Key to the right of L |
| --- | --- | :---: |
| Built-in laptop | Portuguese (Portugal) | **ç** |
| External keyboard | US (ANSI) | **;** |

<p align="center"><img src="assets/preview.png" width="420" alt="Keyshift window with Portuguese active, automatic switching on and start at sign-in enabled"></p>

## Get started

You’ll need **Windows 10 or 11 x64**, .NET Framework 4.8 and two keyboards that Windows can distinguish. This release supports the Portuguese (Portugal) and US layout pair.

1. **Check your layouts.** Press **Win + Space**. If either keyboard is missing, add it under your language’s keyboard options in Windows Settings. You can keep your display language.
2. **[Download Keyshift.exe](https://github.com/matt0day/Keyshift/releases/latest/download/Keyshift.exe)** to a permanent folder and open it. The portable app is unsigned. No installer or extra driver is required.
3. **Pair your keyboards.** Keep Keyshift in focus. Tap a key on the laptop, then on the external keyboard.
4. **Try it in Notepad.** Type with each keyboard in turn. Use the table above to check the layout. Enable **Start at sign-in** if you want Keyshift to launch automatically.

Closing the window keeps the app running. Click the **K** tray icon for settings, or right-click to pause or exit.

> [!NOTE]
> Windows may process the first keystroke before a layout change arrives. Some games, elevated apps and remote desktops may ignore the request. See the [troubleshooting guide](docs/guide.md) for pairing, timing, device rules and removal.

## Privacy and design

Keyshift reads the device header from Windows Raw Input and requests a layout change from the focused window. It checks which layout the window accepted. It does not record typed characters or send data over the network. Paired device paths stay in your Windows profile.

## Get involved

- [Report a bug or propose a feature](https://github.com/matt0day/Keyshift/issues/new/choose). Keep device paths out of public reports.
- [Explore the public roadmap](https://github.com/users/matt0day/projects/1) to see shipped work and ideas under discussion.
- [Build and test the app](CONTRIBUTING.md) with the included C# build script. No NuGet packages are required.

## License

Keyshift is open source under the [MIT License](LICENSE). You can use, modify and redistribute it. Include the copyright and license notice with copies or substantial portions of the software.
