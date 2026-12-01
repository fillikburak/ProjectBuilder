## What and why
<!-- What this PR changes and why. Link the issue if there is one. -->

## How to check it
<!-- Steps or commands the reviewer can use to see the change working. -->

## Lead review
<!-- Filled in by the lead before the PR is opened. Every box must be ticked or explained. -->
- [ ] `dotnet build -c Release -warnaserror`: 0 warnings
- [ ] `dotnet test`: green, test count: <!-- n -->
- [ ] `bash eng/check-ascii.sh`: OK
- [ ] `reviewer`: <!-- overall verdict -->
  - Code: <!-- verdict -->
  - Security: <!-- risk, or "not applicable: <reason>" -->
  - Localization: <!-- status, or "not applicable: <reason>" -->
- [ ] Docs updated (`update-docs` skill), or not needed

Findings fixed / rejected / deferred:
<!-- One line each, with the reason for rejected or deferred ones. -->

## Owner approval
Merged by the owner after review. The lead never merges.
