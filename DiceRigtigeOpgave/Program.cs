using System;

public class Dice
{
    private static readonly Random rng = new Random(); // 1 Random til hele programmet
    private int value;

    // Property (getter) - du kan læse terningens værdi, men ikke sætte den direkte udefra
    public int Value
    {
        get { return value; }
    }

    // Metode: ruller terningen og opdaterer value
    public void Roll()
    {
        value = rng.Next(1, 7); // 1..6
    }
}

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

class Program
{
    static void Main()
    {
        Game game = new Game();

        Console.WriteLine("=== DICE GAME ===");
        Console.WriteLine("Slå med to terninger. Hvis summen er 7, vinder du.");
        Console.WriteLine("Tryk ENTER for at slå. Skriv 'q' for at stoppe.\n");

        while (true)
        {
            Console.Write("Slå? (ENTER / q): ");
            string input = Console.ReadLine();

            if (input != null && input.Trim().ToLower() == "q")
                break;

            game.PlayRound();
            game.PrintStatus();
        }

        Console.WriteLine("Tak for spillet!");
    }
}