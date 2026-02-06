// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main()
    {
        Console.Write("Inserisci il numero: ");

        if (!int.TryParse(Console.ReadLine(), out int n) || n < 0 )
        {
            Console.WriteLine("Input non valido");
            return;
        }

        bool stradaSicura = true;

        if (n >= 100) // almeno 3 cifre
        {
            int cifraPrecedente = n % 10;
            n /= 10;

            int cifraCorrente = n % 10;
            n /= 10;

            int direzione = cifraCorrente - cifraPrecedente;

            if (direzione == 0)
                stradaSicura = false;

            while (n > 0 && stradaSicura)
            {
                int cifraSuccessiva = n % 10;
                n /= 10;

                int nuovaDirezione = cifraSuccessiva - cifraCorrente;

                if (nuovaDirezione == 0 || direzione * nuovaDirezione >= 0)
                    stradaSicura = false;
                else
                {
                    direzione = nuovaDirezione;
                    cifraCorrente = cifraSuccessiva;
                }
            }
        }

        Console.WriteLine(stradaSicura ? "Strada sicura" : "Strada NON sicura");
    }
}

