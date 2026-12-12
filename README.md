# B1: Letting AI write the experiment harness

Claude Code wrote almost all of the harness for
[Retries all the way down](https://github.com/AndreasTMe/Experiments_RetriesAllTheWayDown). Of the mistakes made along
the way, how many were caught by arithmetic, how many by reading the code or probing the defaults, and how many by
chance?

This repo holds the list of those mistakes, 45 of them, with how each was caught and whether it would have changed a
number in the published post. The list was made from the Claude Code transcripts of the work. The transcripts themselves
are not here: only counts, dates, categories and summaries.

**Status:** Claude made and classified the list. I settled the questions it left open by taking its suggestions, but I
haven't checked every row myself.

## Results

| Caught by    | Corrections | In the harness | In the write-up | Would have changed a published number | Of those, measured results |
| ------------ | ----------: | -------------: | --------------: | ------------------------------------: | -------------------------: |
| Reading code |          13 |              9 |               4 |                                     1 |                          0 |
| Read-back    |          12 |              1 |              11 |                                     2 |                          2 |
| Arithmetic   |          12 |              4 |               8 |                                     7 |                          3 |
| Probe        |           8 |              6 |               2 |                                     6 |                          5 |
| Accident     |           0 |              0 |               0 |                                     0 |                          0 |
| **Total**    |      **45** |         **20** |          **25** |                                **16** |                     **10** |

- **Reading code** includes reading notes and documents, or thinking them through, without running anything.
- **Read-back** is comparing a claim with what was recorded: the result files, the trace or the screenshot.
- **Arithmetic** is a number that disagreed with one worked out beforehand, or two counts that didn't agree.
- **Probe** is running something to find out: a test, a rehearsal, a rerun or a planned run on a real namespace.
- **The write-up** is the notes, the paper estimates and the post's text. Everything else counts as the harness.

What the list shows:

- **Reading caught the most mistakes, but few that mattered to the numbers.** Only 1 of its 13 would have changed a
  published number, against 7 of 12 for arithmetic and 6 of 8 for probes.
- **Arithmetic mostly protected the estimates.** 4 of its 7 were errors in my own paper estimates. For measured results,
  probes caught 5, arithmetic 3 and read-back 2.
- **35 mistakes were the AI's and 10 were mine.** 9 of the AI's and 7 of mine would have changed a published number.
- **Claude pointed out most of them:** 30 of its own and all 10 of mine. I pointed out the other 5, all Claude's.
- **No row was put down to chance.** Each was found while looking at the thing that was wrong, or at something that
  depends on it.

One more mistake could have changed a published number, but the list can't say for sure (C10).

### What kind of mistakes

| Kind                         | Corrections | Would have changed a published number |
| ---------------------------- | ----------: | ------------------------------------: |
| Wrong count                  |          11 |                                     5 |
| Wrong number in the write-up |           9 |                                     2 |
| Default assumed              |           8 |                                     4 |
| Environment quirk            |           5 |                                     4 |
| Setting not applied          |           2 |                                     0 |
| Other                        |          10 |                                     1 |

### Against the commits and the post

- **Commits:** 13 of the 45 were fixed in a commit of the harness's repo, 10 can only be seen in one, and 22 have no
  commit. 12 of the 13 fixes are in a single commit, because everything up to the baseline was squashed.
- **Estimates the post got wrong:** 6. The harness caused 1, and the estimates themselves the other 5. For 2 of those 5,
  the difference on a real namespace is still unexplained.
- **A problem nobody caught at the time:** all 6 emulator runs with 78 or more dead letters kept stalling after the
  fault was removed, with 18 to 64 seconds in which nothing completed. None of the 26 runs with 4 or fewer did. The
  harness's notes blame something else for the slow recovery, and that wrong explanation is C45. The likely cause is
  the Runner checking the dead-letter queue every second, but no run tests it, and the list can't say whether the
  stalls changed those runs' dead-letter counts.

Seven differences remain unexplained. They're listed in the cross-check's
[summary.json](results/2026-12-12-crosscheck/summary.json).

## Against the estimates

The estimates were committed before anyone went through the transcripts for corrections, and most say there was nothing
to base a number on. They're in [docs/estimates.md](docs/estimates.md).

| Estimate                                               | Value       | Counted                          |
| ------------------------------------------------------ | ----------- | -------------------------------- |
| Sessions on the harness, against the write-up          | no estimate | not counted: sessions mixed both |
| Corrections in total                                   | no estimate | 45                               |
| Corrections already known                              | at least 4  | 3 of the 4, in 2 rows (C13, C25) |
| Share caught by arithmetic                             | no estimate | 12 of 45                         |
| Corrections that would have changed a published number | at least 1  | 16                               |
| Mistakes that were mine, not the AI's                  | no estimate | 10 of 45                         |

The fourth known correction, the emulator's sample `MaxDeliveryCount` of 3, turned out not to be one. The plan warned
about it before any code was written, and the harness never used the sample configuration.

I expected the arithmetic to turn out to be the harness's test suite. It was part of one: 4 of the 20 harness mistakes
were caught by it, against 9 by reading and 6 by probes.

## Sources

| Source          | What                                                                                                                         |
| --------------- | ---------------------------------------------------------------------------------------------------------------------------- |
| The harness     | [Experiments_RetriesAllTheWayDown](https://github.com/AndreasTMe/Experiments_RetriesAllTheWayDown) at `2728e46` (2026-11-01) |
| The post        | "Retries all the way down", dated 2026-12-07                                                                                 |
| The transcripts | 6 files: 4 sessions and 2 subagents, 2026-10-22 to 2026-11-27                                                                |

Counted once, the transcripts hold 179 messages from me, 1,246 from Claude, 1,809 tool calls and 79 edited files. They
record Claude Opus 5.5 for the sessions, Claude Haiku 5.5 for the subagents, and Claude Code 2.1.296 to 2.1.330. The
corrections in them are dated 2026-10-22 to 2026-11-01; C45 was found on 2026-12-12, while checking the list. More in [docs/sources.md](docs/sources.md).

## Layout

| Path                              | What                                                                      |
| --------------------------------- | ------------------------------------------------------------------------- |
| `docs/estimates.md`               | The estimates, frozen before the transcripts were read for corrections    |
| `docs/sources.md`                 | The harness's commit, the post and the transcript files                   |
| `tools/index.cs`                  | Counts the transcripts' messages, tool calls and edited files             |
| `results/2026-12-12-transcripts/` | What `index.cs` counted, per file and in total                            |
| `results/2026-12-12-corrections/` | `corrections.csv`, one row per mistake, with the counts in `summary.json` |
| `results/2026-12-12-crosscheck/`  | The list against the harness's commits, the post and its estimates        |

Each folder in `results/` has a `config.json` that says how it was made. The one for the corrections defines every
category.

## Reproducing it

Only the transcript counts come from a program, and it needs the transcripts, which aren't published. With them in place
and the .NET 11 SDK:

```bash
dotnet run tools/index.cs -- --out results/<date>-transcripts
```

The corrections were read and classified by Claude, not computed. The counts in the tables above can be checked against
[corrections.csv](results/2026-12-12-corrections/corrections.csv).

## Limits

- **Claude judged its own work.** The same tool that made most of the mistakes listed them and decided how each was
  caught.
- **Only mistakes somebody noticed are here.** The list can't say how many are left.
- **Each row has one cause.** Where several checks helped, it counts the one that first showed something was wrong.
- **Some corrections may be missing.** Compile errors and slips Claude fixed before reporting the work aren't counted,
  and neither is anything from the website repo's sessions, where the post was written.
- **One person, one harness, one AI tool.** It shows which checks worked here, not how often AI-written code is wrong.
