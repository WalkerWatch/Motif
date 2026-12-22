# Motif 0.8.0 Alpha checklist

## Before publication

- [ ] Verify the [Windows release checks](BUILD.md) on the candidate and the three GitHub Actions jobs on the new repository.
- [ ] Check a clean install and rehearse a profile upgrade, interrupted save and restore using disposable copies. Confirm saved sets and music links survive a reload.
- [ ] Run the [two-client acceptance checks](Motif-In-Game-Acceptance.md), including a disconnect and restoration of normal speed.
- [ ] Review licenses, contributor guidance, credits and private reporting. Confirm branch protections when available.
- [ ] Follow the [release process](RELEASING.md). Verify public downloads and checksums before publishing the opt-in feed.

## After launch

Review reports of data loss first. Track unmeasured behavior separately from automated coverage. Evaluate [future coverage proposals](Contribution-Standards-DRAFT.md) against real regressions.
