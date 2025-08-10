using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.models;
using ToDoList.data;

namespace ToDoList.repositories
{
   public class UzytkownikRepository
    {
        private readonly ApplicationDbContext _context;

        public UzytkownikRepository()
        {
            _context = new ApplicationDbContext();
        }

        public void Dodaj(Uzytkownik u)
        {
            _context.Uzytkownicy.Add(u);
            _context.SaveChanges(); 
        }

        public void Usun(Uzytkownik u)
        {
            _context.Remove(u);
            _context.SaveChanges();
         
        }

        public Uzytkownik PobierzPoEmailu(string email)
        {
            var uzytkownik = _context.Uzytkownicy.FirstOrDefault(u => u.AdresEmail == email);
            return uzytkownik;
        }

        public List<Uzytkownik> PobierzWszystkichUzytkownikow()
        {
            var wszyscy = _context.Uzytkownicy.ToList();
            return wszyscy;
        }
    }
}
