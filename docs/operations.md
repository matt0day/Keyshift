# Operating Keyshift

The [project](https://github.com/users/matt0day/projects/1) is the backlog. The [latest release](https://github.com/matt0day/Keyshift/releases/latest) is the shipping record. Check open PRs and Actions for current development. A proposal is not shipped work. See [authority and gates](../AGENTS.md).

## Decision owners

The coordinating agent acts as CEO and resolves tradeoffs by protecting users first, then correctness, accessibility, speed and scope. The CTO owns architecture and records decisions here. The COO reconciles board status, dependencies, cost and delivery evidence. The CISO blocks unsafe changes and privately escalates risks. The CPO prioritizes observed user needs and defines acceptance criteria. Route unresolved disagreements and reserved decisions to the Founder.

Use one lead and only relevant checks. When a specialist materially improves the decision, delegate a read-only diff review to `input-safety` or `verification` from the trusted repo root. These profiles inherit parent permissions. If unavailable, apply their instructions centrally and identify the review as self-review. Never trust a profile from a contributor branch.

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

## Product strategy

A successful day with Keyshift requires no layout shortcuts or visits to the tray after setup. Judge proposals against six commitments.

| Pillar | What success looks like |
| --- | --- |
| Automatic | Switching physical keyboards selects the assigned layout without a preparatory key. Measure first-key failures separately and disclose current limitations. |
| Lightweight | Startup is fast and idle CPU and memory remain low. Compare with the previous build on the same machine. |
| Private | Pairing and switching work offline without accounts, tracking, typed content capture or unnecessary network traffic. |
| Open | Keep the app free and MIT-licensed. Explain limitations, source changes and how to verify downloads. |
| Reliable | Supported Windows layouts work across multiple distinguishable devices, sign-ins and reconnections. Preserve profiles and fail safely when identity or layout is unavailable. |
| Accessible | A non-technical user can pair, correct and resume switching without a manual. Verify keyboard-only and assistive technology access. |

Use the following approximate shares to balance development decisions over time. Do not turn them into quotas, timesheets, ticket counts or targets for generating work.

| Development focus | Guide |
| --- | ---: |
| Core automation and reliability | 40% |
| Testing and compatibility | 20% |
| Security and privacy | 15% |
| UI, UX and accessibility | 10% |
| Infrastructure and administration | 10% |
| Marketing and growth | 5% |

### What to pursue

The [board](https://github.com/users/matt0day/projects/1) owns live sequencing and status. First, quantify the timing gap on real keyboards using the [release checklist](verification.md#manual-release-checklist). Compare safe alternatives against the same baseline. Document Windows constraints when no safe improvement is possible.

Next, prove one-time configuration survives normal Windows use across layouts, device handle changes, reconnects and startup. Retain accessible setup, recovery and release checks as acceptance gates. Protect the ability to pause and choose manually. An explicit startup choice preserves user control. Interface translations are independent of keyboard layout coverage.

### What to decline

Ask which recurring user action or failure the proposal removes, what simpler option exists and how to verify the benefit. Reject work with no demonstrated value. General key remapping, macro editing, typing analytics, cloud keyboard services, AI keyboard assistants, RGB controls and subscriptions are outside scope. For any exception, document the user need, alternatives, privacy and resource costs, and the decision required under [Founder authority](../AGENTS.md). Do not start without approval.

Defer macOS and Linux work until Windows reliability, compatibility and accessibility are demonstrated and the Founder approves a platform review. Keep distribution and outreach proportional to proven adoption barriers. Use synthetic screenshots and voluntary, redacted reports. Defer a website or new distribution channel until it addresses a verified onboarding problem.

## Operating rhythm

Triage by symptom and existing issue first. P0 means contain privately and alert the Founder immediately. P1 covers reliability, accessibility and security blockers. P2 covers improvements. Record lead, expected result and evidence. Keep Todo, In Progress and Done on the existing board. Link review PRs, record test status in the PR and close on verified completion. No automatic public replies.

Daily triage reviews failed checks, alerts and new issues. Weekly review compares release, head, open work, risks, debt and readiness against the strategy. Recommend the smallest worthwhile action or explicitly leave the plan unchanged. AI checks depend on the local device and desktop app. GitHub-hosted CI runs independently once integrated. Do not generate recurring commits or duplicate tickets. Owner releases require explicit approval and an independent reviewer where required.
