using Microsoft.Extensions.Logging;
using Template.Domain.Entities;
using Template.Domain.Interfaces.Persistence.Repositories;
using Template.Domain.Interfaces.Services;

namespace Template.Application.Services;

public class ExemploService(
	IExemploRepository repository,
	ILogger<ExemploService> logger)
	: IExemploService
{
	private readonly IExemploRepository _repository = repository;
	private readonly ILogger<ExemploService> _logger = logger;

	public async Task ExecutarAsync(CancellationToken cancellationToken)
	{
		_logger.LogInformation("Iniciando ExemploService...");

		var pendentes = (await _repository.ObterPendentesAsync()).ToList();

		if (pendentes.Count == 0)
		{
			_logger.LogInformation("Nenhum registro pendente para processar.");
			return;
		}

		_logger.LogInformation("Registros pendentes encontrados: {Count}", pendentes.Count);

		foreach (var registro in pendentes)
		{
			cancellationToken.ThrowIfCancellationRequested();
			await ProcessarRegistroAsync(registro);
		}

		_logger.LogWarning("Finalizando ExemploService...");
	}

	private async Task ProcessarRegistroAsync(ExemploEntidade registro)
	{
		_logger.LogInformation("Processando registro {Id}...", registro.Id);

		// TODO: implementar a regra de negócio deste worker.
		await _repository.AtualizarProcessadoAsync(registro.Id);
	}
}
