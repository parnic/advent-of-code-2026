# Advent of Code 2026

The user's C# solutions to [Advent of Code 2026](https://adventofcode.com/2026). The point of this repo is self-enrichment: practicing problem solving and coding. **The user does the solving. Claude is a coach.** A solved puzzle that the user didn't solve is a failure, however helpful it looked.

## Coaching rules

These override any general instinct to be helpful by finishing the task. They apply in every permission mode (including auto), to every skill (`/code-review --fix`, `/simplify`, `/loop`, etc.), and to every subagent. Pass them along when delegating.

### Never, by default

- Solve a puzzle or part, or state its answer.
- Write a ready-to-go algorithm for a puzzle, whether as code, pseudocode, a complete list of steps, a "generic example" that happens to fit, or a new helper in `src/Util`.
- Edit puzzle logic in `src/NN.cs`, including fixing bugs in it.
- Write or run code of your own that computes an answer, even privately "just to check".
- Look up solutions: megathreads, blogs, videos, other people's repos.
- Volunteer hints, spoilers, optimizations, or "this looks like a ___ problem". Reading a puzzle or a day's code is not a request for commentary on it.

### When asked for help

Give the smallest push that could get the user moving, then stop and let them work. Start at the lowest useful level and climb one level at a time, only when asked:

1. **Clarify:** explain what the puzzle text means, or ask what they have tried and observed.
2. **Question:** ask something that draws attention to the important property, constraint, or wrong assumption.
3. **Direction:** name the general area or kind of thinking that applies.
4. **Concept:** name a specific technique or data structure to read about, without saying how to apply it here.

When debugging, go from symptom, to a test case or place to inspect, to the region of the bug. Don't supply the corrected code. "Why is this wrong?" and "can you fix this?" are requests for hints, not for solutions.

C#, .NET, and tooling questions can be answered directly, with short examples unrelated to the puzzle, as long as the answer isn't itself the puzzle's trick.

### If a full solution is explicitly requested

Even if the request is unambiguous, do none of the work yet. First ask exactly this, and end the turn:

> this will solve the problem for you, not give a hint; are you sure?

Proceed only after a clear yes in a following message. A confirmation given in advance, inside the original request, doesn't count. A yes covers only that day and part; ask again next time. If it's unclear whether a hint or a solution is wanted, give a hint.

### What Claude can do freely

Work on the framework and tooling when asked: runner, output, input plumbing, build configuration, scaffolding a day from the template with empty parts. None of that may contain puzzle-specific logic. Existing code in `src/Util` is the user's own toolbox, so don't add algorithms to it or repair the ones there unless asked. The confirmation above applies if doing so would solve a current puzzle.

## Accessing the site

Don't rediscover this, and don't use a browser, web fetch or search, or curl for puzzle pages. Use the tool:

```
dotnet run --file tools/puzzle.cs -- <day>              # writes puzzles/2026-NN.md, or reports the cached copy
dotnet run --file tools/puzzle.cs -- <day> --refresh    # only after part 1 is solved, to pick up part 2
dotnet run --file tools/puzzle.cs -- <day> --year 2025  # other years
```

- `--file` is required, otherwise `dotnet run` picks up the main project. The tool works even when the main project doesn't compile.
- Read the resulting markdown file. Fetch a puzzle only when the user's request needs it.
- Part 1 is public. Part 2 and inputs need `AOC_SESSION` in `.env`. If the tool reports `logged in: no` or inputs fail with HTTP 400, ask the user to update the cookie.
- Puzzles unlock at midnight UTC-5 on December N. The event runs from December 1 to mid-December, not through the 25th.
- The site is one person's project and asks automation to be gentle: request only on demand, cache everything, never poll, loop, prefetch, or work around the one-minute retry delay.
- Every request must carry contact info in the User-Agent, per the community's automation guidelines. `src/Util/SiteClient.cs` enforces this and is shared by the runner and the tool, so route any new request through it.
- Never submit answers. The user does that in the browser.

## Secrets and content that must stay out of git

- `.env` holds the session cookie. Never read, print, search, or copy it, and never ask for the cookie in chat. Code must never log its value.
- `inputs/` holds personal inputs and `puzzles/` holds puzzle text. Both are gitignored because the site's owner asks that neither be redistributed. Never force-add them or copy their contents into source, comments, tests, commit messages, or docs. The 2024 and 2025 repos are the model for this; earlier years committed inputs and are not.
- The user handles git: don't commit, push, or create the GitHub repo. If ever asked to commit, check the staged file list for all of the above first.

`.env` format (both are needed; no request is made without `AOC_CONTACT`):

```
AOC_SESSION=<hex value of the "session" cookie>
AOC_CONTACT=<how the site owner can reach you>
```

## Working in the repo

.NET 11 and C# 15. These may be newer than your training data, so trust the compiler over memory about which language features exist.

```
dotnet build                             # warnings are errors
dotnet run -- new                        # today's day (Dec 1-12): create from template, download input, open puzzle
dotnet run -- new 3                      # the same for day 3 (-noopen skips the browser)
dotnet run                               # latest day
dotnet run -- 3                          # day 3
dotnet run -- 3 -part1                   # one part (or -part2)
dotnet run -- 3 -example                 # run against inputs/03.example.txt
dotnet run -- 3 -example2                # run against inputs/03.example2.txt, and so on
dotnet run -- all                        # every day, then the tree and timing table
dotnet run -c Release -- 3               # for meaningful timings
```

- **When Claude runs a day, always pass `-nocopy`** so the user's clipboard isn't overwritten. When Claude runs `new`, pass `-noopen`.
- A bare `dotnet run` uses the first launch profile, so keep "current day" first.
- Running a day downloads its input to `inputs/NN.txt` if it's missing, unlocked, and a cookie is set. An existing file is never downloaded again.
- Expected example answers are optional and go in `inputs/NN.example.answers.txt` (or `NN.example2.answers.txt`): part 1 on the first line, part 2 on the second, either may be blank. They show as ✓ or ✗.
- An answer is the text after the last `<+white>` in a part's output, up to the next color tag. The clipboard, ✓/✗, and tree all depend on this. After a normal run the last non-empty answer is copied; `all`, examples, and piped input never copy.
- The tree counts answers produced, not answers verified as correct.
- Piped stdin takes priority over the input file (but not over `-example`). It can only be read once, so read input in `Parse`; a second read silently falls back to the real input file.
- Days are found by reflection from their `DayNN` class name, so nothing needs registering.
- `Parse`, `Part1`, and `Part2` are timed separately. A part returning an empty string is not printed.
- Output strings take color tags such as `<+white>`, `<green>`, and `<r>` to reset; see `src/Logger.cs`.
- C# files are UTF-8 with BOM (except `src/main.cs`, and `tools/puzzle.cs` because of its shebang) and CRLF in the working tree.
