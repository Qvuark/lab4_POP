public class TwoWaiterProgram
{
    public static void Main(string[] args)
    {
        TwoWaiterTable table = new TwoWaiterTable();
        TwoWaiterPhilosopher[] philosophers = new TwoWaiterPhilosopher[5];
        for (int i = 0; i < 5; i++)
            philosophers[i] = new TwoWaiterPhilosopher(i, table);
        foreach (var p in philosophers)
            p.Join();
    }
}
