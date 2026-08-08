using System.Diagnostics.CodeAnalysis;
using Template.Domain.Interfaces.Services.Base;

namespace Template.Application.Services.Base;

[ExcludeFromCodeCoverage]
public abstract class ServiceBase : IServiceBase
{
	public virtual async Task ExecutarAsync(CancellationToken cancellationToken)
	{
		await Task.CompletedTask;
	}
}
