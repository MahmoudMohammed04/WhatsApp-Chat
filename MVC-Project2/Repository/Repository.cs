using Microsoft.EntityFrameworkCore;
using MVC_Project2.Context;
using MVC_Project2.Models.JobModels;
using MVC_Project2.Repository;
using System.Linq.Expressions;

public class Repository<T> : IRepository<T> where T : class,Imodel
{
    protected readonly ContextApp _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(ContextApp context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public DbSet<T> DBSet => _dbSet;

    public async Task<List<T>> GetAllAsync() => await _dbSet.ToListAsync();
    public async Task<T> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

    public async Task<T> WhereAsync(Expression<Func<T, bool>> expression) => await _dbSet.Where(expression).FirstOrDefaultAsync();

    public async Task<List<T>> WhereToListAsync(Expression<Func<T, bool>> expression) => await _dbSet.Where(expression).ToListAsync();

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public async Task AddRangeAsync(List<T> entities) => await _dbSet.AddRangeAsync(entities);

    public void DeleteRangeAsync(List<T> entities) =>  _dbSet.RemoveRange(entities);

    public void Update(T entity)
    {
         _dbSet.Update(entity);
    }
    public async Task DeleteAsync(int id)
    {
        var entity = await _dbSet.FindAsync(id);
        if (entity != null)
        {
            _dbSet.Remove(entity);
        }
    }

    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}
