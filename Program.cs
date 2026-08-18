using System;

class Program
{
    static void Main()
    {
        Queue<Process> processes = new Queue<Process>();
        processes.Enqueue(new Process("A", 10));
        processes.Enqueue(new Process("B", 14));
        processes.Enqueue(new Process("C", 6));

        int timeSlice = 2;

        while (processes.Count > 0)
        {
            var process = processes.Dequeue();
            Console.WriteLine($"\n=== Context Switch -> {process.Name} ====");
            bool isFinished = process.Run(timeSlice);
            if (!isFinished) processes.Enqueue(process);
            else Console.WriteLine($"{process.Name} finished.");
        }
    }
}


class Process
{
    public string Name { get; }
    public int ProgramCounter { get; set; }
    public int RemainingWork { get; set; }

    public Process(string name, int work)
    {
        Name = name;
        RemainingWork = work;
    }

    public bool Run(int timeSlice)
    {
        int work = Math.Min(timeSlice, RemainingWork);

        for (int i = 0; i < work; i++)
        {
            ProgramCounter++;
            Console.WriteLine($"{Name}: executing instruction {ProgramCounter}");
            Thread.Sleep(100);  // 100 represent one second
        }

        RemainingWork -= work;
        return RemainingWork == 0;
    }
}

