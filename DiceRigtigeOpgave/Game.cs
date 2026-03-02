namespace DiceRigtigeOpgave;

public class Game
{
    // To terninger som instansfelter
    private Dice die1 = new Dice();
    private Dice die2 = new Dice();

    // Public bool (som du nævner): fortæller om man vandt sidste runde
    public bool Won { get; private set; }

    // Praktisk ekstra property: summen af de to terninger
    public int Sum
    {
        get { return die1.Value + die2.Value; }
    }

    // Ruller begge terninger og opdaterer Won
    public void PlayRound()
    {
        die1.Roll();
        die2.Roll();

        Won = (Sum == 7);
    }

    // Praktisk metode til udskrift (ikke et krav, men gør Program pænere)
    public void PrintStatus()
    {
        Console.WriteLine($"Die1: {die1.Value}, Die2: {die2.Value}, Sum: {Sum}");

        if (Won)
            Console.WriteLine("Du vinder! (sum = 7)\n");
        else
            Console.WriteLine("Du taber. Prøv igen.\n");
    }
}
