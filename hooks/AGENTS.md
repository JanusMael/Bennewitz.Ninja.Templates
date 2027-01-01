# AGENTS.md — `hooks/`

The family's commit hook, `pre-commit`, for a repository that is not on GitHub and so has no CI. This is the
original; such a repository keeps an identical copy in `.githooks/`, and `check --root` from here reports one that
is behind. This repository has CI and does not use it. What it does and how a repository adopts it is in
[the conventions](../docs/repository-conventions.md#a-repository-that-is-not-on-github).

| Rule | Why |
|---|---|
| POSIX `sh`, and only what macOS, Linux and Git for Windows all have | It runs under git's own `sh` on Windows, and under `dash` on Debian |
| **A check that did not run refuses the commit.** `checks.sh` counts as read only when its last line was reached, and a check only when this shell counted it | sh goes on after some errors, and an `exit 0` or a check in a pipe would pass for success. What bash and dash forgive differs |
| The export is the tree git is about to commit, `git write-tree`, checked out in the export itself | A copy of the index leaves files out, as `skip-worktree` ones, and is unreadable when `core.splitIndex` keeps it in two files. Checked out from the folder, its `.gitattributes` would decide |
| Its variables begin with `hook_` | `checks.sh` is read into the same shell, and a `work=` there once made the hook delete another folder |
| The export is made a repository of its own, and git's variables are cleared before any check runs | git names the repository being committed to in them. A check whose tests make a repository would commit into the real one |
| It leaves the exported folder before removing it | Windows removes no folder that a process stands in |
| It stays executable in git, mode `100755` | Linux and macOS skip a hook that is not, and a file edited on Windows shows nothing |
| What it refuses, it says in one sentence that ends with what happened to the commit | A session reads it in the middle of other work |

`tests/Templates.Tests/Hooks/` commits through it with git itself.
