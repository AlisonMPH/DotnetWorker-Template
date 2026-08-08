using System.Data;
using System.Diagnostics.CodeAnalysis;
using Template.Domain.Interfaces.Persistence.Sessions;

namespace Template.Infrastructure.Persistence.Sessions;

[ExcludeFromCodeCoverage]
public class DbSession : IDbSession
{
	private readonly IDbConnection _connection;

	public DbSession(IDbConnection connection)
	{
		_connection = connection;
		if (_connection.State != ConnectionState.Open)
			_connection.Open();
	}

	public IDbConnection Connection => _connection;

	public ValueTask DisposeAsync()
	{
		if (_connection is IDisposable disposable)
			disposable.Dispose();

		return ValueTask.CompletedTask;
	}
}
