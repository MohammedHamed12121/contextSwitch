using System;

class Program
{
    static void Main()
    {
        Queue<Process> readyQueue = new Queue<Process>();

        readyQueue.Enqueue(new Process("A", new[] {
            "LOAD 5",
            "ADD 3",
            "STORE 10",
            "HALT"
        }));

        readyQueue.Enqueue(new Process("B", new[] {
            "LOAD 2",
            "MUL 4",
            "STORE 20",
            "HALT"
        }));

        CPU cpu = new CPU(timeSlice: 2);

        while (readyQueue.Count > 0)
        {
            Process process = readyQueue.Dequeue();

            Console.WriteLine(
                $"\n=== Context Switch -> {process.Name} ===");

            bool finished = cpu.Run(process);

            if (!finished)
                readyQueue.Enqueue(process);
            else
                Console.WriteLine($"{process.Name} finished.");
        }
    }
}


class Process
{
    public string Name { get; }
    // The program that will be executed
    public string[] Program { get; }

    // process's saved CPU state
    public int ProgramCounter { get; set; }
    public int Accumulator { get; set; }

    public Process(string name, string[] program)
    {
        Name = name;
        Program = program;
    }
}

class CPU
{
    public int Accumulator { get; private set; }
    public int ProgramCounter { get; private set; }

    private readonly int _timeSlice;

    public CPU(int timeSlice)
    {
        _timeSlice = timeSlice;
    }

    public bool Run(Process process)
    {
        // Restoring Process registers
        Accumulator = process.Accumulator;
        ProgramCounter = process.ProgramCounter;

        for (int i = 0; i < _timeSlice; i++)
        {
            if (ProgramCounter >= process.Program.Length)
            {
                SaveState(process);
                return true;
            }

            string instruction = process.Program[ProgramCounter];
            Console.WriteLine(
                $"CPU -> {process.Name}: PC= {ProgramCounter}, Instruction={instruction}"
            );
            Execute(instruction);
            ProgramCounter++;
            Thread.Sleep(100);
        }

        // Save CPU state back into the process
        SaveState(process);
        return process.ProgramCounter >= process.Program.Length;
    }

    private void Execute(string instruction)
    {
        string[] parts = instruction.Split(" ");
        switch (parts[0])
        {
            case "LOAD":
                Accumulator = int.Parse(parts[1]);
                break;
            case "ADD":
                Accumulator += int.Parse(parts[1]);
                break;
            case "MUL":
                Accumulator *= int.Parse(parts[1]);
                break;
            case "STORE":
                Console.WriteLine($"CPU: STORE {Accumulator} -> memory[{parts[1]}]");
                break;
            case "HALT":
                Console.WriteLine("CPU: HALT");
                break;

            default:
                Console.WriteLine(
                    $"Unknown instruction: {instruction}");
                break;
        }
    }

    private void SaveState(Process process)
    {
        process.ProgramCounter = ProgramCounter;
        process.Accumulator = Accumulator;
    }
}
