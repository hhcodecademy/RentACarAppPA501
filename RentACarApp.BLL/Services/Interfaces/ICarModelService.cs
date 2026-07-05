using RentACarApp.BLL.Dtos;

namespace RentACarApp.BLL.Services.Interfaces;

public interface ICarModelService
{
    Task<IEnumerable<CarModelDto>> GetAllCarAsync();
    Task<CarModelDto> GetCarByIdAsync(int id);
    Task AddCarAsync(CarModelDto car);
    Task UpdateCarAsync(int id, CarModelDto car);
    Task DeleteCarAsync(int id);  
}
