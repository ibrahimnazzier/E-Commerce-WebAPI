using E_Commerce.Core;
using E_Commerce.Interfaces;
using E_Commerce.Repository;

namespace E_Commerce.Models
{
    public class UnityOfWork : IUnityOfWork
    {
        private readonly ApplicationDbContext _context;
        public ICategoryRepository Categories { get; private set; }

        public UnityOfWork(ApplicationDbContext context, ICategoryRepository categories)
        {
            _context = context;
            Categories = new CategoryRepository(_context);
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public int? Save()
        {
            return _context.SaveChanges();
        }
    }
}
