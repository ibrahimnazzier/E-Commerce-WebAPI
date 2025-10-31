using System.Linq.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Constant;

namespace E_Commerce.Interfaces
{
    public interface IRepository<T> where T : class
    {
        T GetByID(int id);
        IEnumerable<T> GetAll();

        Task<IEnumerable<T>> GetAllAsync();

        T Find(Expression<Func<T, bool>> expression, string[] includes = null);

        Task<T> FindAsync(Expression<Func<T, bool>> exception, string[] includes = null);

        IEnumerable<T> FindAll(Expression<Func<T, bool>> expression , string[] includes = null);
        IEnumerable<T> FindAll(Expression<Func<T, bool>> expression, int take, int skip);

        IEnumerable<T> FindAll(Expression<Func<T, bool>> expression,
            int? take,
            int? skip,
            Expression<Func<T, object>> orderBy = null, string orderByDirection = OrderBy.Ascending);

        Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> expression, string[] includes = null);

        // for pagination 
        Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> expression, int skip, int take);

        //for pagination with ordering
        Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> expression,
            int? take,
            int? skip,
            Expression<Func<T, object>> orderBy = null,  string orderByDirection = OrderBy.Ascending);

        T Add(T entity);
        Task<T> AddAsync(T entity);
        IEnumerable<T> AddRange(IEnumerable<T> entities);
        Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities);
        T Update(T entity);
        void Delete(T entity);
        void DeleteRange(IEnumerable<T> entities);
        void Attach(T entity);
        void AttachRange(IEnumerable<T> entities);
        int Count();
        int Count(Expression<Func<T, bool>> expression);
        Task<int> CountAsync();
        Task<int> CountAsync(Expression<Func<T, bool>> expression);

    }
}
