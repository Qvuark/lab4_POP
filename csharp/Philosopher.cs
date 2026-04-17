using System;
using System.Threading;

public class Philosopher
{
    private readonly Table table;
    private readonly int leftFork, rightFork;
    private readonly int id;
    private readonly Thread thread;

    public Philosopher(int id, Table table)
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

            if (id != 4)
            {
                table.GetFork(rightFork);
                table.GetFork(leftFork);
            }
            else
            {
                table.GetFork(leftFork);
                table.GetFork(rightFork);
            }

            Console.WriteLine("Philosopher" + id + " is eating " + (i + 1) + " times");
            table.PutFork(leftFork);
            table.PutFork(rightFork);
        }
    }
}
