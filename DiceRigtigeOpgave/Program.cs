using System;
using DiceRigtigeOpgave;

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