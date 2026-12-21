# Wiki Article Versioning and Verification

Applies per article, including drafts, manually authored and AI-generated articles. Game Reference and Game Designer use two source commits. All other Wiki sections use the last substantive update date per article.

## Commit-based metadata: Game Reference and Game Designer

Store structured metadata independently of article prose and presentation, using WordPress custom fields for published and draft articles.

- `SourceCommitSha`: full Git commit SHA of the source revision that most recently caused a substantive article content change. Initialize to the source revision used for initial generation.
- `VerifiedCommitSha`: full Git commit SHA through which article accuracy has been successfully verified. This is the incremental verification checkpoint.
- `GeneratedDate`, `VerifiedDate`: generation and successful verification timestamps.
- `SourceFiles`, `SourceSymbols`: tracked source dependencies, including relevant configuration and indirect dependencies.
- Verification status: derived from the checkpoint and target revision; record incomplete verification separately.

Articles in these two sections carry the fields above. Unknown or unverified values are explicitly null, never fabricated.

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

Display `{last updated commit}.{last verified commit}` per article in these two sections. Store full SHAs; display may use unambiguous linked abbreviations. Leave an unknown checkpoint explicitly unavailable. Templates must support the correct section-specific model; historical research archives are not active articles.

Implementation and migration are separate from approval of this standard. Do not mark an article verified until verification actually succeeds.

## Date-based metadata: all other Wiki sections

Store the last substantive article update as a date independently of the original publication date. Show that date per article. A verification-only pass does not change the update date. Leave missing editorial dates unset; do not invent a stored date or apply commit badges to these sections.

When the shared article footer would otherwise say “Last updated: Not recorded,” display the current date and time at page load in the reader’s browser time zone. This presentation-only fallback does not set or change article metadata, a recorded update date, a source commit, or a verification checkpoint.
