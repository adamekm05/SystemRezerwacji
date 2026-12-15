using System;
using System.Collections.Generic;
using System.Linq;

namespace SystemRezerwacji
{
    public interface ISystemKina
    {
        List<Seans> PobierzSeanse();
        List<Rezerwacja> PobierzRezerwacje();
        void DodajRezerwacje(Rezerwacja rezerwacja);
        Klient? ZnajdzKlienta(string email);
        Rezerwacja? CofnijOstatniaRezerwacje();
        List<Seans> SzukajSeansow(string fraza);
        decimal ObliczLacznyUtarg();
        List<(string Tytul, int LiczbaBiletow, decimal Utarg)> PobierzStatystykiFilmow();
        decimal PoliczSredniaCeneBiletu();
    }

    public class SystemKina : ISystemKina
    {
        private readonly List<Seans> seanse;
        private readonly List<Rezerwacja> rezerwacje;
        private readonly Dictionary<string, Klient> klienci;
        private readonly Stack<Rezerwacja> historiaRezerwacji;

        public SystemKina()
        {
            seanse = new List<Seans>
            {
                new Seans(new Film("Diuna: Czesc Druga", 166, 28.00m), "18:00"),
                new Seans(new Film("Matrix", 136, 22.00m), "20:30"),
                new Seans(new Film("Incepcja", 148, 25.00m), "21:15")
            };

            rezerwacje = new List<Rezerwacja>();
            klienci = new Dictionary<string, Klient>();
            historiaRezerwacji = new Stack<Rezerwacja>();
        }

        public List<Seans> PobierzSeanse()
        {
            return seanse;
        }

        public List<Rezerwacja> PobierzRezerwacje()
        {
            return rezerwacje;
        }

        public void DodajRezerwacje(Rezerwacja rezerwacja)
        {
            rezerwacje.Add(rezerwacja);
            historiaRezerwacji.Push(rezerwacja);

            string klucz = Walidator.FormatujEmail(rezerwacja.Klient.Email);
            klienci[klucz] = rezerwacja.Klient;
        }

        public Klient? ZnajdzKlienta(string email)
        {
            string klucz = Walidator.FormatujEmail(email);
            if (klienci.TryGetValue(klucz, out Klient? klient))
            {
                return klient;
            }
            return null;
        }

        public Rezerwacja? CofnijOstatniaRezerwacje()
        {
            if (historiaRezerwacji.Count == 0)
            {
                return null;
            }

            Rezerwacja ostatnia = historiaRezerwacji.Pop();
            rezerwacje.Remove(ostatnia);

            foreach (var bilet in ostatnia.Bilety)
            {
                ostatnia.Seans.ZwolnijMiejsce(bilet.Rzad, bilet.Miejsce);
            }

            return ostatnia;
        }

        public List<Seans> SzukajSeansow(string fraza)
        {
            string szukana = fraza.Trim();
            return seanse
                .Where(s => s.Film.Tytul.Contains(szukana, StringComparison.OrdinalIgnoreCase))
                .OrderBy(s => s.Godzina)
                .ToList();
        }

        public decimal ObliczLacznyUtarg()
        {
            return rezerwacje.Sum(r => r.ObliczLacznaKwote());
        }

        public List<(string Tytul, int LiczbaBiletow, decimal Utarg)> PobierzStatystykiFilmow()
        {
            return rezerwacje
                .GroupBy(r => r.Seans.Film.Tytul)
                .Select(g => (
                    Tytul: g.Key,
                    LiczbaBiletow: g.Sum(r => r.Bilety.Count),
                    Utarg: g.Sum(r => r.ObliczLacznaKwote())
                ))
                .OrderByDescending(x => x.Utarg)
                .ToList();
        }

        public decimal PoliczSredniaCeneBiletu()
        {
            var wszystkieBilety = rezerwacje.SelectMany(r => r.Bilety);
            if (!wszystkieBilety.Any())
            {
                return 0m;
            }
            return wszystkieBilety.Average(b => b.ObliczCene());
        }
    }
}
