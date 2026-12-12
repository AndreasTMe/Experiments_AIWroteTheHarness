# Estimates

Worked out on 2026-12-09 from what was already known about the harness: its commit history, its `docs/defaults.md`
(which records how each default was checked) and the published post's "What caught me out" and "What I got wrong"
sections. There's little to base numbers on before the transcripts are read, and most rows say so.

By the time these were committed, the transcripts' dates, sizes and record counts were known
([sources.md](sources.md)), but nobody had gone through them for corrections.

| Estimate                                               | Value       | Reasoning                                                                                                                                                                                                                          |
| ------------------------------------------------------ | ----------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Sessions on the harness, against the write-up          | no estimate | There are 4 session files, and their dates don't say what each one covers                                                                                                                                                          |
| Corrections in total                                   | no estimate | Nothing counts them yet                                                                                                                                                                                                            |
| Corrections already known                              | at least 4  | The emulator's sample `MaxDeliveryCount` of 3; the `localhost` connection opens taking about 4 s; and the tuned breaker and the retry budget, both fixed when the clients are built, so `PUT /admin/experiment` didn't change them |
| Share caught by arithmetic                             | no estimate | The post's estimates table is the only record, and it shows the misses, not what caused them                                                                                                                                       |
| Corrections that would have changed a published number | at least 1  | The `localhost` delay made each EF chain run about 82 s instead of 57 s, which shaped how many chains outlived the outage                                                                                                          |
| Mistakes that were mine, not the AI's                  | no estimate | Nothing to base one on                                                                                                                                                                                                             |

If the transcripts show what I expect, the arithmetic wasn't a ritual: it was the test suite for a harness that had
none.
