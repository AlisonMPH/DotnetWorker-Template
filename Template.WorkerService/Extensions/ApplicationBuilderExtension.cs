using Template.Application.Services;
using Template.Domain.Interfaces.Persistence.Repositories;
using Template.Domain.Interfaces.Services;
using Template.Infrastructure.Persistence.Repositories;

namespace Template.WorkerService.Extensions;

public static class ApplicationBuilderExtension
{
	public static void ConfigureApplicationBuilder(
		this HostApplicationBuilder builder)
	{
		builder.Services.AddScoped<IExemploRepository, ExemploRepository>();
		builder.Services.AddScoped<IExemploService, ExemploService>();
	}
}
