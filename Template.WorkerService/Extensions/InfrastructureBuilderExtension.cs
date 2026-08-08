using Template.Shared.Extensions;

namespace Template.WorkerService.Extensions;

public static class InfrastructureBuilderExtension
{
	public static void ConfigureInfrastructureBuilder(
		this HostApplicationBuilder builder)
	{
		builder.ConfigureSharedInfrastructureBuilder(Configuration.Ambiente);
	}
}
