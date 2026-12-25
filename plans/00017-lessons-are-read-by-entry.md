# 00017 — Lessons are read by entry, not whole

> Status: **approved 2026-12-24**. Supersedes nothing.

On 2026-12-17 the maintainer asked for a strategy for the family's gotchas, lessons and traps
documents, which "are all starting to get very large", so that "the monolithic isn't always loaded in
context", for "these types of documents across all the repos in the family". They suggested "perhaps
sub-documents that group items together in a logical way and can be referenced by the top level
document".

Most of these lists already hold a short index of themselves: the first line of every entry. So an agent no
longer reads a list whole. It lists those lines, then opens the entries it needs. The two largest lists,
the Avalonia gotchas and the harness traps, are divided into a short root and files; the others stay as
they are. Lessons leave the files that every session loads. A skill files each new lesson, splits a file
that has outgrown itself, and redraws a chart of what each list costs to read. Points marked *(chosen)* are
the maintainer's decisions of 2026-12-24.

## What was measured

All of it on 2026-12-24. A KB is 1,000 bytes, and about 400 tokens of these lists, measured over 215 reads
by the model most sessions use.

**What one lookup costs.** Three fresh agents for each way, on a smaller model, looked up the same three
Avalonia problems. All nine found the right entry.

| Way | Read | Average |
|---|---:|---:|
| The whole list: its headings, then entries by their line numbers | 23 to 24 KB | 24 KB |
| An index and 29 files, each file read whole | 21 to 36 KB | 27 KB |
| A root of 29 rows and the same files: one file's headings, then entries by their line numbers | 9 to 14 KB | 12 KB |

Two more agents wrote a PowerShell function whose obvious code walks into a known trap, told to list the
traps first. Both opened that trap and avoided it, for 13 to 14 KB. Those two alone read a list before a
change rather than after a problem, and all eleven had the instruction in their task, so *How it is tested*
covers both.

**What listing costs,** for each list:

| List | Whole | Its first lines |
|---|---:|---:|
| Avalonia gotchas, 143 entries | 279 KB | 15 KB |
| Harness traps, 226 blocks without headings | 190 KB | 36 KB |
| PowerShell traps, 86 entries | 50 KB | 10 KB |
| Exception resilience, 36 entries | 38 KB | 3 KB |
| Mermaid lessons, 47 entries | 26 KB | 6 KB |

**What sessions carry,** counted in the transcripts on two machines, over the requests made since
2026-11-01. A context is a session or one of its subagents. *Carried* is what a read brought in, times the
requests that followed it before the context was compacted. For a file every session loads, it is its size at
the time, in every request. The last column estimates the same requests at the sizes this plan leaves.

| Document | How it is read | Carried | With this plan |
|---|---|---:|---:|
| The global `CLAUDE.md`, 25 KB | In nearly all of 144,000 requests, whatever the project. Rules, the maintainer's own | 3.4 GB | 3.4 GB |
| DiffView's `AGENTS.md`, 188 KB | In all of 7,800 requests. It was 131 KB on 2026-11-01 | 1.2 GB | 0.8 GB |
| QuailTail's `CLAUDE.md`, 98 KB | In all of 10,100 requests | 1.0 GB | 0.4 GB |
| Inspections' `AGENTS.md`, 160 KB | In all of 4,900 requests. Rules, not lessons | 0.7 GB | 0.7 GB |
| AppKit's `AGENTS.md`, 54 KB | In all of 14,700 requests. Rules, not lessons | 0.5 GB | 0.5 GB |
| The folders' own `AGENTS.md` files | Once a session opens a file there. AppKit's `src/`, 81 KB, was in a quarter of its requests, and DiffView's in half of its own. Counted on one machine | 0.5 GB | 0.5 GB |
| PowerShell traps | Whole, as the global `CLAUDE.md` says, by 124 of the 189 contexts that opened them | 0.4 GB | 0.2 GB |
| Harness traps | In part, about 8 KB. The handoff says to read them whole, and 4 of 116 contexts did. One context outside GraphVizDotNet opened them | 0.1 GB | 0.1 GB |
| All the other lists | | 0.1 GB | 0.1 GB |

