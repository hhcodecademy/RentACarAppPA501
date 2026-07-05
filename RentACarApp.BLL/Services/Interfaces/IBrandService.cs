using RentACarApp.BLL.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentACarApp.BLL.Services.Interfaces
{
    public interface IBrandService
    {
        Task<IEnumerable<BrandDto>> GetAllBrandsAsync();
        Task<BrandDto> GetBrandByIdAsync(int id);
        Task AddBrandAsync(BrandDto brandDto);
        Task UpdateBrandAsync(int id, BrandDto brandDto);
        Task DeleteBrandAsync(int id);
    }
}
