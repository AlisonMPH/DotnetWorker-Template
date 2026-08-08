using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Template.Domain.Interfaces.Persistence.Sessions;
using Template.Domain.Interfaces.Persistence.UnitsOfWork;
using Template.Infrastructure.Logging;
using Template.Infrastructure.Persistence.Connections;
using Template.Infrastructure.Persistence.Sessions;
using Template.Infrastructure.Persistence.UnitsOfWork;

namespace Template.Shared.Extensions;

public static class InfrastructureBuilderExtension
{
	/// <summary>
	/// Configura a infraestrutura compartilhada: banco de dados e logging.
	/// O parâmetro "ambiente" fica disponível para decisões por ambiente.
	/// </summary>
	public static void ConfigureSharedInfrastructureBuilder(
		this HostApplicationBuilder builder,
		string ambiente)
	{
		builder.ConfigureDatabase();
		builder.ConfigureLogging();
	}

	#region Banco de Dados

	private static void ConfigureDatabase(
		this HostApplicationBuilder builder)
	{
		Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

		var connectionString = builder.Configuration.GetConnectionString("TemplateDatabase")
			?? throw new ArgumentNullException("Connection string 'TemplateDatabase' não encontrada");

		builder.Services.AddScoped(_ => new TemplateDatabaseConnection(connectionString));
		builder.Services.AddScoped<IDbSession>(sp => new DbSession(sp.GetRequiredService<TemplateDatabaseConnection>()));
		builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
		builder.Services.AddScoped<IUnitOfWorkFactory, UnitOfWorkFactory>();
	}

	#endregion Banco de Dados

	#region Logs

	private static void ConfigureLogging(
		this HostApplicationBuilder builder)
	{
		builder.ConfigureNLog();
	}

	#endregion Logs
}
