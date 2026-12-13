# Keyshift user guide

[Back to the project](../README.md)

## Choose a layout

Add a keyboard in Keyshift and tap a key on that device when prompted. Select a layout from the list. You can assign the same layout to several keyboards. Use **Edit** to change the name or layout and **Detect again** to bind an existing profile to a different device.

The layout list comes from the current Windows session. If a layout is missing, open **Windows settings**, find your language, open its language options and add the keyboard. In Keyshift select **Refresh layouts**. If Windows has not loaded the layout yet, sign out and back in. A profile marked **Unavailable** is skipped until the layout returns or you select another one.

An input method editor can have several internal modes. Keyshift switches Windows keyboard layouts and does not control those modes.

## Troubleshooting

| Symptom | Try this |
| --- | --- |
| The first character has the previous layout | Windows can deliver it before switching. Tap Shift first if the first character matters. |
| No change at all | Check that switching is on, confirm the layout with Win + Space, and try Notepad. Some applications ignore layout changes. |
| The app says the keyboard is already assigned | Edit the existing entry. A shared receiver may expose multiple keyboards as a single device. |
| A keyboard stopped working after reconnecting | Select its profile, choose **Edit → Detect again**, tap a key on that device, then save. |
| A mouse button switches the layout | Remove an accidental assignment and check legacy rules. Some mice expose keyboard interfaces. |

## Local data

Your profile list lives in `%LOCALAPPDATA%\Keyshift\keyboards.xml`. Keep it private. Exit Keyshift before backing it up or restoring it. The device identifiers are specific to your Windows installation. Starting with an empty list leaves unassigned keyboards alone.

On the first launch without an XML profile, Keyshift imports the previous version’s `devices.txt` if present. It keeps the original file. Existing `rules.txt` prefix overrides for PT, US and IGNORE still apply to unassigned devices. Exact assignments take priority. Exit Keyshift and rename the legacy rules file if you want to disable these overrides.

## Recover settings

If loading fails, exit Keyshift and make a private backup of the entire settings folder. Keep the original files. Move invalid settings out of that folder and restore a known good copy, or start fresh and pair again. Move the old devices.txt too if you do not want automatic migration. An invalid reload blocks edits until a successful refresh. Never attach these files to a public report.

## Update or uninstall

Right-click the tray icon and choose **Exit** before updating or uninstalling. Run the new installer to update. To uninstall, use Windows **Settings → Apps → Installed apps → Keyshift → Uninstall**. Your profile data stays in place for a future installation. Delete the remaining Keyshift settings folder if you want to remove those profiles.

For a portable copy, disable **Start at sign-in**, exit the app and remove the executable. If you move the portable file, enable startup again from its new location.
