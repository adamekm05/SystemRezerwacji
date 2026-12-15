using System;
using System.Collections.Generic;

namespace SystemRezerwacji
{
    public interface IWidok
    {
        void WyczyscEkran();
        void WyswietlMenu();
        void WyswietlRepertuar(List<Seans> seanse);
        void WyswietlSale(Seans seans);
        void WyswietlRezerwacje(List<Rezerwacja> rezerwacje);
        void WyswietlStatystyki(decimal lacznyUtarg, decimal sredniaCena, List<(string Tytul, int LiczbaBiletow, decimal Utarg)> statystykiFilmow);
        void WyswietlKomunikat(string tekst);
        string PobierzTekst(string zacheta);
        bool PobierzLiczbe(string zacheta, out int liczba);
        void CzekajNaKlawisz();
    }

    public class WidokKonsoli : IWidok
    {
        public void WyczyscEkran()
        {
            Console.Clear();
        }

        public void WyswietlMenu()
        {
            Console.WriteLine("System rezerwacji miejsc w kinie");
            Console.WriteLine("1. Wyswietl repertuar");
            Console.WriteLine("2. Pokaz uklad sali");
            Console.WriteLine("3. Zarezerwuj bilet");
            Console.WriteLine("4. Lista rezerwacji");
            Console.WriteLine("5. Szukaj klienta po emailu");
            Console.WriteLine("6. Cofnij ostatnia rezerwacje");
            Console.WriteLine("7. Szukaj seansu");
            Console.WriteLine("8. Statystyki kina");
            Console.WriteLine("0. Wyjscie");
        }

        public void WyswietlRepertuar(List<Seans> seanse)
        {
            Console.WriteLine("\nAktualny repertuar:");
            if (seanse.Count == 0)
            {
                Console.WriteLine("Brak pasujacych seansow.");
                return;
            }

            for (int i = 0; i < seanse.Count; i++)
            {
                var s = seanse[i];
                Console.WriteLine($"{i + 1}. {s.Film.Tytul},  Godz: {s.Godzina},  Cena: {s.Film.CenaBazowa}zl,  Wolne: {s.PoliczWolneMiejsca()}");
            }
        }

        public void WyswietlSale(Seans seans)
        {
            Console.WriteLine($"\nSeans: {seans.Film.Tytul} ({seans.Godzina})");
            Console.WriteLine("       [ EKRAN ]       \n");

            for (int i = 0; i < seans.Sala.Length; i++)
            {
                Console.Write($"Rzad {i + 1}: ");
                for (int j = 0; j < seans.Sala[i].Length; j++)
                {
                    if (seans.Sala[i][j])
                        Console.Write("[X] ");
                    else
                        Console.Write($"[{j + 1}] ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        public void WyswietlRezerwacje(List<Rezerwacja> rezerwacje)
        {
            Console.WriteLine("\nAktualne rezerwacje:");
            if (rezerwacje.Count == 0)
            {
                Console.WriteLine("Brak rezerwacji.");
                return;
            }

            foreach (var r in rezerwacje)
            {
                Console.WriteLine(r.PobierzOpis());
                foreach (var b in r.Bilety)
                {
                    Console.WriteLine("  - " + b.PobierzOpis());
                }
            }
        }

        public void WyswietlStatystyki(decimal lacznyUtarg, decimal sredniaCena, List<(string Tytul, int LiczbaBiletow, decimal Utarg)> statystykiFilmow)
        {
            Console.WriteLine("\nStatystyki kina:");
            Console.WriteLine($"- Laczny utarg: {lacznyUtarg:0.00}zl");
            Console.WriteLine($"- Srednia cena biletu: {sredniaCena:0.00}zl");

            Console.WriteLine("\nSprzedaz wedlug filmow:");
            if (statystykiFilmow.Count == 0)
            {
                Console.WriteLine("Brak sprzedanych biletow.");
                return;
            }

            foreach (var stat in statystykiFilmow)
            {
                Console.WriteLine($"- {stat.Tytul}: {stat.LiczbaBiletow} szt., utarg: {stat.Utarg:0.00}zl");
            }
        }

        public void WyswietlKomunikat(string tekst)
        {
            Console.WriteLine(tekst);
        }

        public string PobierzTekst(string zacheta)
        {
            Console.Write(zacheta);
            return Console.ReadLine() ?? "";
        }

        public bool PobierzLiczbe(string zacheta, out int liczba)
        {
            Console.Write(zacheta);
            string tekst = Console.ReadLine() ?? "";
            return int.TryParse(tekst, out liczba);
        }

        public void CzekajNaKlawisz()
        {
            Console.WriteLine("\nWcisnij klawisz.");
            Console.ReadKey();
        }
    }
}
