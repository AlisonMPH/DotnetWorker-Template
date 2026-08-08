using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog;
using NLog.Common;
using NLog.Targets;
using NLog.Web;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Template.Infrastructure.Logging;

[ExcludeFromCodeCoverage]
public static class LoggingConfiguration
{
	public static void ConfigureNLog(
		this HostApplicationBuilder builder)
	{
		var config = new NLog.Config.LoggingConfiguration();

		var layout = "${date:format=dd/MM/yyyy HH\\:mm\\:ss} | ${level:padding=-5} | [${logger:shortName=true}] ${message}";

		var consoleTarget = new ConsoleTarget("console")
		{
			Layout = layout + " ${exception:format=Message}"
		};
		config.AddTarget(consoleTarget);
		config.AddRule(NLog.LogLevel.Info, NLog.LogLevel.Fatal, consoleTarget);

		var raizLogs = builder.Configuration["NLog:File:Raiz"] ?? AppContext.BaseDirectory;
		Directory.CreateDirectory(raizLogs);

		var nomeServico = Assembly.GetEntryAssembly()?.GetName().Name ?? "template-worker";

		var fileTarget = new FileTarget("file")
		{
			FileName = Path.Combine(raizLogs, $"{nomeServico}-${{shortdate}}.log"),
			Layout = layout + " ${exception:format=tostring}",
			KeepFileOpen = true,
			ConcurrentWrites = true,
			MaxArchiveFiles = 10,
			ArchiveAboveSize = 10 * 1024 * 1024
		};
		config.AddTarget(fileTarget);
		config.AddRule(NLog.LogLevel.Info, NLog.LogLevel.Fatal, fileTarget);

		LogManager.Configuration = config;

		InternalLogger.LogLevel = NLog.LogLevel.Debug;
		InternalLogger.LogFile = Path.Combine(raizLogs, "nlog-template-internal.log");

		builder.Logging.ClearProviders();
		builder.Logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Information);
		builder.Logging.AddNLog(config);
		LogManager.ReconfigExistingLoggers();
	}
}
