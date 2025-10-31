using E_Commerce.Constant;
using E_Commerce.Interfaces;
using E_Commerce.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
namespace E_Commerce.Repository
{
    public class Repository<T>  : IRepository<T> where T : class
    {
            protected ApplicationDbContext _context;

            public Repository(ApplicationDbContext context)
            {
                _context = context;
            }

            public IEnumerable<T> GetAll()
            {
                return _context.Set<T>().ToList();
            }

            public async Task<IEnumerable<T>> GetAllAsync()
            {
                return await _context.Set<T>().ToListAsync();
            }

            public T GetByID(int id)
            {
                return _context.Set<T>().Find(id);
            }

            public async Task<T> GetByIdAsync(int id)
            {
                return await _context.Set<T>().FindAsync(id);
            }

            public T Find(Expression<Func<T, bool>> expression, string[]? includes = null)
            {
                IQueryable<T> query = _context.Set<T>();

                if (includes != null)
                    foreach (var incluse in includes)
                        query = query.Include(incluse);

                return query.SingleOrDefault(expression);
            }

            public async Task<T> FindAsync(Expression<Func<T, bool>> expression, string[]? includes = null)
            {
                IQueryable<T> query = _context.Set<T>();

                if (includes != null)
                    foreach (var incluse in includes)
                        query = query.Include(incluse);

                return await query.SingleOrDefaultAsync(expression);
            }

            public IEnumerable<T> FindAll(Expression<Func<T, bool>> expression, string[]? includes = null)
            {
                IQueryable<T> query = _context.Set<T>();

                if (includes != null)
                    foreach (var include in includes)
                        query = query.Include(include);

                return query.Where(expression).ToList();
            }

            public IEnumerable<T> FindAll(Expression<Func<T, bool>> expression, int skip, int take)
            {
                return _context.Set<T>().Where(expression).Skip(skip).Take(take).ToList();
            }

            public IEnumerable<T> FindAll(Expression<Func<T, bool>> expression, int? skip, int? take,
                Expression<Func<T, object>> orderBy = null, string orderByDirection = OrderBy.Ascending)
            {
                IQueryable<T> query = _context.Set<T>().Where(expression);

                if (skip.HasValue)
                    query = query.Skip(skip.Value);

                if (take.HasValue)
                    query = query.Take(take.Value);

                if (orderBy != null)
                {
                    if (orderByDirection == OrderBy.Ascending)
                        query = query.OrderBy(orderBy);
                    else
                        query = query.OrderByDescending(orderBy);
                }

                return query.ToList();
            }

            public async Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> expression, string[] includes = null)
            {
                IQueryable<T> query = _context.Set<T>();

                if (includes != null)
                    foreach (var include in includes)
                        query = query.Include(include);

                return await query.Where(expression).ToListAsync();
            }

            public async Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> expression, int take, int skip)
            {
                return await _context.Set<T>().Where(expression).Skip(skip).Take(take).ToListAsync();
            }

            public async Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> expression, int? take, int? skip,
                Expression<Func<T, object>> orderBy = null, string orderByDirection = OrderBy.Ascending)
            {
                IQueryable<T> query = _context.Set<T>().Where(expression);

                if (take.HasValue)
                    query = query.Take(take.Value);

                if (skip.HasValue)
                    query = query.Skip(skip.Value);

                if (orderBy != null)
                {
                    if (orderByDirection == OrderBy.Ascending)
                        query = query.OrderBy(orderBy);
                    else
                        query = query.OrderByDescending(orderBy);
                }

                return await query.ToListAsync();
            }

            public T Add(T entity)
            {
                _context.Set<T>().Add(entity);
                return entity;
            }

            public async Task<T> AddAsync(T entity)
            {
                await _context.Set<T>().AddAsync(entity);
                return entity;
            }

            public IEnumerable<T> AddRange(IEnumerable<T> entities)
            {
                _context.Set<T>().AddRange(entities);
                return entities;
            }

            public async Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities)
            {
                await _context.Set<T>().AddRangeAsync(entities);
                return entities;
            }

            public T Update(T entity)
            {
                _context.Update(entity);
                return entity;
            }

            public void Delete(T entity)
            {
                _context.Set<T>().Remove(entity);
            }

            public void DeleteRange(IEnumerable<T> entities)
            {
                _context.Set<T>().RemoveRange(entities);
            }

            public void Attach(T entity)
            {
                _context.Set<T>().Attach(entity);
            }

            public void AttachRange(IEnumerable<T> entities)
            {
                _context.Set<T>().AttachRange(entities);
            }

            public int Count()
            {
                return _context.Set<T>().Count();
            }

            public int Count(Expression<Func<T, bool>> expression)
            {
                return _context.Set<T>().Count(expression);
            }

            public async Task<int> CountAsync()
            {
                return await _context.Set<T>().CountAsync();
            }

            public async Task<int> CountAsync(Expression<Func<T, bool>> expression)
            {
                return await _context.Set<T>().CountAsync(expression);
            }


    }

    }

