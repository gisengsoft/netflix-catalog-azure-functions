using Microsoft.Extensions.Hosting;

// Ponto de entrada da aplicacao (modelo isolated worker do .NET 8).
// ConfigureFunctionsWorkerDefaults() registra o runtime das Functions,
// logging e as bindings (HTTP, Cosmos DB, Blob Storage).
var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .Build();

host.Run();
