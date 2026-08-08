using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Template.Domain.Interfaces.Services;
using Template.Shared.Handlers;

namespace Template.WorkerService.BackgroundServices;

/// <summary>
/// Worker em loop que executa periodicamente o serviço de aplicação.
/// O intervalo é lido da configuração (Worker:IntervaloExecucaoSegundos).
/// </summary>
public class ExemploBackgroundService : BackgroundService
{
	private readonly IServiceProvider _serviceProvider;
	private readonly ILogger<ExemploBackgroundService> _logger;
	private readonly IHostApplicationLifetime _applicationLifetime;
	private readonly TimeSpan _intervaloExecucao;

	public ExemploBackgroundService(
		IServiceProvider serviceProvider,
		IConfiguration configuration,
		ILogger<ExemploBackgroundService> logger,
		IHostApplicationLifetime applicationLifetime)
	{
		_serviceProvider = serviceProvider;
		_logger = logger;
		_applicationLifetime = applicationLifetime;
		_intervaloExecucao = TimeSpan.FromSeconds(
			configuration.GetValue("Worker:IntervaloExecucaoSegundos", 300));
	}

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		_logger.LogWarning("{Worker} iniciado...", GetType().Name);

		while (!stoppingToken.IsCancellationRequested)
		{
			await using var scope = _serviceProvider.CreateAsyncScope();
			try
			{
				var service = scope.ServiceProvider.GetRequiredService<IExemploService>();
				await service.ExecutarAsync(stoppingToken);
			}
			catch (Exception ex)
			{
				await BackgroundServiceExceptionHandler.HandleAsync(ex, _logger, GetType().Name);
			}

			_logger.LogInformation(
				"{Worker} aguardando próxima execução em {Intervalo}...",
				GetType().Name,
				_intervaloExecucao);

			await Task.Delay(_intervaloExecucao, stoppingToken);
		}

		_logger.LogWarning("{Worker} finalizado.", GetType().Name);
		_applicationLifetime.StopApplication();
	}
}
