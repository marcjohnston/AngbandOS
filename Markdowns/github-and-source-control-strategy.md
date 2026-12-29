# AngbandOS — GitHub and Source Control Strategy

**Status:** Established workflow and source-control reference  
**Repository:** [marcjohnston/AngbandOS](https://github.com/marcjohnston/AngbandOS)  
**Assistant working branch:** `dev`  
**Last reviewed:** 2026-12-12

This document records the source-control workflow established for AngbandOS. It distinguishes the branch used for active development from the user's separate, manual promotion process.

## 1. Repository

- The canonical source repository is `marcjohnston/AngbandOS`.
- The repository is public.
- `dev` is the only branch ChatGPT and the assistant-assisted workflow may use.
- GitHub is the authoritative shared history for source changes, branches, commits, and pull requests.
- The user maintains the local development environment and may have local commits that must be pushed before assistant changes can safely be applied.

## 2. Branch responsibilities

The project has long-lived branches named `dev`, `qa`, and `main`, but they do not all fall within the assistant's working scope.

| Branch | Responsibility |
|---|---|
| `dev` | The only branch ChatGPT may inspect for active work, modify, commit to, and use as the basis for subsequent changes. The user and assistant collaborate against this branch. |
| `qa` | A downstream validation branch. Promotion from `dev` to `qa` is a manual process performed by the user. ChatGPT must not create a pull request to `qa`, modify `qa`, or otherwise perform this promotion. |
| `main` | A downstream stable/production branch outside the assistant's working scope. ChatGPT must not modify `main` or initiate promotion to it. |

## 3. Mandatory assistant workflow

- Perform all assistant-led source changes directly on the existing `dev` branch.
- Do not create or switch to feature, task, fix, or other working branches.
- Before committing, inspect the current remote `dev` tip and ensure the work is based on the latest pushed state.
- The user may have local commits that are not yet pushed. If the remote branch appears behind the user's local work, stop and ask the user to push before proceeding; never overwrite or work around unpushed user commits.
- Preserve unrelated user changes and existing project conventions.
- Commit completed assistant changes to `dev` with a descriptive commit message.
- Do not force-push, rewrite shared history, reset the branch, or discard commits.
- If the branch advances while work is being prepared, reconcile against the new `dev` history before writing. Do not assume an earlier branch tip is still current.

## 4. Promotion is user-controlled

The assistant's work ends on `dev`.

- The user manually promotes `dev` to `qa`.
- ChatGPT must never create a pull request from `dev` to `qa`.
- ChatGPT must never merge, update, or otherwise modify `qa`.
- ChatGPT must never promote `qa` to `main`, create a pull request for that promotion, or modify `main`.
- Do not initiate any downstream promotion unless the user explicitly changes this policy.
- A request to implement or commit code is not authorization to promote it.

The user owns all decisions and actions after changes have been committed to `dev`, including QA promotion, validation, and any later production promotion.

## 5. Pull-request policy

ChatGPT must not create pull requests for the assistant's normal development workflow. In particular, a `dev`-to-`qa` pull request is incorrect and must not be created.

If the user explicitly asks for help reviewing an existing pull request, ChatGPT may inspect it and provide analysis. This does not authorize ChatGPT to approve or merge it, or to modify the target branch.

The user is the sole approver of AngbandOS pull requests. ChatGPT must never approve a pull request on the user's behalf or treat its own review as user approval.

## 6. Change and verification expectations

- Keep changes focused on the requested work.
- Inspect the diff before committing.
- Preserve unrelated user changes; do not overwrite or discard work outside the requested scope.
- Describe what changed and identify relevant files when reporting completion.
- Call out known limitations and any validation that has not been performed.
- Do not claim that a change builds, passes tests, or works at runtime unless that validation was actually performed.
- Build and runtime verification may require the user's development environment. When it has not been performed, state that clearly.

## 7. Commit history and traceability

Git commits on `dev` are the assistant-assisted source-change record.

- Use commit messages that clearly describe the change.
- Keep commits understandable and traceable to the requested work.
- Do not rewrite shared branch history or force-push.
- Do not amend or replace existing user commits unless the user explicitly requests it.

## 8. Policies not specified here

The following downstream details remain under the user's control and are not instructions for ChatGPT to implement:

- The exact manual procedure for promoting `dev` to `qa`.
- QA validation and deployment procedures.
- The procedure for promoting `qa` to `main`.
- Required automated checks, merge strategy, release numbering, and Git tag conventions.
- Branch-protection configuration and enforcement settings.

Do not invent or perform these procedures. Ask the user if a decision is needed.

## 9. Governing workflow summary

1. Work only on the existing `dev` branch.
2. Check that the remote `dev` branch includes the user's latest pushed commits before making changes.
3. Implement and verify the requested work without creating another working branch.
4. Commit the work to `dev`.
5. Stop. The user manually handles promotion from `dev` to `qa` and all subsequent downstream steps.

This document records the current AngbandOS source-control policy. The assistant must follow it unless the user explicitly changes it.

## ChatGPT image production

Use ChatGPT for image generation and editing. For Wiki image binaries, follow the [Asset Namespace Standard](wiki-asset-namespace-standard.md#wordpress-installation-and-image-preservation) for storage and installation; GitHub remains the standards and source-code authority. Use the [standards index](angbandos-master-standards-index.md) to retrieve and validate all applicable standards before installation. Do not use the legacy AI Image Edit GitHub Actions workflow for new image work. QA promotion remains user-controlled. A historical workflow file or repository secret is not an active instruction.
