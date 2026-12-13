![Keyshift — per-keyboard layouts on Windows](assets/banner.svg)

<p align="center">
  <a href="https://github.com/matt0day/Keyshift/releases/latest/download/Keyshift-Setup.exe"><strong>Download Windows installer</strong></a> &nbsp; · &nbsp;
  <a href="https://github.com/matt0day/Keyshift/releases/latest/download/Keyshift.exe">Portable version</a> &nbsp; · &nbsp;
  <a href="https://github.com/matt0day/Keyshift/releases">Release notes</a> &nbsp; · &nbsp;
  <a href="https://github.com/users/matt0day/projects/1">Roadmap</a>
</p>

# Keyshift

**Give each keyboard its own layout.** Keyshift is a free, open-source Windows tray app. It identifies the keyboard you type on and asks the active window to use the layout you picked for that device.

Use a French laptop with a US mechanical keyboard, a German keyboard at work, or several keyboards with the same layout. You can name each device and change its assignment at any time.

<p align="center"><img src="assets/preview.png" width="550" alt="Keyshift 2.0 showing an example laptop and desk keyboard, each assigned a different layout"></p>

## Install on Windows

Use **Windows 10 or 11 x64** with .NET Framework 4.8. Keyshift lists keyboard layouts available to your Windows session. It does not install language packs or select individual IME modes.

1. Download and run [Keyshift-Setup.exe](https://github.com/matt0day/Keyshift/releases/latest/download/Keyshift-Setup.exe). It installs for your account and adds a Start menu shortcut. The [portable executable](https://github.com/matt0day/Keyshift/releases/latest/download/Keyshift.exe) also runs without setup. Both files are unsigned. [Release checksums](https://github.com/matt0day/Keyshift/releases/latest/download/SHA256SUMS.txt) are available.
2. Open **Keyshift → Add keyboard**. While the dialog is active, tap a key on the keyboard you want to identify.
3. Give it a name, choose a Windows keyboard layout and select **Save**. Repeat for your other keyboards.
4. Type in a text editor to try it. Enable **Start at sign-in** if you want automatic startup.

<p align="center"><img src="assets/editor.png" width="410" alt="Editing a keyboard name and selecting a Windows layout"></p>

**Missing a layout?** Use **Windows settings** to add it under your language’s keyboard options. Return to Keyshift and select **Refresh layouts**. To reconnect a keyboard after a port change, select **Edit → Detect again**.

**Upgrading from 1.0?** Exit the previous copy from the tray before running setup. Keyshift imports your existing laptop and external assignments. If you moved from a portable copy, check the sign-in option in the new installation.

## Everyday use

| I want to… | What to do |
| --- | --- |
| Change a layout | Select a keyboard and choose **Edit**, or press Enter on the selected row. |
| Stop switching temporarily | Uncheck **Automatic switching** or use the tray menu. |
| Leave a device alone | Select its profile and choose **Remove**. Check any legacy override rules. |
| Keep the app in the background | Close the window. Click the **K** tray icon to reopen it. |
| Check for an update | Right-click the tray icon and choose **View releases on GitHub**. |

## Privacy and limitations

Keyshift uses Windows Raw Input device headers. It stores keyboard names, device paths and layout identifiers locally. It does not log typed characters or send telemetry. Unassigned devices leave the current layout unchanged unless a legacy local rule applies.

Windows can process a first keystroke before the switch arrives. Some games, elevated windows and remote desktops may ignore requests. Two keyboards that Windows reports as one device cannot be assigned separately. See the [user guide](docs/guide.md) for troubleshooting and removal.

## Open source

[Report an issue](https://github.com/matt0day/Keyshift/issues/new/choose) · [Read the contribution guide](CONTRIBUTING.md) · [Explore the roadmap](https://github.com/users/matt0day/projects/1)

Keyshift is released under the [MIT License](LICENSE). You can use, modify and redistribute it with the license and copyright notice.

## Project safeguards

[Report a security concern](SECURITY.md) · [Test and release checklist](docs/verification.md) · [Maintainer guide](docs/operations.md)
