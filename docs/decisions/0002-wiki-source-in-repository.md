# 0002. Wiki Source in Repository

- Status: Accepted
- Date: 2026-11-28

## Context

Library usage is documented in the GitHub wiki, which is a separate Git repository that is easy to edit out of sync with the code. The guidelines do not include a folder for public user documentation.

## Decision

Keep the wiki pages in `docs/wiki/` and deploy them with the [Wiki Documentation workflow](../../.github/workflows/wiki.yml), which runs on pushes to `main` that touch `docs/wiki/` and overwrites the GitHub wiki. Editing the wiki directly on GitHub was the alternative.

## Consequences

- Wiki changes go through the same commits and reviews as code changes.
- Edits made on GitHub are lost on the next deployment.
