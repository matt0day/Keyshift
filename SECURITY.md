# Security and privacy

For a suspected vulnerability, use [Report a vulnerability](https://github.com/matt0day/Keyshift/security/advisories/new) on GitHub. If absent, open a blank-content issue titled “Private reporting channel requested” with no details. Wait for a private channel before sharing anything technical. Never post raw device paths, settings, entered text, credentials, personal screenshots or exploitable details publicly. Share affected version, Windows version, impact and minimal synthetic reproduction privately. The maintainer coordinates disclosure with the reporter. Prioritize the latest release, with no guaranteed response time or backports.

Core switching and setup must work locally without accounts, tracking or a network connection. Keep timing studies limited to aggregate outcomes. Improvements must preserve Windows security boundaries, application stability and the ability to pause.

## Trust boundaries and controls

| Boundary and risk | Required control and verification |
| --- | --- |
| Keyboard input and spoofed devices | Read Raw Input headers only. A device path is a routing hint, never a credential. Ignore unknown devices unless a local rule matches. Test unplug and handle reuse. Never record characters or transmit identifiers. |
| Local settings and shared machines | XML stores device paths, names and layout IDs in plain text under the user profile. Protect with Windows account permissions. Disable external XML resolution and bound input. Preserve invalid files. Check migration, partial writes and malformed input. Never upload profiles. |
| Foreground windows | Treat layout requests as rejectable and timing dependent. Check target and thread before retry. Test pause, focus changes and slow apps. Respect process integrity and secure desktop boundaries. No elevation, drivers, hooks, suppression or replay. |
| Startup and distribution | Use per-user setup, quoted Run value and explicit sign-in choice. Verify path and uninstall behavior. The update link opens GitHub on user request. No background downloader. Unsigned binaries require a trusted source. Hashes detect mismatches but do not authenticate publishers. |
| Dependencies and builds | Review compiler provenance and installer terms. Pin action SHAs, disable checkout credential persistence, use isolated hosted runners and read-only workflow permissions. Never load secrets or deploy from PR jobs. Never run untrusted contributions on a personal machine. |
| Repository and supply chain | Review input APIs, installer, tests, workflows, agent instructions and dependency changes. Require current human review. Keep push protection and secret scanning intact. Treat public reports, comments and logs as untrusted. Do not rely on AI as an independent approver. |

For a credible incident, stop candidate promotion, preserve minimal redacted evidence and alert the Founder privately. Coordinate revocation, release withdrawal, security-setting changes and disclosure with the Founder. Validate fixes against the original failure before recommending release. Never publish sensitive findings in a public tracker.
