using OMS_Application.Common;
using OMS_Application.DTO;
using OMS_Application.Feature.Products.Queries.GetProductPaged;
using OMS_Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Application.Interface
{
    public interface IRepository<T> where T : BaseEntity
    {
        Task<T?> GetByIdAsync(int id);
        Task<List<T>> ListAsync(Expression<Func<T, bool>> predicate);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
        Task<T?> FirstOrDefaultAsync( Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
        Task<PagedResponse<T>> GetPagedAsync(PagedRequest pagedRequest, Expression<Func<T,bool>>? filter = null);
        Task<T?> GetByIdWithIncludesAsync(int id, Func<IQueryable<T>, IQueryable<T>>? include = null);
    }
}
