using Game.Client;
using Microsoft.Extensions.Configuration;
using Spectre.Console;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .AddEnvironmentVariables()
    .Build();

var serverAddress = configuration["GAME_SERVER_ADDRESS"]
    ?? configuration["GameServer:Address"]
    ?? "http://localhost:5000";

// 1. Cargar configuración de rabbitMQ en la variable rabbitOptions
var rabbitOptions = RabbitMqConnectionOptions.FromConfiguration(configuration);

// 2. Crear instancia de RabbitGameEventSubscriber con la configuración cargada
await using var rabbitSubscriber = new RabbitGameEventSubscriber(rabbitOptions);

// 3. Crear el cliente gRPC con la dirección del servidor
await using var grpcClient = new GrpcGameClient(serverAddress);

var ansiConsole = AnsiConsole.Console;

var consoleGame = new ConsoleGame(grpcClient, rabbitSubscriber, ansiConsole);
if (Console.IsInputRedirected ||
    Console.IsOutputRedirected ||
    !ansiConsole.Profile.Capabilities.Interactive)
{
    await consoleGame.RunAsync(Console.In, Console.Out);
}
else
{
    await consoleGame.RunInteractiveAsync();
}