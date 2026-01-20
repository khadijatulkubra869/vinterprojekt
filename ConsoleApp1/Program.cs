using System;


class Program
{
    static void Main()
    {
        // Variabler (int = heltal)
        int hunger = 0;     // 0 = mätt, 100 = svälter
        int energy = 100;   // 0 = slut
        int warmth = 100;   // 0 = fryser

        bool isAlive = true;

        Console.WriteLine("Välkommen till Överlevnadsspelet!");

        // While-loop som körs tills spelaren dör
        while (isAlive)
        {
            ShowStatus(hunger, energy, warmth);

            Console.WriteLine("\nVad vill du göra?");
            Console.WriteLine("1. Äta");
            Console.WriteLine("2. Vila");
            Console.WriteLine("3. Göra upp eld");
            Console.Write("Val: ");

            string input = Console.ReadLine();

            // If / else
            if (input == "1")
            {
                Eat(ref hunger);
            }
            else if (input == "2")
            {
                Rest(ref energy);
            }
            else if (input == "3")
            {
                MakeFire(ref warmth);
            }
            else
            {
                Console.WriteLine("Ogiltigt val!");
            }

            // Varje runda blir det svårare
            hunger += 10;
            energy -= 10;
            warmth -= 10;

            // Kontroll om spelaren lever
            if (hunger >= 100 || energy <= 0 || warmth <= 0)
            {
                isAlive = false;
            }
        }

        Console.WriteLine("\nDu överlevde inte. Spelet är slut.");
    }

    // Metod som visar status
    static void ShowStatus(int hunger, int energy, int warmth)
    {
        Console.WriteLine("\n--- STATUS ---");
        Console.WriteLine("Hunger: " + hunger);
        Console.WriteLine("Energi: " + energy);
        Console.WriteLine("Värme: " + warmth);
    }

    // Metod med parameter och ref
    static void Eat(ref int hunger)
    {
        hunger -= 20;
        if (hunger < 0)
            hunger = 0;

        Console.WriteLine("Du äter och blir mindre hungrig.");
    }

    static void Rest(ref int energy)
    {
        energy += 20;
        if (energy > 100)
            energy = 100;

        Console.WriteLine("Du vilar och får mer energi.");
    }

    static void MakeFire(ref int warmth)
    {
        warmth += 20;
        if (warmth > 100)
            warmth = 100;

        Console.WriteLine("Du gör upp eld och blir varmare.");
    }
}

