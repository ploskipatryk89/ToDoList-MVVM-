using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList.models
{
    public class Uzytkownik
    {
        public int Id { get; set; }
        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public string? NumerTelefonu { get; set; }
        public string AdresEmail { get; set; }
        public string Haslo { get; set; }
        public int? IdAdres { get; set; }           // <-- TO DODAJ
        public Adres? Adres { get; set; }

        public Uzytkownik(string imie, string nazwisko, string numerTelefonu, string adresEmail, string haslo, Adres adres)
        {
            Imie = imie;
            Nazwisko = nazwisko;
            NumerTelefonu = numerTelefonu;
            AdresEmail = adresEmail;
            Haslo = haslo;
            Adres = adres;
        }

        public Uzytkownik(string imie, string nazwisko, string adresEmail, string haslo)
        {
            Imie = imie;
            Nazwisko = nazwisko;
            AdresEmail = adresEmail;
            Haslo = haslo;
        }

        public string PelnaNazwa{
            get
            {
                return Imie + " " + Nazwisko;
            }
          
            }
    }
}
