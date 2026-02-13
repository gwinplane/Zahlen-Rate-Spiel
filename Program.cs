using System;

namespace ZahlenRateSpiel
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int zahl = random.Next(1, 101);

            bool spielLaeuft = true;

            while (spielLaeuft)
            {
                Console.WriteLine("Geben Sie bitte die Zahl ein!");

                if (!int.TryParse(Console.ReadLine(), out int zahl1))
                {
                    Console.WriteLine("Ungültige Eingabe. Bitte eine Zahl eingeben.");
                    continue; // переход к следующей попытке
                }

                if (zahl1 > zahl)
                {
                    Console.WriteLine("Zu hoch!");
                }
                else if (zahl1 < zahl)
                {
                    Console.WriteLine("Zu niedrig!");
                }
                else
                {
                    Console.WriteLine("Richtig! 🎉");
                    spielLaeuft = false; // завершить игру
                }
            }

            Console.WriteLine("Spiel beendet.");
            Console.ReadLine();
        }
    }
}