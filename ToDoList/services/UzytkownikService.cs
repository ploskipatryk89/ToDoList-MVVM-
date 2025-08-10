using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.data;
using ToDoList.models;
using ToDoList.repositories;
using ToDoList.validators;



namespace ToDoList.services
{
   public class UzytkownikService
    {
        private readonly UzytkownikRepository _repo;
       
        public string Komunikat {  get; set; }

        public UzytkownikService()
        {
            _repo = new UzytkownikRepository();
            Komunikat = string.Empty;
        }

        public string Zarejestruj(string imie, string nazwisko, string email, string haslo)
        {
            if (!UzytkownikValidator.CzyEmailPoprawny(email) ||
                !UzytkownikValidator.CzyHasloDoRejestracjiJestPoprawne(haslo))
            {
                return "Niepoprawny adres email lub hasło";
            }

            if (_repo.PobierzPoEmailu(email) != null)
            {
                return "Użytkownik o tym adresie email już istnieje";
            }

            var nowyUzytkownik = new Uzytkownik(imie, nazwisko, email, haslo);
            _repo.Dodaj(nowyUzytkownik);

            return "Rejestracja zakończona sukcesem";
        }

        public Uzytkownik? Zaloguj(string email, string haslo)
        {
            var uzytkownik = _repo.PobierzPoEmailu(email);
            if (uzytkownik != null && uzytkownik.Haslo == haslo)
            {
                return uzytkownik;
            }
            return null;
        }
    }
}
