public class TwoWaiterMain {
    public static void main(String[] args) {
        TwoWaiterTable table = new TwoWaiterTable();
        for (int i = 0; i < 5; i++) {
            new TwoWaiterPhilosopher(i, table);
        }
    }
}
