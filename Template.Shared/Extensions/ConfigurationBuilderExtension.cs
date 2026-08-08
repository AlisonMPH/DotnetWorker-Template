using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Azure.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Template.Shared.Extensions;

public static class ConfigurationBuilderExtension
{
	/// <summary>
	/// Carrega o appsettings compartilhado do ambiente (ex.: appsettings.shared.DEV.json).
	/// A variável de ambiente utilizada para selecionar o ambiente é configurada no
	/// WorkerApplicationBuilderExtension.ConfigureVariables.
	/// </summary>
	public static void ConfigureAppSettingsEnvironment(
		this HostApplicationBuilder builder, string ambiente)
	{
		if (string.IsNullOrWhiteSpace(ambiente))
			return;

		var sharedConfigPath = Path.Combine(AppContext.BaseDirectory, $"appsettings.shared.{ambiente}.json");
		builder.Configuration.AddJsonFile(sharedConfigPath, optional: true, reloadOnChange: true);
	}

	/// <summary>
	/// Adiciona o Azure Key Vault como fonte de configuração (opcional).
	/// A seção "KeyVault" deve estar presente no appsettings.
	/// </summary>
	public static void ConfigureKeyVault(
		this HostApplicationBuilder builder,
		string ambiente)
	{
		var secaoKeyVault = ambiente switch
		{
			"PROD" => "PRD",
			"DEV" or "UAT" => "UAT",
			_ => null
		};

		if (secaoKeyVault is null)
			return;

		var keyVaultUrl = builder.Configuration[$"KeyVault:{secaoKeyVault}:KeyVaultUrl"];

		if (string.IsNullOrWhiteSpace(keyVaultUrl))
			return;

		try
		{
			var uri = new Uri(keyVaultUrl);
			var credential = new DefaultAzureCredential(
				new DefaultAzureCredentialOptions
				{
					ExcludeEnvironmentCredential = false,
					ExcludeWorkloadIdentityCredential = false,
					ExcludeManagedIdentityCredential = false,
					ExcludeVisualStudioCredential = false,
					ExcludeAzureCliCredential = true
				});

			var reloadInterval = TimeSpan.FromHours(
				builder.Configuration.GetValue("KeyVault:ReloadIntervalHours", 4));

			builder.Configuration.AddAzureKeyVault(uri, credential,
				new AzureKeyVaultConfigurationOptions
				{
					ReloadInterval = reloadInterval
				});
		}
		catch
		{
			// Key Vault é opcional: o serviço deve continuar funcionando sem ele.
		}
	}
}
