using Microsoft.EntityFrameworkCore;
using MusicStore.Infrastructure.Data;

namespace MusicStore.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly MusicStoreContext Context;
    protected readonly DbSet<T> DbSet;

    public Repository(MusicStoreContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
        DbSet = context.Set<T>();
    }

    public async Task<T> GetByIdAsync(int id)
    {
        return (await DbSet.FindAsync(id))!;
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await DbSet.ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        await DbSet.AddAsync(entity);
    }

    public Task Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        DbSet.Update(entity);
        return Task.CompletedTask;
    }

    public Task Delete(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        DbSet.Remove(entity);
        return Task.CompletedTask;
    }

    public Task<int> SaveChangesAsync()
    {
        return Context.SaveChangesAsync();
    }
}
