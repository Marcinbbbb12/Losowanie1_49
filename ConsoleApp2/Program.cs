using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp2
{
    internal class Program
    {
        private const int LiczbWZestawie = 6;
        private const int MaxLiczba = 49;
        private static readonly Random Rnd = new Random();

        public static int[,] GenerujLosowania(int n)
        {
            int[,] zestawy = new int[n, LiczbWZestawie];

            for (int i = 0; i < n; i++)
            {
                var liczby = Enumerable.Range(1, MaxLiczba)
                                       .OrderBy(x => Rnd.Next())
                                       .Take(6)
                                       .OrderBy(x => x)
                                       .ToArray();

                for (int j = 0; j < LiczbWZestawie; j++)
                {
                    zestawy[i, j] = liczby[j];
                }
            }
            return zestawy;
        }
        /****************************************************************
     nazwa funkcji: GenerujLosowania
     opis funkcji: funkcja generuje wynik w zaleznosci od podanej ilosci przez uzytkownika
     parametry: int zestawy, int n, int LiczWZestawie 
     zwracany typ i opis: funkcja zwraca liczby w zestawie
     *****************************************************************/

        public static void WyswietlWyniki(int[,] zestawy, int n)
        {
            Console.WriteLine("\n--- WYLOSOWANE ZESTAWY ---");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Losowanie {i + 1}: ");
                for (int j = 0; j < LiczbWZestawie; j++)
                {
                    Console.Write($"{zestawy[i, j],2}{(j < LiczbWZestawie - 1 ? ", " : "")}");
                }
                Console.WriteLine();
            }
            /****************************************************************
            nazwa funkcji: WyswietlWyniki
            opis funkcji: funkcja wyswietla wyniki pobierajac dane z zestawow
            parametry: int[,], zestawy, n
            zwracany typ i opis: funkcja zwraca wylosowane zestawy pętlą for 
            autor: ai&Marcin
            *****************************************************************/

            int[] licznik = new int[MaxLiczba];

            foreach (int x in zestawy)
            {
                licznik[x - 1]++;
            }

            Console.WriteLine("\n--- WYSTĄPIENIA LICZB (1-49) ---");
            for (int i = 0; i < MaxLiczba; i++)
            {
                Console.WriteLine($"Liczba {i + 1,2}: wystąpiła {licznik[i],2} razy");
            }
        }

        static void Main(string[] args)
        {
         

            Console.Write("Ile wygenerowa zestawow?: ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
            {
                Console.WriteLine("Błąd: Wprowadzono niepoprawną lub niecałkowitą wartość. Użyto domyślnej liczby 5 zestawów.");
                n = 5;
            }

            int[,] wynikiLosowan = GenerujLosowania(n);

            WyswietlWyniki(wynikiLosowan, n);

            Console.ReadKey();
        }
    }
}