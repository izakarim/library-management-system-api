using System.Linq.Expressions;
using System.Data;
using LibraryManagement.Application.Abstractions;
using LibraryManagement.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace LibraryManagement.Infrastructure.Persistence;

internal sealed class Repository<T>(LibraryDbContext context) : IRepository<T> where T : Entity
{
    public IQueryable<T> Query(bool asTracking = false) =>
        asTracking ? context.Set<T>() : context.Set<T>().AsNoTracking();

    public Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        context.Set<T>().FindAsync([id], cancellationToken).AsTask();

    public Task<bool> AnyAsync(
        Expression<Func<T, bool>> predicate, CancellationToken cancellationToken) =>
        context.Set<T>().AnyAsync(predicate, cancellationToken);

    public async Task AddAsync(T entity, CancellationToken cancellationToken)
    {
        await context.Set<T>().AddAsync(entity, cancellationToken);
    }

    public void Remove(T entity) => context.Set<T>().Remove(entity);
}

internal sealed class UnitOfWork(LibraryDbContext context) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken) =>
        context.SaveChangesAsync(cancellationToken);

    public async Task<IAppTransaction> BeginTransactionAsync(CancellationToken cancellationToken) =>
        new AppTransaction(await context.Database.BeginTransactionAsync(
            IsolationLevel.Serializable, cancellationToken));
}

internal sealed class AppTransaction(IDbContextTransaction transaction) : IAppTransaction
{
    public Task CommitAsync(CancellationToken cancellationToken) =>
        transaction.CommitAsync(cancellationToken);
    public Task RollbackAsync(CancellationToken cancellationToken) =>
        transaction.RollbackAsync(cancellationToken);
    public ValueTask DisposeAsync() => transaction.DisposeAsync();
}

internal sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
