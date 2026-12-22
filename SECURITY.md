# Reporting a sensitive problem

Please keep vulnerabilities, exposed credentials and private profile data out of public issues and pull requests.

Use the repository’s private vulnerability reporting option if available. If it is unavailable, ask the maintainer for a private channel without describing the issue publicly. Never send real broadcast credentials, full logs, character names, backups, private music or mod files.

Include the affected build, component, impact, and minimal steps using synthetic data. For a suspected leak, stop the affected broadcast and replace exposed credentials before sharing redacted evidence.

## Maintainer response

Acknowledge privately, reproduce on an isolated fixture, assess affected versions, and agree on disclosure timing with the reporter. Add regression coverage before releasing the fix. Document recovery steps without publishing private evidence. During Alpha, prioritize the latest Alpha build and the development branch.

For ordinary recovery issues, stop writes and preserve the entire profile before experimenting. See [the user guide](Motif-Wiki.md).
