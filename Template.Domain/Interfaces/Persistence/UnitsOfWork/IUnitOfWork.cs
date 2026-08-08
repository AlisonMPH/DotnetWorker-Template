using System.Data;

namespace Template.Domain.Interfaces.Persistence.UnitsOfWork;

public interface IUnitOfWork : IAsyncDisposable
{
	Task BeginTransactionAsync();
	Task CommitAsync();
	Task RollbackAsync();

	IDbConnection Connection { get; }
	IDbTransaction? Transaction { get; }
}
