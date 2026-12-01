---
name: update-docs
description: Bring ProjectBuilder's Markdown docs (README.md, CLAUDE.md, and docs/ if it exists) in step with the code. Finds statements that no longer match the repo (paths, commands, versions, conventions, agents, known traps) and fixes them with the smallest edit. Use after a feature, a setup change or a newly found pitfall, or when asked to document something.
---

# Update the docs

Runs in the main conversation so the user sees every edit. Edit **only `.md` files**: never
code, project, resource or config files, and no git commands that change state
(`add`, `commit`, `checkout`, `reset`, `stash`). The lead reviews the diff and commits.

## Sources of truth
The code wins over the docs. Verify every statement against the repo before keeping or writing it:
paths with Glob, names with Grep, versions in `global.json` / `Directory.Packages.props`,
agents in `.claude/agents/`, skills in `.claude/skills/`, commands by reading the project files
(do not run the app or long builds just to document them).

## Steps
1. List what changed: `git diff main...HEAD --stat` plus the uncommitted diff, or what the
   request names.
2. Find every doc statement those changes touch: grep README.md, CLAUDE.md and docs/ for the
   changed names, paths and commands.
3. Fix each wrong statement with the smallest edit that makes it true. Keep existing structure
   and headings unless they are wrong.
4. Run `bash eng/check-ascii.sh` (Git Bash). It checks tracked files only, so also grep new
   Markdown files for non-ASCII.
5. Report as below.

## Writing rules
- English and ASCII only, also in Markdown. No Turkish text in docs.
- Short, concrete sentences. Prefer a command or a path over a description of it.
- CLAUDE.md is read by agents on every turn: keep it compact (well under 200 lines), rules over
  prose, no duplication with README. README is for humans: what the app is, how to run it,
  how it is organised.
- "Known traps" entries follow the pattern: symptom -> cause -> fix, one or two lines.
- Do not invent features or plans. If something is unclear, list it as a question.

## Report format
- `Changed:` each file, with one line per change (what was wrong -> what it says now).
- `Checked, still correct:` a short list of the sections verified.
- `Open questions:` anything that could not be verified.