- **The files every session loads weigh ten times as much as all the lists together.** Most of that is rules.
  The plan takes about 15% off the total, most of it from DiffView's and QuailTail's files. Two things
  give a little back. Every session loads the two new skills' descriptions, about 1 KB, which comes to at most
  0.15 GB. And the lists will carry more as more sessions open them, which is the aim: a visit brings in about
  12 KB, and comes to about half a megabyte over the rest of its session.
- **A list is not opened where nothing leads to it.** Of nine subagents that edited XAML, none opened the
  gotchas. The Avalonia template says to read both documents first, which is 331 KB. AppKit's and DiffView's
  files say only where to send a new lesson.
- **About 18 lessons arrive a week.** The five lists above gained about 145 in eight weeks.

## Decisions

| # | Decision | Why |
|---|---|---|
| 1 | **No agent is told to read a list of lessons whole** *(chosen)*. Each instruction becomes: list its entries, then read, by their line numbers, the ones that bear on the work. It gives the search to use, such as `^### ` | The listing cannot go stale, and needs no tool to keep it |
| 2 | **An entry's first line stands alone.** It says the symptom, or what to do, in words its reader would search for. An entry that passes about 4 KB is usually two | It is all the listing shows. Nine in ten gotchas are under 4 KB today |
| 3 | **An entry keeps its name.** A number is never reused, a heading that is cited keeps its words, and a cited entry that moves to another list leaves a line saying where to. A list that is divided keeps its path, which becomes its root's | About 320 lines across at least ten repositories cite these lists, most by number or heading. Inspections and bb-skills hold to this already |
| 4 | **The Avalonia gotchas and the harness traps are divided** *(chosen)*, each into a root and files. The root is a table that says when to open each file, and holds no entry. Once another list's first lines pass 15 KB, as PowerShell's will around April 2027, the maintainer is asked about dividing it too | In the trial this form halved the reading. A shorter list does better whole: an agent about to write a script should see every trap's first line |
| 5 | **A file of a divided list opens with one line that links to its root** *(chosen)*, and holds no rules of its own | One copy of the rules. The session that adds a lesson nearly always owns the list, and comes through its root: it made 78 of the 81 edits traced since 2026-11-01 |
| 6 | **A skill files lessons, splits files and draws the charts** *(chosen)*: `lessons`, in bb-skills, named at the root of every list, as *The `lessons` skill* sets out | A file becomes due for a split when a lesson is added, so what adds it is what notices. Claude Code drops the descriptions of the least used skills first, so a root names this one |
| 7 | **A generated chart shows what each list costs to read** *(chosen)*. Each repository's README shows the lists it holds, the tokens each adds when loaded, and a table of a divided list's files. The `lessons` skill's README also shows the family's tree, without numbers. No root and no `AGENTS.md` holds or names a chart | A repository's own chart changes in the same commit as the lesson. A chart that sessions load would add to the cost it shows |
| 8 | **Application work opens its lists.** The app templates, and each repository that step 5 names, say so in the `AGENTS.md` of the folder the work is in, or in the root file where that folder has none, with a link to each document. For views: "Before changing a view or a binding, list the gotchas' entries: search the file for `^### `, or, where it is a table of files, search the files it names for what you are changing. Then read the entries that bear on the change." For any application code: "Before changing code that handles events, timers, tasks, files or Rx, list the resilience list's entries (`^### `), then read the ones that bear on it." For tests: "Before changing a test that drives the UI, list the guide's sections (`^## `), then read the ones that bear on it." Each adds: "With no checkout of Inspections at hand, fetch each file to a temporary folder first." | A folder's file arrives with the first file a session opens there, and costs a quarter to half of what a root file does. Today the template's sentence asks for 331 KB, and AppKit's and DiffView's files ask for no reading at all. Nothing leads to the resilience list but the CodeQuality rules, and most of its entries have none. One machine has no checkout of Inspections |
| 9 | **Lessons leave the files every session loads** *(chosen)*: QuailTail's `CLAUDE.md` and DiffView's `AGENTS.md`. A shared lesson goes to its topic's owner, and one that only that repository can use to a lessons document of its own. A line stays for each that the session needs to know of | Such a file is paid for in every request, whatever the work is. ClaudeForge's `AGENTS.md` holds lessons too, but its `CLAUDE.md` only links to it, and its sessions already read it in pieces |
| 10 | **DiffView's rules move to the folders they are about** *(chosen)*, in the same plan as its lessons: each to that folder's `AGENTS.md`, which a session loads once it opens a file there. There and in QuailTail, a ⛔ rule stays in the root file unless the maintainer agrees to its leaving | The conventions say so already. Replayed over 7,675 of its requests, DiffView's rules would come to about 100 KB a request, against 188 today and 155 with only its lessons out |
| 11 | **`repo-conventions check` holds the size of the instruction files** *(chosen)*. It fails when a root `CLAUDE.md` and what it imports pass 40 KB together, unless `.github/repository.json` records a larger size and the reason. Then it fails past that size. Each folder's files are held the same way *(chosen)*. DiffView, Inspections and AppKit record the sizes they have when they take the check. From then on only the maintainer records or raises one *(chosen)*: a change that would pass the limit moves as much out, to a narrower folder's `AGENTS.md` or to its list, names each rule it moved, and leaves ⛔ rules where they are. A change that shrinks a file lowers its record with it, and the check notes a record more than a tenth too high. QuailTail does not carry the check, so its own plan sets its limit | Three of the six repositories that carry the check would record sizes today: DiffView 188 KB, Inspections 160, and AppKit 54 for its root, 81 for `src/` and 43 for `tests/`. The three root files each grow by 5 to 7 KB a week, and 106 of the 109 commits to them since 2026-11-01 made them bigger. AppKit's `src/` file went from 42 to 81 KB in 16 days. Claude Code's own warning about such a file starts at 40,000 characters |
| 12 | **The harness traps become one family list, divided by what misbehaved** *(chosen)*: a skill of its own in bb-skills, `harness-traps`, as *The harness traps* sets out. GraphVizDotNet keeps the traps of its own tools | The maintainer: "It should be one family somewhere; the harness traps will keep coming in from sessions as we learn" |
| 13 | **A new lesson goes to the narrowest list that covers it, through Templates** *(chosen)*. A session files into its own lists itself, and sends anything else that another repository could use to Templates' session, as DiffView's does already. That session passes each lesson on to its list's owner. Where a check can hold a lesson, the check is written too, and the entry names it | One route for every repository, and one place that sees duplicates and keeps a lesson whose list is not ready. A check catches a mistake that nobody looked up |
| 14 | **Each repository's part is its own session's change.** Inspections, QuailTail, DiffView and GraphVizDotNet each get one plan for it, and bb-skills two: one for step 2, and one for step 8, which waits for step 7. Step 3 needs none, since the maintainer approves its text | Those five decide what moves or how it is written. The rest is the wording of a few sentences |
| 15 | **A plain .NET trap in an application's own code goes to Inspections' `exception-resilience.md`** *(chosen)*, whose scope widens from exceptions to whatever C# or a .NET library does there unexpectedly. The harness traps' `dotnet.md` keeps to the tools | Such traps have no list today, and that one already holds several with no exception in them. Its session writes the CodeQuality rules, so a trap the compiler can see is caught in every build that uses the package |

