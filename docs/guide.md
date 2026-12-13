# Keyboard rules and troubleshooting

[Back to Keyshift](../README.md)

## The wrong layout stays active

1. Press **Win + Space** to verify that both Portuguese (Portugal) and US are available. The language label can be English for both. Check the keyboard name in the list.
2. Open Keyshift from the tray. Check that automatic switching is enabled. Choose **Pair keyboards**, keep the window focused and tap one key on the laptop, then one on the external keyboard.
3. In a text editor, press the key immediately to the right of **L** a few times on each keyboard. With no modifiers, expect **ç** on Portuguese and **;** on US. If only the first character is wrong, see the timing note below.
4. If this happens in just one application, compare with Notepad. Some elevated applications, games and remote desktops may ignore requests.

Windows can process a first keystroke before the layout change arrives. Keyshift does not intercept and replay text. A tap of Shift before typing can help when the first character matters.

## Pairing stalls or a mouse changes the layout

Pairing needs two distinct keyboard device IDs. A receiver that exposes both keyboards as one device cannot distinguish them for Keyshift. Try a separate connection. Re-pair after changing ports if Windows assigns a different ID.

Some mice and headsets expose a keyboard interface. If an extra interface triggers unwanted changes, add a local rule for that interface. Keep identifiers private.

## Local settings and precedence

Open `%LOCALAPPDATA%\Keyshift` in File Explorer. The app creates `devices.txt` when you pair. The first line is the laptop and the second is the external keyboard.

To override defaults, create `rules.txt` in that folder. Each line contains an uppercase action and a case-insensitive device prefix separated by a vertical bar. This illustrative example uses fictional hardware identifiers.

```text
IGNORE|\\?\HID#VID_1234&PID_ABCD&MI_01
PT|\\?\HID#VID_1234&PID_ABCD
US|\\?\HID#VID_ABCD&PID_1234
```

Exact paired paths take priority. Next, the first matching rule wins, so put specific exceptions first. Otherwise, ACPI keyboards use Portuguese and HID keyboards use US. Unknown device types are ignored. Exit and reopen Keyshift after editing rules.

## Update or remove

Before moving the executable, disable **Start at sign-in**. Exit from the tray. To update, replace the executable, run the new copy and re-enable startup if desired. To uninstall, delete the executable, any shortcuts and the Keyshift settings folder. The startup toggle controls the current user's Windows Run entry named Keyshift.
