using Microsoft.EntityFrameworkCore;
using OMS_Application.Common;
using OMS_Application.DTO;
using OMS_Application.Interface;
using OMS_Domain.Entities.Base;
using OMS_Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly DbSet<T> _dbSet;
        public Repository(AppDbContext context)
        {
            _dbSet = context.Set<T>();
        }
        public async Task AddAsync(T entity)
        {
           await _dbSet.AddAsync(entity);
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);  
        }

        public async Task<PagedResponse<T>> GetPagedAsync(PagedRequest pagedRequest, Expression<Func<T, bool>>? filter = null) 
        {
            var query = _dbSet.AsNoTracking();

            if(filter != null)
                query = query.Where(filter);

            var totalCount = await query.CountAsync();
            
            query = query.OrderBy(e=> e.Id);
            var item = await query
                .Skip((pagedRequest.Page - 1) * pagedRequest.PageSize)
                .Take(pagedRequest.PageSize).ToListAsync();

            return new PagedResponse<T>
            {
                Items = item,
                TotalCount = totalCount,
                Page = pagedRequest.Page,
                PageSize = pagedRequest.PageSize,
            };

               
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }
        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(predicate, cancellationToken);
        }

        public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(predicate, cancellationToken);
        }

        public async Task<List<T>> ListAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        public async Task<T?> GetByIdWithIncludesAsync(int id, Func<IQueryable<T>, IQueryable<T>>? include = null)
        {
            IQueryable<T> query = _dbSet;

            if (include != null)
                query = include(query);

            return await query.FirstOrDefaultAsync(e => e.Id == id);
        }


    }
}
