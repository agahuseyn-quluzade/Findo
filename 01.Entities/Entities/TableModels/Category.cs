using System;
using Core.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.TableModels
{
    public class Category : BaseEntity
    {
        
        public string Name { get; set; }

        public int? ParentId { get; set; }
        public Category Parent { get; set; }

        // Navigation
        public ICollection<Category> SubCategories { get; set; } = [];
        public ICollection<Ad> Ads { get; set; } = [];
    }
}