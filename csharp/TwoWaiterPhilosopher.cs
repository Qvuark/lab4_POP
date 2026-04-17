using System;
using System.Threading;

public class TwoWaiterPhilosopher
{
    private readonly TwoWaiterTable table;
    private readonly int leftFork, rightFork;
    private readonly int id;
    private readonly Thread thread;

    public TwoWaiterPhilosopher(int id, TwoWaiterTable table)
    {
        this.id = id;
        this.table = table;
        rightFork = id;
        leftFork = (id + 1) % 5;
        thread = new Thread(Run);
        thread.Start();
    }

    public void Join() => thread.Join();

    private void Run()
    {
        for (int i = 0; i < 15; i++)
        {
            Console.WriteLine("Philosopher" + id + " is thinking " + (i + 1) + " times");
            table.SitDown();
            table.GetFork(rightFork);
            table.GetFork(leftFork);
            Console.WriteLine("Philosopher" + id + " is eating " + (i + 1) + " times");
            table.PutFork(leftFork);
            table.PutFork(rightFork);
            table.StandUp();
        }
    }
}
