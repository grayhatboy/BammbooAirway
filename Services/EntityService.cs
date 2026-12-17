using BamnbooAirways.Repositories;

namespace BamnbooAirways.Services;

public sealed class EntityService<TEntity>(IRepository<TEntity> repository) : IEntityService<TEntity> where TEntity : class
{
    public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        repository.GetByIdAsync(id, cancellationToken);

    public Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken = default) =>
        repository.ListAsync(cancellationToken);

    public Task AddAsync(TEntity entity, CancellationToken cancellationToken = default) =>
        repository.AddAsync(entity, cancellationToken);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        repository.SaveChangesAsync(cancellationToken);
}
