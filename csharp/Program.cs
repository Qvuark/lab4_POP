public class Program
{
    public static void Main(string[] args)
    {
        Table table = new Table();
        Philosopher[] philosophers = new Philosopher[5];
        for (int i = 0; i < 5; i++)
            philosophers[i] = new Philosopher(i, table);
        foreach (var p in philosophers)
            p.Join();
    }
}
