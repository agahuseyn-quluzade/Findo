using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DataTransferObjects.Category
{
    public class CategoryAddDTO
    {
        public string Name { get; set; }
        public int? ParentId { get; set; }
    }
}

