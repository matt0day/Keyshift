# Operating Keyshift

The [project](https://github.com/users/matt0day/projects/1) is the backlog. The [latest release](https://github.com/matt0day/Keyshift/releases/latest) is the shipping record. Check open PRs and Actions for current development. A proposal is not shipped work. See [authority and gates](../AGENTS.md).

## Decision owners

The coordinating agent acts as CEO and resolves tradeoffs by protecting users first, then correctness, accessibility, speed and scope. The CTO owns architecture and records decisions here. The COO reconciles board status, dependencies, cost and delivery evidence. The CISO blocks unsafe changes and privately escalates risks. The CPO prioritizes observed user needs and defines acceptance criteria. These are responsibilities, not staff positions. Route unresolved disagreements and reserved decisions to the Founder.

Use one lead and only relevant checks. Ask Codex to delegate a read-only diff review to `input-safety` or `verification` from the trusted repo root. These profiles inherit parent permissions. If unavailable, apply their instructions centrally and identify the review as self-review. Never trust a profile from a contributor branch.

| Function | Scope and deliverable | Accept when | Escalate when |
| --- | --- | --- | --- |
| Engineering | Implement scoped fixes with tests | Regression reproduced and covered | Breaking behavior |
| Architecture and research | Assess APIs and document alternatives | Benefit measured against baseline | New framework or platform |
| Security and privacy | Trace data and block unsafe paths | No leakage or new privilege | Exposure, interception, collection |
| QA | Design checks and record failures | Relevant gates pass | Untested critical path |
| UX and accessibility | Specify onboarding, focus and scaling | Tasks usable without mouse | Unreachable controls |
| DevOps and release | Prepare hashes and candidate manifest | Source and package verified | Publication, signing costs |
| Product | Rank user problems on board | Repro and completion criteria stated | Direction changes |
| Repository administration | Maintain labels, milestones, review routing | One tracked item per problem | Access or rule changes |
| Legal and compliance | Inventory notices and terms | Notices carried with distribution | Ambiguous rights or commercial use |
| Documentation | Keep setup and limitations accurate | Clean install steps reproducible | Unsupported claims |
| Brand and marketing | Prepare screenshots and release copy | Matches real build, no personal data | External publication |
| Community and support | Reproduce and classify reports | Minimal redacted evidence | Sensitive report or public reply |
| Internationalisation | Plan resources and culture tests | Interface text independent of layout | New translation commitments |
| Performance and reliability | Measure delays, idle load and recovery | Comparable runs and bounded retries | Regression or unexplained resource growth |

## Architecture decisions

- **ADR 1, retain Windows Forms.** The current .NET Framework app builds with the Windows compiler without NuGet runtime packages. Input.cs handles native events and requests, Profiles.cs maps stable layout IDs and device paths, App.cs coordinates startup and state, Dashboard.cs renders and edits assignments. Separate pure policy from Win32 as regression tests demand. A rewrite needs comparative measurements, privacy review, migration and rollback plans.
- **ADR 2, advisory switching.** Windows exposes [device headers](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-getrawinputdata) and [input locales](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-getkeyboardlayout). Handles can change and a receiver may hide device identity. A window may refuse a [layout request](https://learn.microsoft.com/windows/win32/winmsg/wm-inputlangchangerequest). Its [character translation](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-translatemessage) can precede switching. Keep first-key limitations visible. No guaranteed ordering, IME mode control or secure desktop support.
- **ADR 3, distribution.** Continue portable and per-user setup. The installer adds Start menu and removal support. Keep the executable lightweight. Evaluate signing and attestations separately before changing trust or paying fees. MIT covers project source. Preserve notices in distributions. Review [Inno Setup terms](https://jrsoftware.org/isfaq.php) for the exact compiler before redistribution or commercial use. Seek qualified advice on unclear license or privacy duties.

## Product and feedback

Serve multilingual users moving between physical keyboards. Compare first-key consistency, setup effort and footprint against manual Win+Space switching and Windows per-window preferences. Use reproducible cases and opt-in reports, no analytics. Keep screenshots synthetic and release notes clear about unsigned binaries. Evaluate WinGet after verification and upgrade testing. Consider a website only for a demonstrated onboarding gap. macOS and Linux need separate device identity, permission and input-source feasibility studies. Before translating the interface extract strings into resources, test long and right-to-left labels and preserve locale-independent IDs.

## Operating rhythm

Triage by symptom and existing issue first. P0 means contain privately and alert the Founder immediately. P1 covers reliability, accessibility and security blockers. P2 covers improvements. Record lead, expected result and evidence. Keep Todo, In Progress and Done on the existing board. Link review PRs, record test status in the PR and close on verified completion. No automatic public replies.

Daily triage reviews failed checks, alerts and new issues. Weekly review compares release, head, open work, risks, debt and readiness, then recommends one decision. AI checks depend on the local device and desktop app. GitHub-hosted CI runs independently once integrated. Do not generate recurring commits or duplicate tickets. Owner releases require explicit approval and an independent reviewer where required.
