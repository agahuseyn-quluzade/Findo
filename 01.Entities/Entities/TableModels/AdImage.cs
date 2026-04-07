using System;
using Core.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.TableModels
{
    public class AdImage : BaseEntity
    {
        public string ImageUrl { get; set; }

        public int AdId { get; set; }
        public Ad Ad { get; set; }
    }
}