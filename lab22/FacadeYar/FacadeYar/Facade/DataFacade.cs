using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FacadeYar.Models;
using FacadeYar.Repositories;

namespace FacadeYar.Facade
{
    public class DataFacade
    {
        private readonly CarRepository _cars = new();
        private readonly InstrumentRepository _instruments = new();

        public List<Car> GetCars() => _cars.GetAll();
        public List<Instrument> GetInstruments() => _instruments.GetAll();

        public void AddCar(Car car) => _cars.Add(car);
        public void AddInstrument(Instrument i) => _instruments.Add(i);
        public void AddCarWithInstrument(Car car, Instrument instrument)
        {
            _cars.Add(car);
            _instruments.Add(instrument);
        }
    }
}
