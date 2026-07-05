using RentACarApp.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentACarApp.BLL.Services.Interfaces
{
    public interface ITokenService
    {
       public string GenerateToken(AppUser user, List<string> roles);
    }
}
