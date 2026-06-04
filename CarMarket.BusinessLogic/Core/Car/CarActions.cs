using AutoMapper;
using CarMarket.BusinessLogic.Mapping;
using CarMarket.DataAccess.Context;
using CarMarket.Domains.Entities.Car;
using CarMarket.Domains.Models.Car;
using Microsoft.EntityFrameworkCore;

namespace CarMarket.BusinessLogic.Core.Car
{
    public class CarActions
    {
        private readonly IMapper _mapper = new MapperConfiguration(cfg =>
            cfg.AddProfile<MappingProfile>()).CreateMapper();

        internal List<CarDto> FetchAllCars()
        {
            using var db = new CarContext();
            var cars = db.Cars
                .Where(c => c.IsActive)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();
            return _mapper.Map<List<CarDto>>(cars);
        }

        internal CarDto? FetchCarById(int id)
        {
            using var db = new CarContext();
            var car = db.Cars.FirstOrDefault(c => c.Id == id);
            return car == null ? null : _mapper.Map<CarDto>(car);
        }

        internal int PersistCar(CarCreateDto dto, int userId)
        {
            var entity = _mapper.Map<CarData>(dto);
            entity.UserId = userId;
            entity.IsActive = true;
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;

            using var db = new CarContext();
            db.Cars.Add(entity);
            db.SaveChanges();
            return entity.Id;
        }

        internal bool UpdateCarEntity(int id, CarCreateDto dto)
        {
            using var db = new CarContext();
            var car = db.Cars.FirstOrDefault(c => c.Id == id);
            if (car == null) return false;

            _mapper.Map(dto, car);
            car.UpdatedAt = DateTime.UtcNow;

            db.Entry(car).State = EntityState.Modified;
            db.SaveChanges();
            return true;
        }

        internal bool RemoveCar(int id)
        {
            using var db = new CarContext();
            var car = db.Cars.FirstOrDefault(c => c.Id == id);
            if (car == null) return false;

            car.IsActive = false;
            car.UpdatedAt = DateTime.UtcNow;
            db.Entry(car).State = EntityState.Modified;
            db.SaveChanges();
            return true;
        }
    }
}
