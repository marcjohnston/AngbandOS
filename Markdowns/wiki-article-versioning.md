# Wiki Article Versioning and Verification

Applies per article, including drafts, manually authored and AI-generated articles. Game Reference and Game Designer use two source commits. All other Wiki sections use native WordPress publication and modification dates.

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

Approved 2026-12-21. WordPress native publication and modification timestamps are authoritative; no separate substantive-update date or manual date maintenance is required. Display published articles on desktop as `Published December 16, 2026 - Updated December 21, 2026` (full English month, unpadded day and four-digit year), and on mobile as `Published 12/16/2026 - Updated 12/21/2026` (MM/DD/YYYY, zero-padded month and day). Use actual dates in the reader's local browser time zone. Use the existing 700px mobile breakpoint and refresh the format when the viewport crosses it. Display dates only, not times or time-zone labels.

For drafts, omit Published; display Updated only if native modification metadata is available. A draft with no displayed date is acceptable. Do not infer publication status from the presence of a date. Do not fabricate dates, substitute the current time, or fall back to hardcoded editorial dates. Do not require a custom plugin solely to obtain draft dates.

Render dates through the shared Wiki Article Metadata template part, not article content. Preserve the separate commit-based model above.
