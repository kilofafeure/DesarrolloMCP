using McpLayerServer.Infraestructure.Repositories;
using MCPLayerServer.Application.DTO;
using MCPLayerServer.Application.Interfaces;
using MCPLayerServer.Application.UseCase.Beer;
using MCPLayerServer.Application.UseCase.Post;
using MCPLayerServer.Application.UseCase.Product;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<IGetBeerRepository, GetBeerRepository>();
builder.Services.AddSingleton<GetBeerUseCase>();

builder.Services.AddHttpClient<IGetRepository<PostDTO>, PostRepository>();
builder.Services.AddTransient<GetPostUseCase>();

builder.Services.AddSingleton<ProductRepository>();
builder.Services.AddSingleton<ISaveRepository<ProductDTO>>(
    services => services.GetRequiredService<ProductRepository>());
builder.Services.AddSingleton<IGetRepository<ProductDTO>>(
    services => services.GetRequiredService<ProductRepository>());
builder.Services.AddTransient<AddProductUseCase>();
builder.Services.AddTransient<GetProductUseCase>();

// Configure all logs to go to stderr (stdout is used for the MCP protocol messages).
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

// Add the MCP services: the transport to use (stdio) and the tools to register.
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<BeerTool>()
    .WithTools<PostTool>()
    .WithTools<ProductTool>()
    .WithResources<ScheduleResources>()
    .WithResources<BeerResources>()
    .WithPrompts<BeerPrompts>();

await builder.Build().RunAsync();
