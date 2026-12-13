# Keyshift

Switch between **Portuguese (Portugal)** on a laptop and **US ANSI** on an external keyboard as you type. Keyshift runs in the Windows notification area.

![Keyshift showing the Portuguese keyboard active](assets/preview.png)

## Get started

1. Enable the Portuguese (Portugal) and US keyboard layouts in Windows Settings. Both can sit under the same display language.
2. [Download Keyshift.exe](https://github.com/matt0day/Keyshift/releases/latest/download/Keyshift.exe) and place it in a permanent folder. This is an unsigned, portable Windows app for x64 Windows 10 and 11 with .NET Framework 4.8.
3. Run it and follow the pairing prompts. Tap one key on the laptop, then one on the external keyboard.
4. Turn on **Start at sign-in** if you want Keyshift to start in the tray. Click the tray icon to reopen the window. Right-click it to pause or exit.

If you change USB ports or replace a keyboard, use **Pair keyboards** again. The active card reflects the last layout Keyshift confirmed in the foreground application.

## How it works

Keyshift reads Windows Raw Input device headers and sends a layout request to the focused window when needed. It checks the resulting layout and can retry against the foreground window. It does not record typed characters, transmit data or require a driver.

Windows can process the first key before the layout change arrives. Some elevated applications, games and remote desktops may ignore switching. Pairing requires Windows to report distinct device IDs. Unpaired ACPI keyboards default to Portuguese and other HID keyboards default to US. Some mice also expose keyboard interfaces.

## Local settings

Pairing saves two device paths in `%LOCALAPPDATA%\Keyshift\devices.txt`. Optional `rules.txt` entries use one case-insensitive device prefix per line with an uppercase action, for example `IGNORE|\\?\HID#VID_1234&PID_ABCD`. Actions are `PT`, `US` and `IGNORE`. Exact paired IDs win, followed by the first matching rule. Restart after editing rules. Keep device paths private.

Start at sign-in uses the current user's Windows Run entry named Keyshift. To uninstall, turn that switch off, exit from the tray, and delete the executable and local settings. Remove any shortcuts you created.

## Build and test

Run `build.cmd` from the repository root. It uses the 64-bit .NET Framework C# compiler included with Windows and writes `bin\Keyshift.exe`. No NuGet packages are needed.

Run `.\tests\Test.ps1` in PowerShell with both layouts installed. The test routes synthetic device identifiers to a separate hidden test process and checks the resulting characters at scan code 0x27. It does not simulate physical USB hardware or guarantee first-key timing.
