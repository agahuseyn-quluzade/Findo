using Entities.DataTransferObjects.Admin;

namespace FindoMVC.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalAds { get; set; }
        public int PendingAds { get; set; }
        public int ActiveAds { get; set; }
        public int TotalUsers { get; set; }
        public int TotalCategories { get; set; }
        public int TotalReports { get; set; }
        public List<AdminAdListDTO> RecentAds { get; set; } = new();
        public List<AdminUserDTO> RecentUsers { get; set; } = new();
        public Dictionary<string, int> AdsByCategory { get; set; } = new();
        public Dictionary<string, int> AdsByCity { get; set; } = new();
    }
}

