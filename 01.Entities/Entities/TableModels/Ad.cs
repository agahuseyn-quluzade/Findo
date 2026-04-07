using Core.Entities;
using Entities.TableModels.Membership;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.TableModels
{
    public class Ad : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public int CityId { get; set; }
        public City City { get; set; }

        [ForeignKey(nameof(User))]
        public int UserId { get; set; }
        public AppUser User { get; set; }

        public ICollection<AdImage> AdImages { get; set; } = [];
        public ICollection<Favorite> Favorites { get; set; } = [];
        public ICollection<Report> Reports { get; set; } = [];

        public bool IsApproved { get; set; } = false;

        public bool IsActive { get; set; }
    }
}
