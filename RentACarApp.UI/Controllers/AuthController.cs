using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RentACarApp.BLL.Dtos;
using RentACarApp.BLL.Services.Interfaces;

namespace RentACarApp.UI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AuthController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] SignInDto request)
        {
            var result = await _accountService.LoginAsync(request);
            return Ok(result);

        }
    }
}
