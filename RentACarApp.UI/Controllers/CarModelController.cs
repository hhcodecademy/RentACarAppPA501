using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RentACarApp.BLL.Dtos;
using RentACarApp.BLL.Services.Interfaces;

namespace RentACarApp.UI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarModelController : ControllerBase
    {
        private readonly ICarModelService _carModelService;

        public CarModelController(ICarModelService carModelService)
        {
            _carModelService = carModelService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCarModels()
        {
            var carModels = await _carModelService.GetAllCarAsync();
            return Ok(carModels);
        }
        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetCarModelById(int id)
        {
            var carModel = await _carModelService.GetCarByIdAsync(id);
            if (carModel == null)
            {
                return NotFound();
            }
            return Ok(carModel);
        }
        [HttpPost]
        public async Task<IActionResult> AddCarModel([FromBody] CarModelDto carModelDto)
        {
            await _carModelService.AddCarAsync(carModelDto);
            return CreatedAtAction(nameof(GetCarModelById), new { id = carModelDto.Id }, carModelDto);
        }
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateCarModel(int id, [FromBody] CarModelDto carModelDto)
        {
            await _carModelService.UpdateCarAsync(id, carModelDto);
            return NoContent();
        }
        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteCarModel(int id)
        {
            await _carModelService.DeleteCarAsync(id);
            return NoContent();
        }

    }
}
