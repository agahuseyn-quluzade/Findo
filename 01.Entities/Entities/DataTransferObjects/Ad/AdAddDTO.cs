using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Entities.DataTransferObjects.Ad
{
    public class AdAddDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public int CityId { get; set; }
        public int UserId { get; set; }

       
    }
}