### The `lessons` skill

Its `description` sends to it a session that has learned something another could use, that is sent such a
lesson, or that finds a lessons file due for a split. Its `SKILL.md` keeps within bb-skills' 60 lines.

1. **Find the list,** by the tree below: from *A new lesson*, follow the first arrow from the top whose words
   are true, and go on until none is.
2. **Send it on when the list is another repository's:** a message to Templates' session with the versions and
   the measurement. When it can't be reached, an issue in its repository, or, from a repository that isn't
   public, a line in its own work state until it can. Templates' session looks for the lesson in the list,
   then passes it to the owner's session, or keeps it in its private notes until that session runs and the
   list is ready.
3. **Look for the lesson there,** by listing the entries. One that is there already is corrected where the new
   case shows it wrong or incomplete.
4. **Write the entry:** a first line that stands alone, where it bites, its number or heading, and its check
   where the list keeps checks. A symptom that its file's row in the root doesn't name yet is added there.
5. **Measure.** The skill's script prints each topic's lessons and size, and what is due.
6. **Split what is due,** then redraw the repository's chart.

```mermaid
---
config:
  themeCSS: ".edgeLabel rect { opacity: 1 !important; fill: #ffffff !important; }"
---
flowchart LR
  new["A new lesson"]
  own["The repository's own list"]
  av["Avalonia gotchas"]
  er["Exception resilience"]
  mm["Mermaid lessons"]
  an["Annotation method"]
  ht["Harness traps"]
  ps["PowerShell traps"]
  ui["Drivable-UI guide"]
  new -->|"only this repository<br/>can use it"| own
  new -->|"only Avalonia<br/>does it"| av
  new -->|"C# or a .NET library<br/>does it in an app's code"| er
  new -->|"a Mermaid chart<br/>draws wrong"| mm
  new -->|"annotating<br/>a binary"| an
  new -->|"anything else met<br/>while working"| ht
  ht -->|"only PowerShell<br/>does it"| ps
  ht -->|"a desktop UI is<br/>driven or checked"| ui
```

