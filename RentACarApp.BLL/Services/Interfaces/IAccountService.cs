using RentACarApp.BLL.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentACarApp.BLL.Services.Interfaces
{
    public interface IAccountService
    {
        Task RegisterAsync(string username, string password);
        Task<string> LoginAsync(SignInDto dto);
    }
}
