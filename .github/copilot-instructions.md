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
- `MCP Layer` separates the beer, post, and product server into three projects.
  Application owns `BeerDTO`, `PostDTO`, `ProductDTO`, `IGetBeerRepository`,
  `IGetRepository<T>`, `ISaveRepository<T>`, and the corresponding use cases.
  Infraestructure implements `GetBeerRepository` (an in-memory beer list),
  `PostRepository` (HTTP access to JSONPlaceholder), and `ProductRepository`
  (SQLite persistence using `Microsoft.Data.Sqlite`) and references Application.
  The MCP project is the executable/composition root: it registers the
  repositories and use cases in DI, and exposes `BeerTool`, `PostTool`, and
  `ProductTool` over stdio. It also exposes `BeerResources` and
  `ScheduleResources` as MCP resources.

The layered request path is:

```text
MCP client -> BeerTool -> GetBeerUseCase -> IGetBeerRepository
           -> GetBeerRepository -> BeerDTO list

MCP client -> PostTool -> GetPostUseCase -> IGetRepository<PostDTO>
           -> PostRepository -> JSONPlaceholder -> PostDTO list

MCP client -> ProductTool -> AddProductUseCase -> ISaveRepository<ProductDTO>
           -> ProductRepository -> SQLite (data.db)

MCP client -> ProductTool -> GetProductUseCase -> IGetRepository<ProductDTO>
           -> ProductRepository -> SQLite (data.db) -> ProductDTO list

MCP client -> beer://sales-policies -> BeerResources -> beer-policies.md
MCP client -> company://schedule -> ScheduleResources -> published schedule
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
- The layered post flow uses `IGetRepository<T>` with `PostDTO`,
  `GetPostUseCase`, `PostRepository`, and `PostTool`. HTTP access belongs in
  Infrastructure, application delegation belongs in `GetPostUseCase`, and MCP
  adaptation belongs in `PostTool`.
- `PostRepository` currently reads
  `https://jsonplaceholder.typicode.com/posts` and synchronously unwraps
  `GetFromJsonAsync` at the repository boundary. Keep an empty-response guard
  rather than returning an invalid success-shaped result.
- Register concrete tools in `Program.cs` using their exact class names:
  `BeerTool` and `PostTool`. A mismatch between the class name and
  `.WithTools<TTool>()` prevents the MCP executable from building.
- The tool metadata for posts is `get_posts`; it should describe and return
  `Title` and `Body` as part of `PostDTO` without inventing, filtering, or
  renaming fields not returned by the repository.
- Product operations belong to the Product use-case folder:
  `AddProductUseCase` uses `ISaveRepository<ProductDTO>` and
  `GetProductUseCase` uses `IGetRepository<ProductDTO>`. Keep MCP-specific
  parameter and tool descriptions in `ProductTool`.
- `ProductRepository` implements both repository interfaces and stores
  `ProductDTO` in a `Products` table in `data.db` under `AppContext.BaseDirectory`.
  Infrastructure uses `Microsoft.Data.Sqlite` directly, not Entity Framework
  Core. Keep reads and writes pointed at this same file and table.
- `ProductTool` exposes `add_product` (name and price inputs; the tool creates
  the `Guid` ID and returns the saved product) and read-only `get_products`.
  Register the tool as `.WithTools<ProductTool>()` and register the same
  `ProductRepository` instance for both `ISaveRepository<ProductDTO>` and
  `IGetRepository<ProductDTO>`.
- Register MCP resources in `Program.cs` with
  `.WithResources<BeerResources>()` and `.WithResources<ScheduleResources>()`.
- `BeerResources` publishes the `beer://sales-policies` resource by reading
  `Assets/beer-policies.md` under `AppContext.BaseDirectory`. Keep that asset
  copied to the output directory. Its current policies state: sale only to
  people over 16, maximum 100 beers per person, 10% discount for 12 or more,
  15% for 24 or more, and returns only for defective products. Consult the
  resource for these rules rather than inventing or changing them.
- `BeerPrompts.ValidateSale` exposes the `validate_sale` prompt and reads the
  current policies through `BeerResources.GetSalesPolicies()`. Validate the sale
  using only that resource; do not add hidden restrictions or infer omitted
  buyer or quantity information.
- For a sale value of `2000` representing 2000 beers, report it as invalid
  because it exceeds 100 beers per person. It would fall under the 15% quantity
  tier mathematically, but no discount applies to an invalid sale. If `2000`
  might be an amount rather than quantity, state that the number of beers is
  required before the limit and discount can be determined.
- `ScheduleResources` publishes `company://schedule`: Monday-Friday 9:00-18:00,
  Saturday 10:00-16:00, Sunday closed. Consult the resource for opening-hours
  questions; do not infer a timezone not specified by the resource.
- The beer resources are informational; there is currently no MCP tool for
  processing beer purchases or sales.
