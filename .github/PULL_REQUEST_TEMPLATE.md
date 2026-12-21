## What and why

<!-- One paragraph. Title must be a Conventional Commit: feat(scope): ..., fix: ..., chore: ... -->

## Release

- [ ] `package.json` version bumped per SemVer (feat = minor, fix = patch, breaking = major; 0.x: breaking = minor) or no release needed
- [ ] `CHANGELOG.md` has a `## [X.Y.Z] - YYYY-MM-DD` section for the new version
- [ ] Merging to `main` lets the release workflow tag `vX.Y.Z` (never tag by hand)

## Checks

- [ ] Compiles in the consuming game project (Unity batchmode)
- [ ] EditMode tests pass
- [ ] No game-specific rules or strings in the package
