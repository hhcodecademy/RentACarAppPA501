using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentACarApp.DAL.Entities
{
    public class AppUser : IdentityUser<int>
    {
        public int UserType { get; set; }
    }
}
