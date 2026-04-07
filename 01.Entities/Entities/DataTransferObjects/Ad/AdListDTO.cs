using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DataTransferObjects.Ad
{
    public class AdListDTO
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string CityName { get; set; }
        public string CategoryName { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set; }

        public string ProfileImage { get; set; }


    }
}

