# AI Image Editing

This repository includes a reusable GitHub Actions workflow for instruction-driven image edits.

## One-time setup

1. Create an OpenAI API key with access to GPT Image models.
2. In the GitHub repository, open **Settings → Secrets and variables → Actions**.
3. Add a repository secret named `OPENAI_API_KEY` containing the API key.
4. Confirm GitHub Actions is enabled and the workflow has permission to create pull requests.

The API key is used only by the workflow and is not written to the repository.

## Run an edit

1. Open **Actions → AI Image Edit → Run workflow**.
2. Select the source branch (normally `dev`).
3. Enter the repository-relative image path, for example `Markdowns/Wiki Mock.png`.
4. Describe the edit in the instruction field. Be explicit about what must change and what must remain unchanged.
5. Select the image model and run the workflow.

The workflow checks out the selected branch, retrieves the image directly from GitHub, sends it to the OpenAI Images API, and opens a pull request containing the edited image. It does not overwrite the source branch directly.

## Review and publish

Inspect the image in the pull request. Merge only after the edit is approved. The source image is unchanged until the pull request is merged.

The workflow rejects edits that change the image's canvas dimensions. Supported source formats are PNG, JPEG, and WebP.

## Important limitation

Instruction-driven image generation is not a pixel-preserving graphics editor. The prompt asks the model to make only the requested change, but the model may still alter details outside the target area. Always inspect the pull-request image before merging. For edits requiring guaranteed pixel-level preservation, use a separately supplied mask or a deterministic graphics operation.

## Wiki asset restriction

For Wiki work, all creation, editing and masters use lossless PNG; WebP is final publishing only. The generic generative workflow is not appropriate for surgical button assembly. Follow [Wiki button image generation](wiki-button-image-generation-standard.md) and [Wiki colors](wiki-color-standard.md).
