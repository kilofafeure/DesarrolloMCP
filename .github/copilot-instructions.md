# Repository guide

## Build and run

The solution targets .NET 11. Build all projects from the repository root with:

```powershell
dotnet build MCP.slnx
```

Run either MCP server from the repository root:

```powershell
dotnet run --project "MCP Intro/MyMCP/MyMCP.csproj"
dotnet run --project "MCP Layer/McpLayerServer.MCP/McpLayerServer.MCP.csproj"
```

Both servers use `stdio`; a running process waiting for a client is expected.
When changing MCP logging, keep logs on stderr so stdout remains available for
the protocol. The root `.vscode/mcp.json` currently starts the layered beer
server. The introductory project's nested `.vscode/mcp.json` contains an
absolute project path and may need updating on another machine.

## Architecture

`MCP.slnx` contains two examples:

- `MCP Intro/MyMCP` is one executable MCP server that registers several tool
  classes in `Program.cs`. Its tools demonstrate operations such as formatting,
  calculations, generated values, asynchronous responses, and reading a text
  file; most are examples rather than integrations with persistent services.
- `MCP Layer` separates the beer server into three projects. Application owns
  `BeerDTO`, `IGetBeerRepository`, and `GetBeerUseCase`. Infraestructure
  implements the repository (currently an in-memory beer list) and references
  Application. The MCP project is the executable/composition root: it registers
  the repository and use case in DI, and exposes `BeerTools` over stdio.

The layered request path is:

```text
MCP client -> BeerTools -> GetBeerUseCase -> IGetBeerRepository
           -> GetBeerRepository -> BeerDTO list
```

Keep application rules in the use-case/application layer rather than in MCP
tool methods. Infrastructure implements application contracts; the MCP project
connects the layers and adapts them to the protocol.

## Codebase conventions

- MCP tool classes use `[McpServerToolType]`; exposed methods use
  `[McpServerTool]`. Add `[Description]` metadata to tools and parameters so
  clients can discover their purpose and inputs.
- Register each tool class explicitly with `.WithTools<ToolClass>()` in the
  relevant `Program.cs`. Register constructor dependencies in the same host's
  service collection before building it.
- The server host uses `Host.CreateApplicationBuilder(args)`,
  `AddMcpServer()`, and `WithStdioServerTransport()`. Preserve this stdio
  transport for the checked-in MCP configurations.
- Keep project references pointing inward: Infrastructure references
  Application; the MCP executable references both. Existing project and
  namespace spellings differ (`McpLayerServer` in project names and
  `MCPLayerServer` in Application namespaces); preserve the current spelling
  when adding related code.
- The project directories contain spaces, so quote their paths in shell
  commands and MCP configuration.
