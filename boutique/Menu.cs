namespace boutique;

public static class Menu
{
    public static int Choisir(string question, string[] options)
    {
        Console.WriteLine(question);
        for (int i = 0; i < options.Length; i++)
            Console.WriteLine($"{i + 1}. {options[i]}");

        while (true)
        {
            Console.Write("Votre choix : ");
            if (int.TryParse(Console.ReadLine(), out int choix)
                && choix >= 1 && choix <= options.Length)
            {
                return choix - 1;
            }
            Console.WriteLine("Choix invalide, réessayez.");
        }
    }

    public static void PrintResult()
    {
        
    }
}