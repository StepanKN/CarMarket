using CarMarket.Domains.Models.Base;
using CarMarket.Domains.Models.Car;

namespace CarMarket.BusinessLogic.Interface
{
    public interface ICarActions
    {
        List<CarDto> GetAllCars();
        CarDto? GetCarById(int id);
        ResponceAction CreateCar(CarCreateDto dto, int userId);
        ResponceMsg UpdateCar(int id, CarCreateDto dto);
        ResponceMsg DeleteCar(int id);
    }
}
