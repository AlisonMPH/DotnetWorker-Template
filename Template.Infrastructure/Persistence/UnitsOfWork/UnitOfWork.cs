using System.Data;
using System.Diagnostics.CodeAnalysis;
using Template.Domain.Interfaces.Persistence.Sessions;
using Template.Domain.Interfaces.Persistence.UnitsOfWork;

namespace Template.Infrastructure.Persistence.UnitsOfWork;

[ExcludeFromCodeCoverage]
public class UnitOfWork(IDbSession session)
	: IUnitOfWork
{
	protected readonly IDbSession _session = session;
	private IDbTransaction? _transaction;

	public IDbConnection Connection => _session.Connection;
	public IDbTransaction? Transaction => _transaction;

	public Task BeginTransactionAsync()
	{
		if (_transaction != null)
			return Task.CompletedTask;

		if (Connection.State != ConnectionState.Open)
			Connection.Open();

		_transaction = Connection.BeginTransaction();
		return Task.CompletedTask;
	}

	public Task CommitAsync()
	{
		if (_transaction is not null && Connection.State == ConnectionState.Open)
		{
			_transaction.Commit();
			_transaction.Dispose();
			_transaction = null;
		}

		return Task.CompletedTask;
	}

	public Task RollbackAsync()
	{
		if (_transaction is not null && Connection.State == ConnectionState.Open)
		{
			try
			{
				_transaction.Rollback();
			}
			catch (InvalidOperationException)
			{
				throw;
			}

			_transaction.Dispose();
			_transaction = null;
		}

		return Task.CompletedTask;
	}

	public ValueTask DisposeAsync()
	{
		_transaction?.Dispose();
		_transaction = null;
		return _session.DisposeAsync();
	}
}
