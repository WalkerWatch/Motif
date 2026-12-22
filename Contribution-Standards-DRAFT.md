# Future coverage proposals

The [Alpha contribution standards](CONTRIBUTING.md#alpha-contribution-standards) apply today. This draft concerns additional pull request reporting for Beta and later.

## Trial changed-line reporting

Compare the merge base and head using identical tools and exclusions. Start with the timing assembly. Report changed executable lines covered, changed executable lines total and newly missed branch outcomes. When a change has no executable lines, report "not applicable". Treat a missing expected report as an error.

For example, a change that exercises eight of eight new lines can still miss the false outcome of a new condition. List that condition and add a test for it before release.

## Review before adoption

Compare reports against escaped defects, especially in storage, playback restoration and sync. Record any measurement limitations and proposed fixes in the PR. Review the evidence before introducing additional merge requirements. This proposal grants no exceptions to the existing release check.
