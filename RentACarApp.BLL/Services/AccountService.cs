using Microsoft.AspNetCore.Identity;
using RentACarApp.BLL.Dtos;
using RentACarApp.BLL.Services.Interfaces;
using RentACarApp.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentACarApp.BLL.Services
{
    public class AccountService : IAccountService
    {
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly UserManager<AppUser> _userManager;


        public AccountService(SignInManager<AppUser> signInManager, ITokenService tokenService, UserManager<AppUser> userManager)
        {
            _signInManager = signInManager;
            _tokenService = tokenService;
            _userManager = userManager;
        }

        public async Task<string> LoginAsync(SignInDto dto)
        {
            var result = await _signInManager.PasswordSignInAsync(dto.Username, dto.Password, false, false);
            var token = string.Empty;
            if (result.Succeeded)
            {
                var user = await _signInManager.UserManager.FindByNameAsync(dto.Username);
                if (user != null)
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    token = _tokenService.GenerateToken(user, roles.ToList());
                }

          
            }
            return token;
        }

        public Task RegisterAsync(string username, string password)
        {
            throw new NotImplementedException();
        }
    }
}
