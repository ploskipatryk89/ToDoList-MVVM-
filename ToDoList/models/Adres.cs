using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList.models
{
    public class Adres
    {
        public int Id { get; set; }
        public string KodPocztowy {  get; set; }
        public string Ulica { get; set; }
        public string Miasto { get; set; }
        public string NumerDomu {  get; set; }
        public string? NumerMieszkania { get; set; }

        public Adres(string kodPocztowy, string ulica, string miasto, string numerDomu, string? numerMieszkania)
        {
            KodPocztowy = kodPocztowy;
            Ulica = ulica;
            Miasto = miasto;
            NumerDomu = numerDomu;
            NumerMieszkania = numerMieszkania;
        }
    }
}
