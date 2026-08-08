using System.Data;

namespace Template.Domain.Interfaces.Persistence.Sessions;

public interface IDbSession : IAsyncDisposable
{
	IDbConnection Connection { get; }
}
