using Template.Shared.Extensions;
using Template.WorkerService.BackgroundServices;

namespace Template.WorkerService.Extensions;

public static class WorkerApplicationBuilderExtension
{
	/// <summary>
	/// Orquestra a configuração do worker seguindo as camadas da solução.
	/// </summary>
	public static HostApplicationBuilder ConfigureBuilder(
		this HostApplicationBuilder builder)
	{
		// Configuração inicial
		builder.ConfigureVariables();

		// Camada de Infraestrutura
		builder.ConfigureInfrastructureBuilder();

		// Camada de Aplicação
		builder.ConfigureApplicationBuilder();

		// Camada de Worker
		builder.ConfigureWindowsService();
		builder.ConfigureHostedService();

		return builder;
	}

	#region Variáveis

	private static void ConfigureVariables(
		this HostApplicationBuilder builder)
	{
		Configuration.Ambiente = Environment
			.GetEnvironmentVariable("ENV_AMBIENTE") ?? string.Empty;

		builder.ConfigureAppSettingsEnvironment(Configuration.Ambiente);
		builder.ConfigureKeyVault(Configuration.Ambiente);
	}

	#endregion
	#region Windows

	private static void ConfigureWindowsService(
		this HostApplicationBuilder builder)
	{
		builder.Services.AddWindowsService(options =>
			options.ServiceName = Configuration.ServiceName);
	}

	#endregion
	#region Serviço

	private static void ConfigureHostedService(
		this HostApplicationBuilder builder)
	{
		builder.Services.AddHostedService<ExemploBackgroundService>();
	}

	#endregion
}
