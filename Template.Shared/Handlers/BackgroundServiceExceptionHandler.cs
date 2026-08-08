using Microsoft.Extensions.Logging;

namespace Template.Shared.Handlers;

public static class BackgroundServiceExceptionHandler
{
	public static async Task HandleAsync(Exception ex,
		ILogger logger, string workerName)
	{
		logger.LogError(ex, "Erro no Worker {WorkerName}", workerName);
		await Task.CompletedTask;
	}
}
