namespace DiceRigtigeOpgave;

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