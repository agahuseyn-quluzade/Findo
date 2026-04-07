using Core.DataAccess.Concrete;
using DAL.Abstract;
using DAL.Database;
using Entities.TableModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Concrete
{
    public class CategoryDal : BaseRepository<Category, ApplicationDbContext>, ICategoryDal
    {
        private readonly ApplicationDbContext _Context;

        public CategoryDal(ApplicationDbContext context) : base(context)
        {
            _Context = context;
        }

        // CategoryManager.Delete() tərəfindən çağrılır
        // Soft delete filtri ilə aktiv kateqoriyası tapır
        public Category GetById(int id)
        {
            return _context.Categories
                .FirstOrDefault(c => c.Id == id && c.Deleted == 0);
        }

        public List<Category> GetWithSubCategories()
        {
            return _context.Categories
                .Include(c => c.SubCategories)
                .Where(c => c.Deleted == 0)
                .ToList();
        }
    }
}
