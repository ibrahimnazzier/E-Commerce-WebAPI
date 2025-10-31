using E_Commerce.Interfaces;
using E_Commerce.Models;

namespace E_Commerce.Repository
{
    public class CategoryRepository : Repository<Category>,ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context) :base(context) 
        { }
    }
}
