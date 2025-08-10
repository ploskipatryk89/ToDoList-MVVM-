using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.data;
using ToDoList.models;

namespace ToDoList.repositories
{
   public class ZadanieRepository
    {
        private readonly ApplicationDbContext _context;

        public ZadanieRepository()
        {
            _context = new ApplicationDbContext();
        }

        public void Dodaj(Zadanie zadanie)
        {
            _context.Zadania.Add(zadanie);
            _context.SaveChanges();
        }

        public void Usun(Zadanie zadanie)
        {
            _context.Zadania.Remove(zadanie);
            _context.SaveChanges();
        }

        public Zadanie PobierzPoId(int id)
        {
            var zadaniePoId = _context.Zadania.FirstOrDefault(z=>z.Id == id);
            return zadaniePoId;
        }

        public List<Zadanie> PobierzWszystkieZadaniaUzytkownika(int id)
        {
            var wszystkieZadaniaUzytkownika = _context.Zadania
                .Where(z=>z.WlascicielId == id)
                .ToList();
            return wszystkieZadaniaUzytkownika;
        }

        public List<Zadanie> PobierzDzisiejszeZadaniaUzytkownika(int idUzytkownika)
        {
            DateTime dzis = DateTime.Today;

            return _context.Zadania
                .Where(z => z.WlascicielId == idUzytkownika && z.TerminRealizacji.Date == dzis)
                .ToList();
        }

        public List<Zadanie> PobierzZadaniaUkonczoneUzytkownika(int idUzytkownika)
        {
            return _context.Zadania
           .Where(z => z.WlascicielId == idUzytkownika && z.Status == Status.UKONCZONE)
           .ToList();
        }

      

    }
}
