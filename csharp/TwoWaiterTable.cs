using System.Threading;

public class TwoWaiterTable
{
    private readonly SemaphoreSlim[] forks = new SemaphoreSlim[5];
    private readonly SemaphoreSlim waiter = new SemaphoreSlim(2, 2);

    public TwoWaiterTable()
    {
        for (int i = 0; i < forks.Length; i++)
            forks[i] = new SemaphoreSlim(1, 1);
    }

    public void GetFork(int id) => forks[id].Wait();
    public void PutFork(int id) => forks[id].Release();
    public void SitDown() => waiter.Wait();
    public void StandUp() => waiter.Release();
}
