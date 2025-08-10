using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;



namespace ToDoList.validators
{
    public static class UzytkownikValidator
    {
        public static bool CzyEmailPoprawny(string email)
        {
            string regexEmail = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            return Regex.IsMatch(email, regexEmail);
        }

        public static bool CzyHasloDoRejestracjiJestPoprawne(string haslo)
        {
            string regexWielkaLitera = @"[A-Z]";
            string regexZnakSpecjalny = @"[!@#$%^&*(),.?""{}|<>_\-+=/\\[\]`~]";

            bool zawieraWielkaLitere = Regex.IsMatch(haslo, regexWielkaLitera);
            bool zawieraZnakSpecjalny = Regex.IsMatch(haslo, regexZnakSpecjalny);
            bool odpowiedniaDlugosc = haslo.Length >= 10;

            return zawieraWielkaLitere && zawieraZnakSpecjalny && odpowiedniaDlugosc;
        }


        public static bool CzyNumerTelefonuJestPoprawny(string numerTelefonu)
        {
            bool odpowiedniaDlugosc = numerTelefonu.Length == 9;
            return odpowiedniaDlugosc;
        }

    }
}
