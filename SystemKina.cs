using System.Collections.Generic;

namespace SystemRezerwacji
{
    public interface ISystemKina
    {
        List<Seans> PobierzSeanse();
        List<Rezerwacja> PobierzRezerwacje();
        void DodajRezerwacje(Rezerwacja rezerwacja);
        Klient? ZnajdzKlienta(string email);
        Rezerwacja? CofnijOstatniaRezerwacje();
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
    }
}
