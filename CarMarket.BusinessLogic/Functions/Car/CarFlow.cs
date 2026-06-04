using CarMarket.BusinessLogic.Core.Car;
using CarMarket.BusinessLogic.Interface;
using CarMarket.Domains.Models.Base;
using CarMarket.Domains.Models.Car;

namespace CarMarket.BusinessLogic.Functions.Car
{
    public class CarFlow : CarActions, ICarActions
    {
        public List<CarDto> GetAllCars()
        {
            return FetchAllCars();
        }

        public CarDto? GetCarById(int id)
        {
            return FetchCarById(id);
        }

        public ResponceAction CreateCar(CarCreateDto dto, int userId)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                return new ResponceAction { IsSuccess = false, Message = "Title is required." };

            if (dto.Price <= 0)
                return new ResponceAction { IsSuccess = false, Message = "Price must be greater than zero." };

            if (dto.Year < 1900 || dto.Year > DateTime.UtcNow.Year + 1)
                return new ResponceAction { IsSuccess = false, Message = "Invalid year." };

            var id = PersistCar(dto, userId);
            return new ResponceAction
            {
                IsSuccess = true,
                Message = "Car listing created successfully.",
                Id = id
            };
        }

        public ResponceMsg UpdateCar(int id, CarCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                return new ResponceMsg { IsSuccess = false, Message = "Title is required." };

            var updated = UpdateCarEntity(id, dto);
            return updated
                ? new ResponceMsg { IsSuccess = true, Message = "Car listing updated successfully." }
                : new ResponceMsg { IsSuccess = false, Message = "Car listing not found." };
        }

        public ResponceMsg DeleteCar(int id)
        {
            var removed = RemoveCar(id);
            return removed
                ? new ResponceMsg { IsSuccess = true, Message = "Car listing deleted successfully." }
                : new ResponceMsg { IsSuccess = false, Message = "Car listing not found." };
        }
    }
}
