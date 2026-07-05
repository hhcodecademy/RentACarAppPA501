using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RentACarApp.DAL.Entities;

namespace RentACarApp.DAL.Data
{
    public class CarDbContext : IdentityDbContext<AppUser, AppRole, int>
    {
        public CarDbContext(DbContextOptions<CarDbContext> options) : base(options)
        {
        }
        public DbSet<Employee> Employees { get; set; } = null!;
        public DbSet<Brand> Brands { get; set; } = null!;
        public DbSet<CarModel> CarModels { get; set; } = null!;
        public DbSet<Car> Cars { get; set; } = null!;
    }
}
