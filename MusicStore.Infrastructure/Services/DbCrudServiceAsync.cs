using System.Collections;
using MusicStore.Common.Interfaces;
using MusicStore.Infrastructure.Data;
using MusicStore.Infrastructure.Models;
using MusicStore.Infrastructure.Repositories;

namespace MusicStore.Infrastructure.Services;

public class DbCrudServiceAsync<TDomain, TModel> : ICrudServiceAsync<TDomain>
    where TDomain : class, IEntity
    where TModel : class, IIdentifiableModel
{
    private readonly IRepository<TModel> _repository;
    private readonly MusicStoreContext _context;
    private readonly Func<TDomain, TModel> _toModel;
    private readonly Func<TModel, TDomain> _toDomain;
    private readonly Action<TModel, TDomain> _applyUpdate;

    public DbCrudServiceAsync(
        IRepository<TModel> repository,
        MusicStoreContext context,
        Func<TDomain, TModel> toModel,
        Func<TModel, TDomain> toDomain,
        Action<TModel, TDomain> applyUpdate)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _toModel = toModel ?? throw new ArgumentNullException(nameof(toModel));
        _toDomain = toDomain ?? throw new ArgumentNullException(nameof(toDomain));
        _applyUpdate = applyUpdate ?? throw new ArgumentNullException(nameof(applyUpdate));
    }

    public async Task<bool> CreateAsync(TDomain element)
    {
        if (element is null)
        {
            return false;
        }

        if (element.Id == Guid.Empty)
        {
            element.Id = Guid.NewGuid();
        }

        IEnumerable<TModel> existing = await _repository.GetAllAsync();
        if (existing.Any(m => m.ExternalId == element.Id))
        {
            return false;
        }

        TModel model = _toModel(element);
        await _repository.AddAsync(model);
        return true;
    }

    public async Task<TDomain> ReadAsync(Guid id)
    {
        IEnumerable<TModel> all = await _repository.GetAllAsync();
        TModel? match = all.FirstOrDefault(m => m.ExternalId == id);
        return match is null ? default! : _toDomain(match);
    }

    public async Task<IEnumerable<TDomain>> ReadAllAsync()
    {
        IEnumerable<TModel> all = await _repository.GetAllAsync();
        return all.Select(_toDomain).ToList();
    }

    public async Task<IEnumerable<TDomain>> ReadAllAsync(int page, int amount)
    {
        if (page < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "Номер сторінки має бути >= 1.");
        }

        if (amount < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Кількість елементів на сторінці має бути >= 1.");
        }

        IEnumerable<TModel> all = await _repository.GetAllAsync();
        return all
            .OrderBy(m => m.Id)
            .Skip((page - 1) * amount)
            .Take(amount)
            .Select(_toDomain)
            .ToList();
    }

    public async Task<bool> UpdateAsync(TDomain element)
    {
        if (element is null)
        {
            return false;
        }

        IEnumerable<TModel> all = await _repository.GetAllAsync();
        TModel? existing = all.FirstOrDefault(m => m.ExternalId == element.Id);
        if (existing is null)
        {
            return false;
        }

        _applyUpdate(existing, element);
        await _repository.Update(existing);
        return true;
    }

    public async Task<bool> RemoveAsync(TDomain element)
    {
        if (element is null)
        {
            return false;
        }

        IEnumerable<TModel> all = await _repository.GetAllAsync();
        TModel? existing = all.FirstOrDefault(m => m.ExternalId == element.Id);
        if (existing is null)
        {
            return false;
        }

        await _repository.Delete(existing);
        return true;
    }

    public async Task<bool> SaveAsync()
    {
        await _context.SaveChangesAsync();
        return true;
    }

    public IEnumerator<TDomain> GetEnumerator()
    {
        return ReadAllAsync().GetAwaiter().GetResult().GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
