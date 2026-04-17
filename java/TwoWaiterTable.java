import java.util.concurrent.Semaphore;

public class TwoWaiterTable {
    private final Semaphore[] forks = new Semaphore[5];
    private final Semaphore waiter = new Semaphore(2);

    public TwoWaiterTable() {
        for (int i = 0; i < forks.length; i++) {
            forks[i] = new Semaphore(1);
        }
    }

    public void getFork(int id) {
        try {
            forks[id].acquire();
        } catch (InterruptedException e) {
            throw new RuntimeException(e);
        }
    }

    public void putFork(int id) {
        forks[id].release();
    }

    public void sitDown() {
        try {
            waiter.acquire();
        } catch (InterruptedException e) {
            throw new RuntimeException(e);
        }
    }

    public void standUp() {
        waiter.release();
    }
}
