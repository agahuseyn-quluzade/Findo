using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace Entities.TableModels.Membership
{
    public class AppUser : IdentityUser<int>
    {
        public string FullName { get; set; } = string.Empty;

        public ICollection<Ad> Ads { get; set; } = new List<Ad>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public ICollection<Report> Reports { get; set; } = new HashSet<Report>();
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string City { get; set; } = "Bakı";
        public string Password { get; set; } = string.Empty; // Default dəyər

        public string? ProfileImage { get; set; }

    }
}
