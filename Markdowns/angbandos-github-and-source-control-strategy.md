# AngbandOS — GitHub and Source Control Strategy

**Status:** Established workflow and source-control reference  
**Repository:** [marcjohnston/AngbandOS](https://github.com/marcjohnston/AngbandOS)  
**Default branch:** `dev`  
**Last reviewed:** 2026-12-11

This document records the source-control workflow established for AngbandOS. It distinguishes confirmed project decisions from implementation details that have not yet been formally specified.

## 1. Repository

- The canonical source repository is `marcjohnston/AngbandOS`.
- The repository is public.
- The default branch is `dev`.
- The repository contains the ongoing AngbandOS refactor, which is nearly 4,000 commits into the refactor from Cthangband.
- GitHub is the authoritative shared history for source changes, branches, commits, and pull requests.

## 2. Long-lived branches

The established promotion path is:

`dev → qa → main`

| Branch | Role in the workflow |
|---|---|
| `dev` | Default development and integration branch. Completed development work is brought here first. |
| `qa` | Intermediate branch for quality assurance and validation before production promotion. |
| `main` | Production/stable branch. Changes reach this branch only through the established pull-request process. |

The branch names and promotion order are established. The descriptions above express their workflow roles; detailed deployment, release, and environment configuration is maintained separately if and when it is formally defined.

## 3. Pull-request policy

- Use pull requests to move changes through the established branch workflow.
- The expected promotion sequence is `dev` to `qa`, followed by `qa` to `main`.
- Do not bypass the pull-request process by directly changing `main`.
- The user is the sole approver of AngbandOS pull requests.
- ChatGPT or other contributors may prepare changes, inspect diffs, provide review feedback, and create or update pull requests, but must not approve a pull request on the user's behalf.
- A pull request is not authorization to merge it. The user's approval remains required.

## 4. Feature and working branches

Feature work may be performed on a separate working branch and then proposed for integration through a pull request.

Existing repository history demonstrates this pattern: branches have been created for focused changes and merged through pull requests targeting `dev` or, in earlier workflow history, `main`.

For current work, use the established `dev → qa → main` promotion path. Do not infer that an older pull request targeting `main` overrides the current policy.

Branch naming conventions beyond the existing descriptive branch names have not been formally standardized in this document.

## 5. Change and review expectations

- Keep changes focused on the intended work.
- Inspect the diff before proposing or approving integration.
- Preserve unrelated user changes; do not overwrite or discard work outside the requested scope.
- Describe what changed and identify relevant files in the pull request.
- Call out known limitations and any validation that has not been performed.
- Do not claim that a change builds, passes tests, or works at runtime unless that validation was actually performed.
- Build and runtime verification may require the user's development environment. When it has not been performed, state that clearly.

## 6. Responsibilities when ChatGPT assists

ChatGPT may assist with repository work within the permissions available, including:

- Inspecting repository files, branches, commits, and pull requests.
- Searching and analyzing source code.
- Preparing focused changes on an appropriate working branch.
- Creating or updating pull requests.
- Reviewing diffs and explaining potential impacts.
- Preparing documentation and other repository content.

ChatGPT must:

- Follow the `dev → qa → main` promotion path.
- Never approve a pull request on the user's behalf.
- Never treat its own review as the user's approval.
- Avoid direct changes to `main`.
- Preserve unrelated changes and existing project conventions.
- Distinguish verified test results from analysis or assumptions.
- Ask before taking an action that would bypass or materially alter the established workflow.

## 7. Commit history and traceability

Git commits and pull requests are the project record of source changes.

- Use commit messages that clearly describe the change.
- Keep commits and pull requests understandable and traceable to the work being performed.
- Use pull requests to make proposed changes reviewable before promotion.
- Do not rewrite shared branch history or force-push as a routine workflow.

No mandatory commit-message format, squash-versus-merge policy, or release-tagging convention has been formally specified here.

## 8. Policies not yet formally specified

The following details should not be treated as established AngbandOS policy unless the user explicitly decides them:

- Mandatory branch naming format.
- Required number or type of automated checks before merge.
- Exact build and test matrix for each promotion.
- Whether pull requests must be squash-merged, merge-committed, or rebased.
- Commit-message syntax.
- Branch deletion and retention rules after merging.
- Release numbering and Git tag conventions.
- GitHub branch-protection configuration and enforcement settings.
- Deployment automation associated with `qa` or `main`.

When one of these decisions becomes necessary, confirm the intended policy rather than inventing a convention.

## 9. Governing workflow summary

The current source-control strategy is:

1. Develop changes on `dev` or an appropriate working branch.
2. Use a pull request to integrate working-branch changes into `dev`.
3. Promote `dev` to `qa` through a pull request.
4. Validate the changes in the QA stage.
5. Promote `qa` to `main` through a pull request.
6. The user alone approves pull requests.
7. Do not bypass the pull-request process or directly change `main`.

This document records the workflow and decisions currently established for AngbandOS. Update it when the user explicitly changes or extends those decisions.
