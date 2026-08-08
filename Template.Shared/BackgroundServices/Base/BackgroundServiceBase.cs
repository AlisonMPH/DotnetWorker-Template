using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Template.Shared.Handlers;

namespace Template.Shared.BackgroundServices.Base;

/// <summary>
/// Base para workers de execução única (processa e encerra o serviço).
/// Para workers em loop (agendados), use o padrão do ExemploBackgroundService.
/// </summary>
public abstract class BackgroundServiceBase : BackgroundService
{
	private readonly IServiceProvider _serviceProvider;
	private readonly ILogger _logger;
	private readonly IHostApplicationLifetime _applicationLifetime;

	protected BackgroundServiceBase(
		IServiceProvider serviceProvider,
		ILogger logger,
		IHostApplicationLifetime applicationLifetime)
	{
		_serviceProvider = serviceProvider;
		_logger = logger;
		_applicationLifetime = applicationLifetime;
	}

	protected abstract Task ExecutarProcessoAsync(AsyncServiceScope scope, CancellationToken stoppingToken);

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		_logger.LogWarning("{Worker} iniciado...", GetType().Name);

		await using var scope = _serviceProvider.CreateAsyncScope();
		try
		{
			await ExecutarProcessoAsync(scope, stoppingToken);
		}
		catch (Exception ex)
		{
			await BackgroundServiceExceptionHandler.HandleAsync(ex, _logger, GetType().Name);
		}
		finally
		{
			_logger.LogWarning("{Worker} finalizado.", GetType().Name);

			_applicationLifetime.StopApplication();
		}
	}
}
