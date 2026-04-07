using Entities.TableModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Seeds
{
    public static class CitySeed
    {
        public static void Seed(ModelBuilder builder)
        {
            builder.Entity<City>().HasData(
                new City { Id = 1, Name = "Baku" },
                new City { Id = 2, Name = "Ganja" }
            );
        }
    }
}
