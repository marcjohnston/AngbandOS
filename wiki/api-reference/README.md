# AngbandOS API Reference source prototype

WordPress Wiki QA is the canonical reader presentation. This folder contains one input JSON prototype and a DocFX **metadata-only** scaffold, not a second website. Nothing is deployed.

## Verify or regenerate

1. Use an isolated checkout of source revision `c6924e3a2821fca2b2cac20170fc05bda714a844`. Copy these files into `wiki/api-reference/` in that checkout; do not mix editable docs with a modified engine source tree.
2. Run `bash wiki/api-reference/generate-metadata.sh` from the checkout. Generation uses DocFX 2.82.0 (.NET 10 tool); restore the target frameworks declared by the projects. The public framework projects currently target .NET 6. The script uses the recorded revision, checks starter signatures, and emits YAML in `wiki/api-reference/api/`; no WordPress changes.
3. Treat the generated model as structural evidence. Review source linked to the exact revision for behavioral descriptions, particularly XML comments whose type, return or parameter metadata can be stale. No hand-written summaries should disappear during regeneration. QA import is a separate reviewed step driven by stable type/member UID, not permalink guesses; don't create one WP page per overload.
4. First-pass scope is the engine and host, expression language, and designer contract projects. The YAML filter is an explicit starter allowlist. Keep GamePacks, app front ends, storage adapters, tests and schema scaffolding out of this first view. Record the checked revision with each future QA import. Avoid treating an accessible member as a compatibility promise.
5. Ignore `.docfx/` and `api/` outputs in the checkout. Never commit generated build output or production deployment artifacts.

[DocFX config](https://dotnet.github.io/docfx/reference/docfx-json-reference.html) · [API extraction](https://dotnet.github.io/docfx/docs/dotnet-api-docs.html) · [Pinned DocFX tool](https://www.nuget.org/packages/docfx/2.82.0)


## Verification status

The six starter types and 40 explicit member signatures were checked against pinned C# source. Full DocFX metadata generation did not run: the available execution environment has .NET 6, while this tool version needs .NET 10. The Wiki QA pages were authored from the pinned structural records and implementation evidence, not presented as a successful DocFX build.
