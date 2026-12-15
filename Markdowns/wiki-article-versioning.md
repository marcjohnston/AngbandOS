# Wiki Article Versioning and Verification

Approved 2026-12-14. Applies to every AngbandOS Wiki article, including drafts, manually authored articles and AI-generated articles.

## Required article metadata

Store structured metadata independently of article prose and presentation, using WordPress custom fields for published and draft articles.

- `SourceCommitSha`: full Git commit SHA of the source revision that most recently caused a substantive article content change. Initialize to the source revision used for initial generation.
- `VerifiedCommitSha`: full Git commit SHA through which article accuracy has been successfully verified. This is the incremental verification checkpoint.
- `GeneratedDate`, `VerifiedDate`: generation and successful verification timestamps.
- `SourceFiles`, `SourceSymbols`: tracked source dependencies, including relevant configuration and indirect dependencies.
- Verification status: derived from the checkpoint and target revision; record incomplete verification separately.

Every article must carry these fields. Unknown or unverified values must be explicitly null, never fabricated. Non-code articles must also carry the fields and document their applicable dependencies.

## Incremental verification

Compare VerifiedCommitSha with the selected target source revision. If equal, no repeat scan is needed. Otherwise, inspect changes since the checkpoint, including new files, indirect dependencies, renamed or deleted symbols and configuration changes that may affect the article. Dependency lists are aids, not an exclusive filter.

When a source change requires substantive article changes, update the article and SourceCommitSha to the causal source revision. When multiple commits jointly cause the change, use the latest causal commit and record the others in the verification record. Advance VerifiedCommitSha to the successfully verified target even if no content changes were needed. Editorial corrections and illustration changes do not advance SourceCommitSha.

Do not advance either checkpoint after failed or incomplete verification. Commit article content and its associated metadata consistently. If the checkpoint is missing, unavailable or not an ancestor of the target, perform full verification before establishing a new checkpoint.

## Status

- Current: verified checkpoint equals target revision.
- Pending verification: target has unreviewed subsequent changes; this does not itself mean the article is inaccurate.
- Unverified: no valid verified checkpoint.
- Requires full verification: ancestry or checkpoint validity is broken.

## Publication and presentation

Track development verification separately from production verification when revisions differ. Production articles must describe the deployed game, not unreleased development behavior. Promotion remains manual. Do not advance production verification merely because development was verified.

Full SHAs are authoritative; any displayed SHA may be abbreviated and linked to GitHub. Visible footer presentation remains to be finalized. Article templates and authoring workflows must support the required metadata for every article, including existing replacement drafts. Historical research archives are not active articles and remain unchanged.

Implementation and migration are separate from approval of this standard. Do not mark an article verified until verification actually succeeds.
