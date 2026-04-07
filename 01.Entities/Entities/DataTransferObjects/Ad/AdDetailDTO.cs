using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DataTransferObjects.Ad
{
    public class AdDetailDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string CityName { get; set; }
        public string CategoryName { get; set; }
        public string UserFullName { get; set; }
        public List<string> Images { get; set; }
        public int CategoryId { get; set; }
        public int CityId { get; set; }
        

    }
}
