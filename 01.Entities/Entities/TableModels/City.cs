using System;
using Core.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.TableModels
{
    public class City : BaseEntity
    {
        public string Name { get; set; }

        // Navigation
        public ICollection<Ad> Ads { get; set; } = [];
    }
}
