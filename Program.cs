using System.Collections.Generic;

namespace SystemRezerwacji
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ISystemKina system = new SystemKina();
            IWidok widok = new WidokKonsoli();

            bool dziala = true;

            while (dziala)
            {
                widok.WyczyscEkran();
                widok.WyswietlMenu();
                string wybor = widok.PobierzTekst("\nWybierz opcje: ");

                switch (wybor)
                {
                    case "1":
                        widok.WyswietlRepertuar(system.PobierzSeanse());
                        break;

                    case "2":
                        Seans? sPokaz = WybierzSeans(system.PobierzSeanse(), widok);
                        if (sPokaz != null)
                        {
                            widok.WyswietlSale(sPokaz);
                        }
                        break;

                    case "3":
                        ZarezerwujBilet(system, widok);
                        break;

                    case "4":
                        widok.WyswietlRezerwacje(system.PobierzRezerwacje());
                        break;

                    case "5":
                        SzukajKlienta(system, widok);
                        break;

                    case "6":
                        CofnijRezerwacje(system, widok);
                        break;

                    case "7":
                        SzukajSeansu(system, widok);
                        break;

                    case "8":
                        PokazStatystyki(system, widok);
                        break;

                    case "0":
                        dziala = false;
                        break;

                    default:
                        widok.WyswietlKomunikat("Nieznana opcja.");
                        break;
                }

                if (dziala)
                {
                    widok.CzekajNaKlawisz();
                }
            }
        }

        static Seans? WybierzSeans(List<Seans> seanse, IWidok widok)
        {
            widok.WyswietlRepertuar(seanse);
            if (widok.PobierzLiczbe("\nWybierz numer seansu: ", out int nr) && nr >= 1 && nr <= seanse.Count)
            {
                return seanse[nr - 1];
            }
            widok.WyswietlKomunikat("Nieprawidlowy numer.");
            return null;
        }

        static void ZarezerwujBilet(ISystemKina system, IWidok widok)
        {
            Seans? sRez = WybierzSeans(system.PobierzSeanse(), widok);
            if (sRez == null)
            {
                return;
            }

            widok.WyswietlSale(sRez);

            string suroweImie = widok.PobierzTekst("Podaj imie klienta: ");
            if (!Walidator.CzyPoprawneImie(suroweImie))
            {
                widok.WyswietlKomunikat("\nBlad: Nieprawidlowe imie (min. 2 litery).");
                return;
            }

            string surowyEmail = widok.PobierzTekst("Podaj email klienta: ");
            if (!Walidator.CzyPoprawnyEmail(surowyEmail))
            {
                widok.WyswietlKomunikat("\nBlad: Nieprawidlowy adres email.");
                return;
            }

            string imie = Walidator.FormatujImie(suroweImie);
            string email = Walidator.FormatujEmail(surowyEmail);

            bool okRzad = widok.PobierzLiczbe("Podaj numer rzedu: ", out int rzad);
            bool okMiejsce = widok.PobierzLiczbe("Podaj numer miejsca: ", out int miejsce);

            if (okRzad && okMiejsce && sRez.ZarezerwujMiejsce(rzad, miejsce))
            {
                string typ = widok.PobierzTekst("Wybierz typ biletu (1 - Normalny, 2 - Ulgowy, 3 - Studencki): ");

                Bilet bilet;
                if (typ == "2")
                {
                    bilet = new BiletUlgowy(rzad, miejsce, sRez.Film.CenaBazowa);
                }
                else if (typ == "3")
                {
                    bilet = new BiletStudencki(rzad, miejsce, sRez.Film.CenaBazowa);
                }
                else
                {
                    bilet = new BiletNormalny(rzad, miejsce, sRez.Film.CenaBazowa);
                }

                Klient klient = new Klient(imie, email);
                Rezerwacja rezerwacja = new Rezerwacja(klient, sRez);
                rezerwacja.Bilety.Add(bilet);
                system.DodajRezerwacje(rezerwacja);

                widok.WyswietlKomunikat("\nZarezerwowano pomyslnie:");
                widok.WyswietlKomunikat(bilet.PobierzOpis());
            }
            else
            {
                widok.WyswietlKomunikat("\nBlad: Miejsce jest zajete lub podano zle dane.");
            }
        }

        static void SzukajKlienta(ISystemKina system, IWidok widok)
        {
            string email = widok.PobierzTekst("\nPodaj email klienta: ");
            Klient? klient = system.ZnajdzKlienta(email);

            if (klient != null)
            {
                widok.WyswietlKomunikat($"Znaleziono klienta: {klient.Imie} ({klient.Email})");
            }
            else
            {
                widok.WyswietlKomunikat("Nie znaleziono klienta o podanym adresie email.");
            }
        }

        static void CofnijRezerwacje(ISystemKina system, IWidok widok)
        {
            Rezerwacja? cofnieta = system.CofnijOstatniaRezerwacje();
            if (cofnieta != null)
            {
                widok.WyswietlKomunikat("\nCofnieto ostatnia rezerwacje:");
                widok.WyswietlKomunikat(cofnieta.PobierzOpis());
            }
            else
            {
                widok.WyswietlKomunikat("\nBrak rezerwacji do cofniecia.");
            }
        }

        static void SzukajSeansu(ISystemKina system, IWidok widok)
        {
            string fraza = widok.PobierzTekst("\nPodaj fragment tytulu filmu: ");
            List<Seans> znalezione = system.SzukajSeansow(fraza);
            widok.WyswietlRepertuar(znalezione);
        }

        static void PokazStatystyki(ISystemKina system, IWidok widok)
        {
            decimal utarg = system.ObliczLacznyUtarg();
            decimal srednia = system.PoliczSredniaCeneBiletu();
            var statystyki = system.PobierzStatystykiFilmow();
            widok.WyswietlStatystyki(utarg, srednia, statystyki);
        }
    }
}
