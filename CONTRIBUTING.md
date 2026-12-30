# Contributing

**Project author: Ridas**

This repository is public. Write public documentation and release notes in English first. Keep links to Lithuanian versions up to date. Work starts only when Ridas asks for it. Development is suspended after 0.1.5: see [PROJECT_RESUME](PROJECT_RESUME.md).

1. Read [AGENTS](AGENTS.md). Its rules hold for people and for AI agents.
2. Check the open Issues and [KNOWN_ISSUES](docs/KNOWN_ISSUES.md). Do not repeat an investigation recorded in [docs/research](docs/research/README.md).
3. Run the baseline tests before a change and the same tests after it: [DEVELOPMENT](docs/DEVELOPMENT.md).
4. Report results with the labels PASS OFFLINE, PASS LIVE, PARTIAL, FAIL, NOT TESTED. Only a run in the game is LIVE.
5. Keep both editions working. Live Tuning and diagnostics never get into the Public Edition.
6. Run `python tools/check-repository.py` before a commit.

## Never commit

Game files, Unity package sources, third-party DLLs, packages (ZIP), personal settings, saves, raw logs, tokens, referral links or QR codes.

## Authorship and rights

The project author is always **Ridas**. Work is done with the help of AI coding assistants. They are tools, not authors, and a `Co-Authored-By` line in a commit only documents such help. `InferSSD` is a technical identifier of the package, not an author.

There is no open-source license. All rights stay with the author. Access to this repository gives no right to copy, change or distribute its content. FortressCraft Phoenix, Unity and other names belong to their owners. No file of theirs is included.
