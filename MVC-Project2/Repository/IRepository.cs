using Microsoft.EntityFrameworkCore;
using MVC_Project2.Context;
using MVC_Project2.Models.JobModels;
using System.Linq.Expressions;

namespace MVC_Project2.Repository
{
    public interface IRepository<T> where T : class
    {

        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);

        DbSet<T> DBSet { get; }

        Task<T> WhereAsync(Expression<Func<T, bool>> expression);
        Task<List<T>> WhereToListAsync(Expression<Func<T, bool>> expression);
        Task AddAsync(T entity);
        void Update(T entity);
        Task DeleteAsync(int id);
        Task SaveChangesAsync();

        
    }
}
