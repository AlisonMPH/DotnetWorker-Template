using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using Template.Domain.Interfaces.Persistence.UnitsOfWork;

namespace Template.Infrastructure.Persistence.UnitsOfWork;

/// <summary>
/// Fábrica que resolve a unidade de trabalho correta com base no nome
/// da connection string. Adicione novos casos ao adicionar mais bancos.
/// </summary>
[ExcludeFromCodeCoverage]
public class UnitOfWorkFactory(IServiceProvider sp)
	: IUnitOfWorkFactory
{
	private readonly IServiceProvider _sp = sp;

	public IUnitOfWork Create(string connectionString)
	{
		return connectionString switch
		{
			"TemplateDatabase" => _sp.GetRequiredService<IUnitOfWork>(),
			_ => throw new ArgumentException("Banco de dados inválido")
		};
	}
}
