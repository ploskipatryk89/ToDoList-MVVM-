using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList.models
{
   public class Zadanie
    {
        public int Id { get; set; }
        public string Tytul {  get; set; }
        public string? KrotkiOpis { get; set; }
        public string? SzczegolowyOpis { get; set; }
        public DateTime DataDodania { get; set; }
        public DateTime TerminRealizacji { get; set; }
        public Status Status { get; set; }
        public Priorytet Priorytet { get; set; }
        public int WlascicielId { get; set; }
     

        public Zadanie(string tytul, string krotkiOpis, string szczegolowyOpis, DateTime dataRelizacji, Priorytet priorytet, int UzytkownikId )
        {
           this.Tytul = tytul;
            this.KrotkiOpis = krotkiOpis;
           this.SzczegolowyOpis = szczegolowyOpis;
            this.DataDodania = DateTime.Now;
            this.TerminRealizacji = dataRelizacji;
            this.Status = Status.NIE_ROZPOCZETE;
            this.Priorytet = priorytet;

            this.WlascicielId = UzytkownikId;
           
        }

        public Zadanie()
        {
        }
    }
}
