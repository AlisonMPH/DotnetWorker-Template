using Template.WorkerService.Extensions;

var builder = Host.CreateApplicationBuilder(args);
builder.ConfigureBuilder();

var host = builder.Build();
await host.RunAsync();
