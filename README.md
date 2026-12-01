# Advent of Code 2026

My solutions to [Advent of Code 2026](https://adventofcode.com/2026).

## Setup

Requires the .NET 11 SDK.

Create a `.env` file in the repo root:

```
AOC_SESSION=<value of your adventofcode.com "session" cookie>
AOC_CONTACT=<how the site owner can reach you, sent in the User-Agent>
```

## Tools

```
dotnet run -- new           # today's day: create file, download input, open puzzle
dotnet run -- new 3         # same, for a specific day
dotnet run                  # latest day, then copies its last answer to the clipboard
dotnet run -- 3             # a specific day
dotnet run -- 3 -part1      # one part (or -part2)
dotnet run -- 3 -example    # uses inputs/03.example.txt (-example2, etc. also work)
dotnet run -- all           # every day, then the tree
dotnet run -c Release -- 3  # for realistic timings
```

To check examples, put expected answers in `inputs/03.example.answers.txt`, part 1 on the first line and part 2 on the second. Multiple example sets are supported by suffixing "example" with a number, e.g. `inputs/03.example2.txt` and `inputs/03.example2.answers.txt`.

## AI use

I solve the puzzles. Claude helped augment the tooling and utilities, and is limited to giving hints on request by [CLAUDE.md](CLAUDE.md).
