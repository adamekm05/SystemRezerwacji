using System.Text.RegularExpressions;

namespace SystemRezerwacji
{
    public static class Walidator
    {
        private static readonly Regex WzorzecEmail = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        private static readonly Regex WzorzecImie = new Regex(@"^[a-zA-ZąćęłńóśźżĄĆĘŁŃÓŚŹŻ]{2,}$");

        public static bool CzyPoprawnyEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }
            return WzorzecEmail.IsMatch(email.Trim());
        }

        public static bool CzyPoprawneImie(string imie)
        {
            if (string.IsNullOrWhiteSpace(imie))
            {
                return false;
            }
            return WzorzecImie.IsMatch(imie.Trim());
        }

        public static string FormatujImie(string imie)
        {
            string wyczyszczone = imie.Trim();
            if (wyczyszczone.Length == 0)
            {
                return "";
            }
            return char.ToUpper(wyczyszczone[0]) + wyczyszczone.Substring(1).ToLower();
        }

        public static string FormatujEmail(string email)
        {
            return email.Trim().ToLower();
        }
    }
}
