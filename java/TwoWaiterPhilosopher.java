public class TwoWaiterPhilosopher extends Thread {
    private final TwoWaiterTable table;
    private final int leftFork, rightFork;
    private final int id;

    public TwoWaiterPhilosopher(int id, TwoWaiterTable table) {
        this.id = id;
        this.table = table;
        rightFork = id;
        leftFork = (id + 1) % 5;
        start();
    }

    @Override
    public void run() {
        for (int i = 0; i < 10; i++) {
            System.out.println("Philosopher" + id + " is thinking " + (i + 1) + " times");
            table.sitDown();
            table.getFork(rightFork);
            table.getFork(leftFork);
            System.out.println("Philosopher" + id + " is eating " + (i + 1) + " times");
            table.putFork(leftFork);
            table.putFork(rightFork);
            table.standUp();
        }
    }
}
