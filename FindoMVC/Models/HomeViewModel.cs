using Entities.DataTransferObjects.Ad;
using Entities.DataTransferObjects.Category;

namespace FindoMVC.Models
{
    public class HomeViewModel
    {
        public List<CategoryListDTO> Categories { get; set; } = new();
        public List<AdListDTO> LatestAds { get; set; } = new();
        public List<AdListDTO> FeaturedAds { get; set; } = new();
        public int TotalAds { get; set; }
        public int TotalCategories { get; set; }
        public int TotalUsers { get; set; }
    }
}