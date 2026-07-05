using AutoMapper;
using RentACarApp.BLL.Dtos;
using RentACarApp.BLL.Services.Interfaces;
using RentACarApp.DAL.Entities;
using RentACarApp.DAL.Repositories.Interfaces;

namespace RentACarApp.BLL.Services;

public class CarService : ICarService
{
    private readonly IGenericRepository<Car> _carRepository;
    private readonly IMapper _mapper;
    public CarService(IGenericRepository<Car> carRepository, IMapper mapper)
    {
        _carRepository = carRepository;
        _mapper = mapper;
    }

    public async Task AddCarAsync(CarDto car)
    {
        var carEntity = _mapper.Map<Car>(car);
        await _carRepository.AddAsync(carEntity);
    }

    public async Task DeleteCarAsync(int id)
    {
        await _carRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<CarDto>> GetAllCarsAsync()
    {
        var carEntities = await _carRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<CarDto>>(carEntities);
    }

    public async Task<CarDto> GetCarByIdAsync(int id)
    {
        var carEntity = await _carRepository.GetByIdAsync(id);
        return _mapper.Map<CarDto>(carEntity);
    }

    public async Task UpdateCarAsync(int id, CarDto car)
    {
        var carEntity = _mapper.Map<Car>(car);
        await _carRepository.UpdateAsync(id, carEntity);
    }
}