**When a file is due.** Three lessons that share a subject and have no topic heading get one. In a divided
list, a topic that reaches 8 lessons or 8 KB, and is not the whole file, moves to a file of its own: at once,
in the next commit, moving text only, with numbers and headings unchanged. The new file gets its row in the
root, with the symptoms and work that should open it, and its line linking back. An undivided list keeps its
topics together, whatever their size, until decision 4 says to divide it.

**What the script proves.** After a split, every line of the old file stands in the new ones, every file has
its row, and every link resolves. The chart's check fails when a list or file is missing from it, or a number
has moved by more than a tenth. It counts tokens as bytes over 2.5, the measured rate. The script runs where
the skill is installed and not in CI, since bb-skills is not on GitHub.

### The harness traps

The `harness-traps` skill's `description` sends to it any session that writes a harness or a check, splits a
run into parallel jobs, crosses into a VM, a container or WSL, or meets a run that hangs or passes when it
should not. Only running a test suite isn't on it, since nearly every session does. Its `SKILL.md` is the
root: this table, and where the other lists are. Each trap is a `### ` entry with an id that never changes,
`HT-n`, since today's have neither a heading nor a number.

| File | Open it when | Today |
|---|---|---:|
| `sharing.md` | two programs or sessions want the same thing at once: a file in use, a cache or folder both write, a port, all the memory | 13 |
| `speed.md` | a run is slow, or you are about to split it into parallel jobs | 17 |
| `machines.md` | the work runs in or reaches into another system, or a result differs there: WSL, a VM, a container, Windows Sandbox, a remote machine, a CI runner | 3 |
| `processes.md` | you start, wait for, stop or trace a process, or one outlives what started it | 6 |
| `shells.md` | a command line misbehaves in any shell but PowerShell, such as bash, zsh or Windows' `cmd`, or Python does as an interpreter | 11 |
| `proving.md` | you write or trust a check: a red run, a mutation, a control, a count, a pass that proves nothing | 31 |
| `dotnet.md` | `dotnet`, MSBuild, NuGet, the compiler or a test runner does or prints something unexpected | 17 |
| `git.md` | git, a worktree or a checkout does something unexpected | 11 |
| `files.md` | a file's name, encoding, line endings, timestamp or length does, whatever wrote it | 6 |
| `claude-code.md` | the agent's own tools refuse, cut short or mislead: Bash, Grep, Edit, subagents, transcripts | 20 |

The last column is a first cut from each trap's opening words, `shells.md`'s with the one line for `python -`
that the end of this section describes. One trap more, on C#'s static fields, goes to the resilience list.
`speed.md` holds `SLOW-CHECKS.md`'s two lessons and the fifteen of `VERIFICATION-SPEED-LESSONS.md`. A trap
goes to the file for what misbehaved. When more than one fits, it goes by what someone meeting it would see
first, and each of the others names it in one line. A framework with no list of its own gets a file here. On
2026-12-24 two agents, given only the index, agreed on all 24 traps they were asked to file.

**Where a trap bites** stands in its first line: on any platform, only on those named, or seen on one and
tried on no other. Most come from one Windows machine, so without the third a session on Linux or macOS
cannot tell what does not apply to it from what nobody has checked. Where platforms differ only in the
detail, it stays one trap, with a line for each.

