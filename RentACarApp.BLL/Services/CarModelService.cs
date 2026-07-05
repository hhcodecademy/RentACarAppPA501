using AutoMapper;
using RentACarApp.BLL.Dtos;
using RentACarApp.BLL.Services.Interfaces;
using RentACarApp.DAL.Entities;
using RentACarApp.DAL.Repositories.Interfaces;

namespace RentACarApp.BLL.Services;

public class CarModelService : ICarModelService
{

    private readonly IGenericRepository<CarModel> _carModelRepository;
    private readonly IMapper _mapper;
    public CarModelService(IGenericRepository<CarModel> carModelRepository, IMapper mapper)
    {
        _carModelRepository = carModelRepository;
        _mapper = mapper;
    }
    public async Task AddCarAsync(CarModelDto car)
    {
        var carEntity = _mapper.Map<CarModel>(car);
        await _carModelRepository.AddAsync(carEntity);
    }

    public async Task DeleteCarAsync(int id)
    {
        await _carModelRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<CarModelDto>> GetAllCarAsync()
    {
        var carEntities = await _carModelRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<CarModelDto>>(carEntities);
    }

    public async Task<CarModelDto> GetCarByIdAsync(int id)
    {
        var carEntity = await _carModelRepository.GetByIdAsync(id);
        return _mapper.Map<CarModelDto>(carEntity);
    }

    public async Task UpdateCarAsync(int id, CarModelDto car)
    {
        var carEntity = _mapper.Map<CarModel>(car);
        await _carModelRepository.UpdateAsync(id, carEntity);
    }
}
