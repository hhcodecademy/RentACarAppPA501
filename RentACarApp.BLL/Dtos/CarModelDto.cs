using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentACarApp.BLL.Dtos
{
    public record CarModelDto : BaseDto
    {
        public string Name { get; set; } = string.Empty;
        public int BrandId { get; set; }
    
    }
}