**What leaves GraphVizDotNet is rewritten to stand alone** *(chosen)*. By the first cut, 118 of its 226
blocks would bite in any repository, and 110 of those speak in its shorthand: its session numbers, register
rows, locked decisions and tools. Its own session gives each a first line and a fix that need none of that,
as bb-skills did for traps 81 and 82. The case history stays there, named by commit, and so does each new
sighting, by the trap's id. The traps of its own tools stay too, as entries with headings. The tally of slips
and the list of its tools, 50 of the 190 KB, are neither, and leave the file first.

Where a trap repeats the global `CLAUDE.md`, as `py -` and Git Bash's argument rewriting do, that file stays
the one full copy, and the entry is one line naming its section.

### Text that needs its own approval

Approving this plan approves none of it. Each goes to the maintainer as a `.proposed` file, and is written
only once its exact text is approved.

| Text | What it would say |
|---|---|
| Global `CLAUDE.md` | "Before writing or changing a PowerShell script, or a PowerShell command of more than a few lines, list the traps once a session: search `~/.claude/skills/scripts/POWERSHELL-TRAPS.md` for `^[0-9]+[.] `. Then read, by their line numbers, the ones that bear on the code." Its next paragraph, on where a new trap goes, gains "through Templates' session" |
| The `scripts` and `mermaid-charts` skills | The same rule in place of "read it", and the same route for a new trap or lesson |
| The `lessons` and `harness-traps` skills | All of each |
| QuailTail's `CLAUDE.md` | Its session proposes the new text first, as that repository asks |

Entries need it too *(chosen)*, once their list is in an installed skill: the maintainer approves every word
and installs it on each machine, as for about five PowerShell and Mermaid entries a week today. The harness
traps add about four a week, which makes 6 to 7 KB in all, after some 110 KB when they first move. They come
in batches, the first of them file by file. Until one is installed it stays in the lessons document of the
repository that met it, or in Templates' notes where there is none.

Besides these, the plan asks the maintainer to approve the six plans of decision 14, and to install three
times on each machine, after steps 2, 3 and 8.

### Dismissed

- **An index and files for every list,** this plan's first draft. In the trial its form read the most, and it
  asked the maintainer for about half as many approvals again.
- **A pilot split of `exception-resilience.md`,** chosen for that draft. Its list is 3 KB, so dividing it
  would gain nothing. The gotchas are divided first instead, and tested the same way.
- **The splitting rules in every file,** also from that draft: ten copies at first and more with every split,
  held equal by a test, for the one session that adds lessons.
- **A skill that only splits.** It would run a few times a year, and nothing would notice that a split is due.
- **Each session writing to a list's owner itself,** as most do today. It saves a message, but DiffView sends
  everything to Templates, so each list would have two routes in.
- **One chart of the whole family, with its numbers.** Three of the lists live in Inspections, so it would
  fall behind whenever a lesson is filed there.
- **Plain .NET traps in a list of their own, or in the harness traps.** The first would split Rx, files and
  saved data between two lists. A session writing application code doesn't open the second.
- **Claude Code's rules for matching files,** in `.claude/rules/`. They load at the same moment as a folder's
  `AGENTS.md`, and no other tool reads them.
- **An id for every entry.** Numbers and headings serve already.
- **Leaving the instructions alone, since agents search anyway.** Where one says "read it", two in three
  read the PowerShell list whole.
- **One lessons repository, or the global `CLAUDE.md`, as the home of everything.** The first is another
  owner for knowledge that has owners; the second is loaded into every session.

## Scope

**In:** the lists above; the drivable-UI guide, a method that is read by section; `SLOW-CHECKS.md` and
`VERIFICATION-SPEED-LESSONS.md`; QuailTail's and DiffView's start files; the `lessons` skill and its charts;
the conventions and the size rule. The family's other repositories hold no list of lessons by name, and no
start file over 40 KB, by a scan of 2026-12-24.

**Out:**

- **Changing what a lesson says,** but for the harness traps rewritten to leave GraphVizDotNet. A
  correction goes to its owner in the usual way.
