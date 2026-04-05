using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SpotifyApi.Domain.Common;
using SpotifyApi.Domain.Interfaces;
using SpotifyApi.Infrastructure.Data;
namespace SpotifyApi.Infrastructure.Repositories;
public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity {
    private readonly AppDbContext _ctx;
    private readonly DbSet<T> _dbSet;
    public GenericRepository(AppDbContext ctx) { _ctx = ctx; _dbSet = ctx.Set<T>(); }
    public async Task<T?> GetByIdAsync(Guid id, params Expression<Func<T, object>>[] inc) {
        IQueryable<T> q = _dbSet; foreach(var i in inc) q = q.Include(i);
        return await q.FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
    }
    public async Task<T?> GetFirstOrDefaultAsync(Expression<Func<T, bool>> pred, params Expression<Func<T, object>>[] inc) {
        IQueryable<T> q = _dbSet; foreach(var i in inc) q = q.Include(i);
        return await q.FirstOrDefaultAsync(pred);
    }
    public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? pred = null, Func<IQueryable<T>, IOrderedQueryable<T>>? ord = null, params Expression<Func<T, object>>[] inc) {
        IQueryable<T> q = _dbSet.Where(e => !e.IsDeleted);
        if(pred!=null) q = q.Where(pred);
        foreach(var i in inc) q = q.Include(i);
        if(ord!=null) q = ord(q);
        return await q.ToListAsync();
    }
    public async Task<PagedResult<T>> GetPagedAsync(PaginationParams p, Expression<Func<T, bool>>? pred = null, Func<IQueryable<T>, IOrderedQueryable<T>>? ord = null, params Expression<Func<T, object>>[] inc) {
        IQueryable<T> q = _dbSet.Where(e => !e.IsDeleted);
        if(pred!=null) q = q.Where(pred);
        foreach(var i in inc) q = q.Include(i);
        var total = await q.CountAsync();
        if(ord!=null) q = ord(q);
        var items = await q.Skip((p.PageNumber-1)*p.PageSize).Take(p.PageSize).ToListAsync();
        return new PagedResult<T>{ Items = items, TotalCount = total, PageNumber = p.PageNumber, PageSize = p.PageSize };
    }
    public async Task<int> CountAsync(Expression<Func<T, bool>>? pred = null) => pred == null ? await _dbSet.CountAsync() : await _dbSet.CountAsync(pred);
    public async Task<bool> AnyAsync(Expression<Func<T, bool>> pred) => await _dbSet.AnyAsync(pred);
    public async Task<T> AddAsync(T entity) => (await _dbSet.AddAsync(entity)).Entity;
    public void Update(T entity) => _dbSet.Update(entity);
    public void Delete(T entity) => _dbSet.Remove(entity);
    public async Task SoftDeleteAsync(Guid id) { var e = await _dbSet.FindAsync(id); if(e!=null){ e.IsDeleted=true; e.UpdatedDate=DateTime.UtcNow; } }
}
