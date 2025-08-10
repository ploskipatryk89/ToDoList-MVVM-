using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.helpers;
using ToDoList.models;
using ToDoList.repositories;
using ToDoList.services;

namespace ToDoList.VieModel
{
    public class StronaGlownaViewModel
    {
        private readonly Uzytkownik _uzytkownik;
        private readonly ZadanieService _zadanieService;
        private readonly ZadanieRepository _zadanieRepository;
        public StronaGlownaViewModel(Uzytkownik uzytkownik)
        {
            _uzytkownik = uzytkownik;
            _zadanieRepository = new ZadanieRepository();
            _zadanieService = new ZadanieService(_zadanieRepository, _uzytkownik);
            
        }

        public int LiczbaDzisiejszychZadanUzytkownika
        {
            get => _zadanieService.LiczbaDzisiejszychZadanUzytkownika(_uzytkownik.Id);
        }

        public int LiczbaUkonczonychZadanUzytkownika
        {
            get => _zadanieService.LiczbaZadanUkonczonychUzytkownika(_uzytkownik.Id);
        }

        public int LiczbaZadanDoRealizacji
        {
            get => _zadanieService.LiczbaZadanDoRealizacji(_uzytkownik.Id);
        }
    }
}