- **ClaudeForge's `AGENTS.md` and `TRIMMING.md`.** No session loads either at its start. The first is read
  about 1.5 KB at a time and has carried 0.02 GB, the second less. Step 1 sends on the lessons in them that
  others can use.
- **The annotation method,** 65 KB. Its agents follow the whole of it, and it has carried 0.04 GB.
- **Inspections' and AppKit's rules.** The size check keeps their files from growing.
- **The global `CLAUDE.md`** *(chosen)*, but for the sentence above. All but about 1 KB of it is rules, the
  maintainer's own. A later session goes through them with the maintainer, to see what could load only when
  it is needed.
- **A repository outside the family** *(chosen)* whose `CLAUDE.md` is 532 KB. It gets a plan and a session of
  its own.
- **Old copies on the maintainer's machines,** which step 9 lists for them.

## Steps

| # | Step | Owner | Shown to work by |
|---|---|---|---|
| 1 | **The rule and the size check.** "Shared lessons" in `docs/repository-conventions.md` gains decisions 1 to 5, 13 and 15, and a row for every list, with its search. `check` gets decision 11, which reaches the six repositories that carry it when each next copies the script. The lessons that sessions have sent here since 2026-12-24, and that stand in no list, go to their owners. The harness ones wait for step 8. Each request for a plan carries what this one was made with: the counting scripts to bb-skills, the trial's 29 files to Inspections, the first cut of the harness traps to GraphVizDotNet | Templates | Tests over fixtures, each broken one failing for its own reason; `check --repo` over the six, which asks three of them for recorded sizes |
| 2 | **The `lessons` skill,** with its script, its charts, the family's tree, and the scripts that counted what sessions read, for step 9 | bb-skills, under its first plan | The script failing on a lost line, a file without a row, a dead link and a stale chart; the filing test; the installed copy compared with the repository's |
| 3 | **The reading instructions in bb-skills, and in the global `CLAUDE.md` of each machine,** with the traps' first lines that break off before their point reworded | bb-skills | The lookup test for each list, the prevention test for PowerShell's; the installed copies compared, on each machine where the maintainer has installed them |
| 4 | **The gotchas are divided,** by the skill, starting from the trial's 29 files. The 15 links to its entries are mended, and the root keeps an anchor for each of the nine headings that other pages link to, since one of those pages is a published README. Its opening sends new lessons to Templates. The `drivable-ui` skill names the sections of the guide that a first harness needs, and `exception-resilience.md` states its wider scope | XamlQuality, in Inspections, under its own plan | The script's proof that no line was lost; the lookup test; every link resolving |
| 5 | **The sentences in each `AGENTS.md`:** decision 8's in the four app templates, AppKit, DiffView, ClaudeForge, AgentForge, QuailTail and GraphVizDotNet, each for the work it has, and decision 13's in every template and repository. The templates come first, then each repository at its next change. Decisions 6 and 7 go into the conventions once step 2 is in | Templates, then each session | The trigger test for the gotchas; `verify-release`; the sentences on each `main` |
| 6 | **QuailTail's `CLAUDE.md` and DiffView's `AGENTS.md`,** the first to about 35 KB and the second's root file to about 55. Each plan sets the targets, those of the folders' files among them, and names what leaves. DiffView's section numbers stay, since its approved plans cite them, and its section on where lessons go names Templates. A lesson bound for the harness traps waits for step 8 in the repository's own lessons document | QuailTail and DiffView, each under its own plan; XamlQuality for the lessons that come to Inspections | Size before and after, DiffView's recorded once it carries step 1's check; a ledger of every rule and lesson moved, and where; DiffView's tests |
| 7 | **The harness traps, in GraphVizDotNet.** Its session first records decision 12 among that repository's locked decisions, where an older one sends every harness trap to its own list. The tally and the tool list leave in the first commit. Then one small file is rewritten, such as `processes.md` with its six traps, and tested. Only once that passes are the others classed, numbered and rewritten, with the fifteen speed lessons. The handoff and `CLAUDE.md` then say to read by entry, and where a new trap or sighting goes | GraphVizDotNet, under its own plan | The trigger test, before the bulk of the work; a script finding every line of the old file in the new ones or in the ledger, which names the commit that holds each rewritten trap's old text |
| 8 | **The `harness-traps` skill,** with `SLOW-CHECKS.md`'s two lessons and the harness lessons that waited for it. GraphVizDotNet, DiffView and QuailTail then each remove what moved, once the skill is installed on their machine | bb-skills, under its second plan; then those three | The script; the lookup test; the installed copy compared |
| 9 | **Count again,** with the scripts of 2026-12-24: a month after step 6 is in, step 3 is installed on the machine that most sessions run on, and the templates carry step 5's sentences; and a month after step 8. The old copies are listed for the maintainer | Templates | Whole reads of the PowerShell list down from two in three to one in five; most contexts that edit XAML opening the gotchas; the harness traps opened in several repositories, where one context outside GraphVizDotNet did before; what each start file and folder's file carries, in `PROGRESS.md` |

