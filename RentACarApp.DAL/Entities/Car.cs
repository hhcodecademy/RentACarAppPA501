using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentACarApp.DAL.Entities
{
    public class Car : BaseEntity   
    {
        public string LicensePlate { get; set; } = string.Empty;
        public int CarModelId { get; set; }
        public CarModel CarModel { get; set; } = null!;
        public decimal DailyRentalPrice { get; set; }
        public bool IsAvailable { get; set; } = true;

    }
}
