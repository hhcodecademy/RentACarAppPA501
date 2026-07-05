using AutoMapper;
using RentACarApp.BLL.Dtos;
using RentACarApp.BLL.Services.Interfaces;
using RentACarApp.DAL.Entities;
using RentACarApp.DAL.Repositories.Interfaces;

namespace RentACarApp.BLL.Services
{
    public class BrandService : IBrandService
    {
        private readonly IGenericRepository<Brand> _brandRepository;
        private readonly IMapper _mapper;

        public BrandService(IGenericRepository<Brand> brandRepository, IMapper mapper)
        {
            _brandRepository = brandRepository;
            _mapper = mapper;
        }

        public async Task AddBrandAsync(BrandDto brandDto)
        {
           var entity = _mapper.Map<Brand>(brandDto);
           await _brandRepository.AddAsync(entity);
        }

        public async Task DeleteBrandAsync(int id)
        {
            await _brandRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<BrandDto>> GetAllBrandsAsync()
        {
            var entities = await _brandRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<BrandDto>>(entities);
        }

        public async Task<BrandDto> GetBrandByIdAsync(int id)
        {
            var entity = await _brandRepository.GetByIdAsync(id);
            return _mapper.Map<BrandDto>(entity);
        }

        public async Task UpdateBrandAsync(int id, BrandDto brandDto)
        {
            var entity = _mapper.Map<Brand>(brandDto);
            await _brandRepository.UpdateAsync(id, entity);
        }
    }
}