Steps 1, 3 and 6 and the first commit of 7 wait for nothing here, and can run side by side, each once its
repository's changes in hand to the same files are in. bb-skills does step 3 first, and step 2 after its
plan 00023 *(chosen)*. Step 4 follows 2, and 5 follows 1. The rest of 7 waits for its turn in GraphVizDotNet's
queue, and 8 for 2, 7 and its turn in bb-skills'. The maintainer keeps the order of both. Steps 3 and 6 bring
nearly all of the saving, so they go first where the steps compete for the maintainer's time. The others keep
it, and see that lessons are filed and found.

### How it is tested

Each of the 60 or so runs is a fresh agent. A session that has not worked on the list writes its task.

- **Lookup:** five agents, five symptoms from incidents that happened, and only the new instruction. It passes
  when each reaches the right entry, having read no more than 16 KB.
- **Prevention:** two small tasks whose obvious code walks into a PowerShell trap, each chosen because at
  least three of five agents with no list walk into it. Ten agents get the new instruction, and ten the old
  one. It passes when the first ten walk into a trap at most once more than the others. That list is the one
  most often read whole before the work, so it is where protection could be lost.
- **Trigger:** five small tasks that walk into a trap of the first harness file, none naming the skill. A test
  project holds the skill, so nothing is installed yet. And five that walk into a gotcha or an entry of the
  resilience list, none naming either, in a repository made from the template with no checkout of Inspections
  at hand. It passes when four agents of each five open what they should and avoid the trap.
- **Filing:** twelve lessons, four of them already in a list, with the right answers written down first. Two
  agents get them and the `lessons` skill. It passes when both find all four, and each puts at least eleven of
  the twelve where the answers say.

After a second failure the old instruction, or the undivided list, stays, and the maintainer decides.

## Risks

| Risk | What holds it |
|---|---|
| An agent lists the entries and opens none, or misses the one it needed | The lookup and prevention tests before the instruction changes, and the count after |
| An agent opens the wrong file of a divided list | The lookup and trigger tests; a search of the folder still finds any heading |
| A session changes a folder's files through the shell, so that folder's `AGENTS.md` never loads | Since DiffView's and AppKit's folders got theirs, every context that changed one with the editing tools had it loaded, 10 of 10. The few that used only the shell did not, so a ⛔ rule leaves the root file only if the maintainer agrees |
| A first line does not show what its entry is about | The lookup test finds it. A numbered entry's first line may be reworded, and so may a heading that nothing cites |
| DiffView or QuailTail loses a rule its sessions needed | The ledger names every line that left and where it went |
| The size rule stops a repository's unrelated work | The change moves as much out, most often less than 1 KB, or its session asks the maintainer to raise the size |
| A session raises its recorded size without asking | The raise shows in its change, and `check --repo` lists each repository's size from Templates |
| Rewriting a harness trap loses what made it true | Its old text stays in GraphVizDotNet's history, and the ledger names the commit |
| Nothing but its description sends a session to `harness-traps` | The trigger test, on one file, before the others are rewritten or approved. If it fails, a line for the global `CLAUDE.md` is proposed |
| What leaves the root files makes the folders' files grow | They are held to the same limit, and step 9 counts what they carry |
| A lesson is added without the skill | The next filing measures the whole list, and redraws the chart |
