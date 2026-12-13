# Contributing to Keyshift

Start with the [open issues](https://github.com/matt0day/Keyshift/issues). Before proposing a feature, check the [product boundaries](docs/operations.md#what-to-decline) and identify the repeated action or failure it removes.

## Build locally

Use an interactive x64 Windows session with .NET Framework 4.8. The character integration tests require Portuguese (Portugal) and US layouts. The app itself supports other layout selections. Fork the repository, clone your fork, and run these commands from its root in PowerShell.

```powershell
git switch -c improve-keyboard-switching
.\build.cmd
.\tests\Check.ps1
.\tests\Test.ps1
```

The build produces `bin\Keyshift.exe` without any NuGet dependencies. Exit any running instance from the tray before trying a new build. All instances share the same local settings.

To build the per-user installer, compile the app first and run `ISCC.exe setup.iss` with Inno Setup 6.7.4. The resulting installer is `bin\Keyshift-Setup.exe`.

## Where to make changes

| File | Responsibility |
| --- | --- |
| [Input.cs](src/Input.cs) | Windows Raw Input, layout detection and focused-window requests |
| [App.cs](src/App.cs) | Profile editing, tray menu and sign-in preferences |
| [Profiles.cs](src/Profiles.cs) | Layout choices, version 1 migration and profile storage |
| [Dashboard.cs](src/Dashboard.cs) | Settings window and interaction |
| [tests](tests/) | Cross-process character checks |

## Verify behavior

The profile suite tests migration, adding a third device, missing layouts, simulated French and German layout options, editing and removal. The character test uses simulated device identifiers and a hidden window. It checks eight character results at scan code 0x27, including a device that should be ignored. It cannot reproduce physical key timing.

For a change to input handling, also try real keyboards in a plain text editor. Alternate without a modifier. Report only aggregate first-key and later mismatch counts. Never record the characters typed. Repeat after reconnecting the external keyboard. Check that pausing leaves manual layout selection alone. State which checks you ran and which you could not run.

## Submit a pull request

Keep each change focused. Explain the behavior before and after, link the issue, and include a cropped screenshot for interface changes. Exclude executables, local settings, raw device paths and typed personal information. Contributions are covered by the [MIT license](LICENSE).

## How reviews work

Codex may assist with review. AI feedback never substitutes for independent human approval. Reviews consider project fit, correctness, safety, privacy, maintainability and test coverage. Please explain changes to startup behavior, dependencies, device data or network access explicitly. Contributors need one approving review before merging into main. New code changes dismiss stale approvals. Approval and merging are separate decisions.
