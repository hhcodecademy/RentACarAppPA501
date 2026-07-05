using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentACarApp.BLL.Dtos
{
    public record CarDto : BaseDto
    {
        public string LicensePlate { get; set; } = string.Empty;
        public int CarModelId { get; set; }
        public decimal DailyRentalPrice { get; set; }
        public bool IsAvailable { get; set; } = true;
    }
}
