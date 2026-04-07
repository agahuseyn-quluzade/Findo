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
    public class Favorite : BaseEntity
    {
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }
        public AppUser User { get; set; }

        [ForeignKey(nameof(Ad))]
        public int AdId { get; set; }
        public Ad Ad { get; set; }
    }
}