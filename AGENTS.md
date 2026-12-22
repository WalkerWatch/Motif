# Motif development

- Include new or updated automated tests with every new feature, bug fix or change to existing code. For refactors, add a characterization test for behavior that must stay the same.
- First reproduce bugs on a disposable fixture. Assert the expected user-visible result and the failure or boundary that triggered the change. For storage code, verify existing routines and music survive failures.
- Follow CONTRIBUTING.md for component tests. Run affected suites, then run the trusted Windows release check before packaging. Report failures, line and branch counts and any checks that need a live game separately.
- Keep real profiles, character names, room keys and personal paths out of fixtures. Never lower a coverage requirement or exclude production paths to make a change pass.
