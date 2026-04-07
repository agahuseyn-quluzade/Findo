using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DataTransferObjects.Favorite
{
    public class FavoriteAddDTO
    {
        public int UserId { get; set; }
        public int AdId { get; set; }
    }
}
