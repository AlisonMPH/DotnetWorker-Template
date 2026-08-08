using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Template.Application.Services;
using Template.Domain.Entities;
using Template.Domain.Interfaces.Persistence.Repositories;

namespace Template.Tests.Services;

public class ExemploServiceTests
{
	private static ExemploService CriarServico(Mock<IExemploRepository> repository)
	{
		return new ExemploService(repository.Object, NullLogger<ExemploService>.Instance);
	}

	[Fact]
	public async Task ExecutarAsync_SemRegistrosPendentes_NaoProcessaNada()
	{
		var repository = new Mock<IExemploRepository>();
		repository.Setup(r => r.ObterPendentesAsync())
			.ReturnsAsync(Array.Empty<ExemploEntidade>());

		var service = CriarServico(repository);

		await service.ExecutarAsync(CancellationToken.None);

		repository.Verify(r => r.AtualizarProcessadoAsync(It.IsAny<long>()), Times.Never);
	}

	[Fact]
	public async Task ExecutarAsync_ComRegistrosPendentes_AtualizaCadaRegistro()
	{
		var repository = new Mock<IExemploRepository>();
		repository.Setup(r => r.ObterPendentesAsync())
			.ReturnsAsync(new[]
			{
				new ExemploEntidade { Id = 1 },
				new ExemploEntidade { Id = 2 }
			});

		var service = CriarServico(repository);

		await service.ExecutarAsync(CancellationToken.None);

		repository.Verify(r => r.AtualizarProcessadoAsync(1), Times.Once);
		repository.Verify(r => r.AtualizarProcessadoAsync(2), Times.Once);
	}

	[Fact]
	public async Task ExecutarAsync_ComTokenCancelado_RelancaOperationCanceled()
	{
		var repository = new Mock<IExemploRepository>();
		repository.Setup(r => r.ObterPendentesAsync())
			.ReturnsAsync(new[]
			{
				new ExemploEntidade { Id = 1 }
			});

		var service = CriarServico(repository);
		using var cts = new CancellationTokenSource();
		cts.Cancel();

		await Assert.ThrowsAsync<OperationCanceledException>(
			() => service.ExecutarAsync(cts.Token));
	}

	[Fact]
	public async Task ExecutarAsync_ComFalhaAoObterPendentes_RelancaExcecao()
	{
		var repository = new Mock<IExemploRepository>();
		repository.Setup(r => r.ObterPendentesAsync())
			.ThrowsAsync(new InvalidOperationException("Falha no banco"));

		var service = CriarServico(repository);

		await Assert.ThrowsAsync<InvalidOperationException>(
			() => service.ExecutarAsync(CancellationToken.None));
	}
}
