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
    public class Report : BaseEntity
    {
     
        public   string Reason { get; set; }

        [ForeignKey(nameof(Ad))]
        public int AdId { get; set; }
        public Ad Ad { get; set; }

        [ForeignKey(nameof(User))]
        public int UserId { get; set; } = 0;
        public AppUser User { get; set; }
    }
}