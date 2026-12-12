# Sources

Recorded on 2026-12-11. All of them are read-only: nothing in them is created, changed or deleted, and no transcript
text is copied here.

## The harness

- **Repo:** `01_retries_all_the_way_down`, published as
  [Experiments_RetriesAllTheWayDown](https://github.com/AndreasTMe/Experiments_RetriesAllTheWayDown).
- **Commit:** `2728e46` (2026-11-01, "Create LICENSE"), with a clean working tree.
- **History:** 17 commits, 2026-10-23 to 2026-11-01, two of them merges.

## The post

- **Title:** "Retries all the way down", `pubDate` 2026-12-07.
- **URL:** not recorded yet. The path is `/blog/retries-all-the-way-down`; the domain is set in the site's deployment
  pipeline, not in its repo.

## The transcripts

Claude Code's JSONL files, in
`%USERPROFILE%\.claude\projects\D--Projects-Experiments-01-retries-all-the-way-down\`. First and last are the dates of
the earliest and latest `timestamp` in each file, in UTC. The files' modified dates are later than that for some of
them, so they aren't used. Every line in every file parsed as JSON.

The files are named by session id, which isn't published. The labels below stand in for the ids here and in `results/`:
`S1` to `S4` are the sessions, and `S2-A1` is the first subagent of `S2`.

| File    | Bytes      | Lines  | First      | Last       |
| ------- | ---------- | ------ | ---------- | ---------- |
| `S1`    | 1,813,874  | 330    | 2026-10-22 | 2026-10-25 |
| `S2`    | 13,434,439 | 3,959  | 2026-10-22 | 2026-10-24 |
| `S2-A1` | 167,580    | 36     | 2026-10-24 | 2026-10-24 |
| `S3`    | 41,125,005 | 10,825 | 2026-10-24 | 2026-11-27 |
| `S3-A1` | 102,379    | 22     | 2026-10-30 | 2026-10-30 |
| `S4`    | 4,407      | 14     | 2026-11-19 | 2026-11-19 |

## What to know before counting

- **The sessions overlap.** 124 of the 150 records with a `uuid` in `S1` are also in `S2`, and 57 in `S3` are also in
  `S2`. Turns and corrections must be counted once per `uuid`, not once per file.
- **The dates don't match the commits.** The transcripts start a day before the first commit and run to 2026-11-27,
  almost four weeks after the last one. The later part is small: 3 of my 179 messages came after 2026-11-01, and no
  file was edited with the edit tools after that date.
- **These are only the sessions started in #1's folder.** The post was written in the website's repo, which has its own
  transcripts. They aren't a source here, and haven't been opened.
