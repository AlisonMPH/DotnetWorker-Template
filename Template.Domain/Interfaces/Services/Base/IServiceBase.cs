namespace Template.Domain.Interfaces.Services.Base;

public interface IServiceBase
{
	Task ExecutarAsync(CancellationToken cancellationToken);
}
