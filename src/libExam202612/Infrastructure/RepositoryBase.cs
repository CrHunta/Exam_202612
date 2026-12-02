using System.Collections.ObjectModel;

namespace libExam202612.Infrastructure;

public abstract class RepositoryBase<T>
{
    protected readonly ObservableCollection<T> _items = new();

    public virtual Task<IEnumerable<T>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<T>>(_items);
    }

    public virtual async Task<T?> GetByIdAsync(Guid id)
    {
        var property = typeof(T).GetProperty("Id");
        if (property == null)
            return default;

        var item = _items.FirstOrDefault(x => property.GetValue(x)?.ToString() == id.ToString());
        return await Task.FromResult(item);
    }

    public virtual async Task AddAsync(T entity)
    {
        _items.Add(entity);
        await Task.CompletedTask;
    }

    public virtual async Task UpdateAsync(T entity)
    {
        var index = _items.IndexOf(entity);
        if (index >= 0)
        {
            _items[index] = entity;
        }
        await Task.CompletedTask;
    }

    public virtual async Task RemoveAsync(T entity)
    {
        _items.Remove(entity);
        await Task.CompletedTask;
    }
}