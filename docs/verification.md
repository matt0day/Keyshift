# Verification and release

## Evidence tiers

1. **Isolated Windows checks** — run `./tests/Check.ps1` and `./build.cmd` from a clean checkout. Use synthetic profiles and a temporary directory. No installed layout pair, USB devices or signed-in desktop should be needed. Warning-free compilation, policy and local documentation checks are mandatory. The API review patterns are a guardrail, not a vulnerability scanner.
2. **Interactive Windows integration** — run `./tests/Test.ps1` with US and Portuguese (Portugal) installed in the same session. Exercise the profile editor, migration and all eight character assertions. The test requests a layout first and posts synthetic input to a test window. It measures neither hardware identity nor real first-key order. Never use real typed input as a fixture.
3. **Hardware and usability** — record OS build, display scale, app type, count of trials and aggregate outcomes only. Do not collect character streams, device paths or personal screenshots.

## Manual release checklist

- [ ] Clean user, Windows 10 and 11 x64. Install, open, pair three distinct devices including two non-US/PT layouts. Edit, remove, restart and migrate a version 1 profile. Enable startup and sign out and back in. Verify one tray instance, intact assignments and automatic switching before opening settings. Disable startup and confirm that choice persists. Verify upgrade and uninstall in a disposable profile.
- [ ] Alternate keyboards 20 times per app in Notepad and a browser without a warm-up key. Tally first and later mismatches separately. Try Shift, AltGr and dead keys. Test rapid alternation, focus changes and an app that refuses requests. No stuck modifiers or repeated switching after focus changes.
- [ ] Pause, choose manually with Win+Space, type and confirm no forced change. Resume. Try an unknown device. Reconnect in the same port and confirm the saved assignment works without re-pairing when the identity is unchanged. For a changed path, verify safe fallback and recovery with Detect again. Verify missing layout and refresh behavior. Confirm error recovery with synthetic damaged settings.
- [ ] Complete setup and editing with Tab, Shift+Tab, Enter and Escape. Check focus, name and state with Narrator, high contrast, 100/150/200% DPI, large text and mixed displays. Confirm setup is possible without reading docs.
- [ ] Compare five cold starts, idle CPU and private bytes after 60 seconds and after 100 profile changes with the previous build on the same host. Investigate sustained growth or over 20% regression in median startup or memory.

## Candidate gates

Require passing applicable checks on the exact SHA, zero unresolved critical privacy or data-loss findings, zero unexplained subsequent-character mismatches, first-key mismatch counts compared with the prior build under the same conditions, with regressions investigated and no new usability blockers. Missing evidence is pending, never a pass. Review exceptions with the Founder. Verify README, screenshots, limitations, notices and migration against the binary.

Dispatch Verify Keyshift from reviewed main for a short-lived unsigned portable candidate. From a trusted checkout of that revision, run `./tests/VerifyCandidate.ps1 -Directory PATH -Commit FULL_SHA` on the extracted download. Verify the run origin separately. This checks internal consistency and the license, not publisher identity. For setup build from a clean checkout using [build instructions](../CONTRIBUTING.md), record compiler versions and test the installer separately. Include LICENSE, source SHA and checksums for both binaries. Compare independent builds before claiming reproducibility. Current checksums are not signatures or attestations. Evaluate attestations only in a separate trusted build after permission review.

Record results, blockers, rollback to the prior verified binary and settings compatibility in the PR. Get explicit Founder approval before tagging or publishing. Verify downloaded artifacts against the original SHA-256 manifest. Never automate public release or silent updates.
