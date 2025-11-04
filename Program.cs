using System;

class Program
{
    static void Main()
    {
        Console.Write("Podaj ocenę (1–6): ");
        int ocena;

        // Próba konwersji wprowadzonego tekstu na liczbę całkowitą
        if (int.TryParse(Console.ReadLine(), out ocena))
        {
            string opis;

            switch (ocena)
            {
                case 6:
                    opis = "Celujący";
                    break;
                case 5:
                    opis = "Bardzo dobry";
                    break;
                case 4:
                    opis = "Dobry";
                    break;
                case 3:
                    opis = "Dostateczny";
                    break;
                case 2:
                    opis = "Dopuszczający";
                    break;
                case 1:
                    opis = "Niedostateczny";
                    break;
                default:
                    opis = "Nieprawidłowa ocena! Wprowadź liczbę od 1 do 6.";
                    break;
            }

            Console.WriteLine($"Ocena {ocena}: {opis}");
        }
        else
        {
            Console.WriteLine("Błąd: wprowadź liczbę całkowitą od 1 do 6!");
        }

        Console.WriteLine("\nNaciśnij dowolny klawisz, aby zakończyć...");
        Console.ReadKey();
    }
}