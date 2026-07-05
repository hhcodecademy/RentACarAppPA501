using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RentACarApp.BLL.Services.Interfaces;
using RentACarApp.DAL.Entities;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace RentACarApp.BLL.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(AppUser user, List<string> roles)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            var key = _configuration["TokenOptions:SecretKey"];
            var issuer = _configuration["TokenOptions:Issuer"];
            var audience = _configuration["TokenOptions:Audience"];

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("UserType", user.UserType.ToString())
               }.Concat(roles.Select(role => new Claim(ClaimTypes.Role, role)))),

                Expires = DateTime.UtcNow.AddMinutes(1),

                Issuer = issuer,
                Audience = audience,

                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                    SecurityAlgorithms.HmacSha256)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}
