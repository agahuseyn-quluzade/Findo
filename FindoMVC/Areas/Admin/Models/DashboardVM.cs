using Entities.TableModels;

namespace FindoMVC.Areas.Admin.ViewModels
{
    public class DashboardVM
    {
        public int TotalAds { get; set; }
        public int TotalUsers { get; set; }
        public int TotalFavorites { get; set; }
        public int TotalReports { get; set; }

        public List<Ad> LatestAds { get; set; }

        public List<string> CategoryNames { get; set; }
        public List<int> AdsPerCategory { get; set; }

        public List<string> FavoriteAdTitles { get; set; }
        public List<int> FavoriteCounts { get; set; }
    }
}
