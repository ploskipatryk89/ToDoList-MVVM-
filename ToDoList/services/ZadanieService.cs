using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.data;
using ToDoList.models;
using ToDoList.repositories;

namespace ToDoList.services
{
    public class ZadanieService
    {
        private readonly ZadanieRepository _repository;
        private Uzytkownik _uzytkownik;
     

        public ZadanieService(ZadanieRepository repository, Uzytkownik uzytkownik)
        {
            _repository = repository;
            _uzytkownik = uzytkownik;


        }

        public int LiczbaZadanDoRealizacji(int idUzytkownika)
        {
            var wszystkieZadania = _repository.PobierzWszystkieZadaniaUzytkownika(idUzytkownika);

            var zadaniaDoRealizacji = wszystkieZadania
                .Where(z => z.Status == Status.NIE_ROZPOCZETE || z.Status == Status.W_TRAKCIE);

            return zadaniaDoRealizacji.Count();
        }


        public int LiczbaDzisiejszychZadanUzytkownika(int idUzytkownika)
        {
            var dzisiejsze = _repository.PobierzDzisiejszeZadaniaUzytkownika(idUzytkownika);
            return dzisiejsze.Count;
        }

        public int LiczbaZadanUkonczonychUzytkownika(int idUzytkownika)
        {
            var ukonczone = _repository.PobierzZadaniaUkonczoneUzytkownika(idUzytkownika);
            return ukonczone.Count;
        }

        public Zadanie DodajZadanieUzytkownika(string tytul, DateTime terminRealizacji, Priorytet priorytet, string krotkiOpis, string szczegolowyOpis, int idUzytkownika)
        {
            var zadanie = new Zadanie
            {
                Tytul = tytul,
                TerminRealizacji = terminRealizacji,
                Priorytet = priorytet,
                KrotkiOpis = krotkiOpis,
                SzczegolowyOpis = szczegolowyOpis,
                WlascicielId = idUzytkownika,
                DataDodania = DateTime.Now,
                Status = Status.NIE_ROZPOCZETE // lub inny domyślny status
            };

            _repository.Dodaj(zadanie);
        // jeśli masz taką metodę, aby zapisać do bazy

            return zadanie; // zwracamy pełny obiekt ze wstawionym Id
        }


        public void UsunZadanie(int id)
        {
            var zadanie = _repository.PobierzPoId(id);
            if (zadanie != null)
            {
                _repository.Usun(zadanie);

            }



        }
    }
}
