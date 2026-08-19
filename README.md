# contextSwitch

A small C# console program that demonstrates the concept of **context switching** in operating systems using a round-robin CPU scheduler with a fixed time slice.

## How it works

- A ready queue holds `Process` objects, each with its own program (a list of instructions), a program counter (`PC`), and an accumulator register.
- The `CPU` runs one process at a time for a fixed time slice (2 instructions by default).
- When a process's time slice expires before it halts, the CPU **saves** the process's state (PC and accumulator) and moves it back to the end of the ready queue.
- The next time the process is scheduled, the CPU **restores** its saved state and continues from where it left off.
- Scheduling repeats until every process halts.

## Supported instructions

| Instruction | Effect |
|---|---|
| `LOAD n` | Loads the value `n` into the accumulator |
| `ADD n` | Adds `n` to the accumulator |
| `MUL n` | Multiplies the accumulator by `n` |
| `STORE n` | Prints the accumulator value (simulated store to `memory[n]`) |
| `HALT` | Marks the end of the program |

## Run

```bash
dotnet run
```

## Example output

```
=== Context Switch -> A ===
CPU -> A: PC= 0, Instruction=LOAD 5
CPU -> A: PC= 1, Instruction=ADD 3
=== Context Switch -> B ===
CPU -> B: PC= 0, Instruction=LOAD 2
CPU -> B: PC= 1, Instruction=MUL 4
=== Context Switch -> A ===
CPU -> A: PC= 2, Instruction=STORE 10
CPU -> A: PC= 3, Instruction=HALT
A finished.
=== Context Switch -> B ===
CPU -> B: PC= 2, Instruction=STORE 20
CPU -> B: PC= 3, Instruction=HALT
B finished.
```