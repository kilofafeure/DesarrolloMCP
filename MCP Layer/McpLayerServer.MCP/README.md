# MCP de cervezas por capas

Este ejemplo implementa un servidor MCP en C# que ofrece la herramienta
`get_beer_list`. La herramienta devuelve cervezas con su nombre, precio y
graduación alcohólica. La solución separa el protocolo MCP, la lógica de
aplicación y el acceso a datos para que cada responsabilidad tenga su lugar.

## Requisitos

- .NET SDK 11.
- VS Code con GitHub Copilot Chat para probar la herramienta como cliente MCP.

## Estructura

```text
MCP Layer/
├── McpLayerServer.Application/
│   ├── DTO/
│   │   └── BeerDTO.cs
│   ├── Interfaces/
│   │   └── IGetBeerRepository.cs
│   └── UseCase/
│       └── Beer/
│           └── GetBeerUseCase.cs
├── McpLayerServer.Infraestructure/
│   └── Repositories/
│       └── GetBeerRepository.cs
└── McpLayerServer.MCP/
    ├── Tools/
    │   └── BeerTools.cs
    ├── Program.cs
    └── McpLayerServer.MCP.csproj
```

### Responsabilidad de cada proyecto

- **McpLayerServer.Application** contiene los datos que maneja la aplicación
  (`BeerDTO`), el contrato para obtener cervezas (`IGetBeerRepository`) y el
  caso de uso (`GetBeerUseCase`). Esta capa define lo que se necesita, sin
  depender del transporte MCP ni de cómo se almacenan los datos.
- **McpLayerServer.Infraestructure** implementa el contrato de aplicación en
  `GetBeerRepository`. En este ejemplo, la lista está guardada en memoria;
  no se conecta a una base de datos.
- **McpLayerServer.MCP** es el ejecutable y punto de entrada. `BeerTools`
  expone la operación como herramienta MCP; `Program.cs` configura el host,
  la inyección de dependencias, los logs y el transporte `stdio`.

Las referencias entre proyectos van hacia el núcleo de la aplicación:

```text
McpLayerServer.MCP ───────────────> Application
McpLayerServer.MCP ───────────────> Infraestructure
McpLayerServer.Infraestructure ───> Application
```

## Recorrido de una llamada

```text
Copilot Chat
  -> herramienta MCP get_beer_list (BeerTools)
  -> GetBeerUseCase
  -> IGetBeerRepository
  -> GetBeerRepository
  -> lista de BeerDTO devuelta al cliente
```

`Program.cs` registra `IGetBeerRepository` con su implementación
`GetBeerRepository`, registra `GetBeerUseCase` y agrega `BeerTools` al servidor.
Así, la herramienta no contiene el acceso a datos: delega en el caso de uso.

## Crear la estructura por capas

Para iniciar una solución nueva con estos tres proyectos, ejecuta desde una
carpeta vacía:

```powershell
dotnet new sln --name McpLayerServer
dotnet new classlib --name McpLayerServer.Application --framework net11.0
dotnet new classlib --name McpLayerServer.Infraestructure --framework net11.0
dotnet new console --name McpLayerServer.MCP --framework net11.0

dotnet sln McpLayerServer.slnx add .\McpLayerServer.Application\McpLayerServer.Application.csproj
dotnet sln McpLayerServer.slnx add .\McpLayerServer.Infraestructure\McpLayerServer.Infraestructure.csproj
dotnet sln McpLayerServer.slnx add .\McpLayerServer.MCP\McpLayerServer.MCP.csproj

dotnet add .\McpLayerServer.Infraestructure\McpLayerServer.Infraestructure.csproj reference .\McpLayerServer.Application\McpLayerServer.Application.csproj
dotnet add .\McpLayerServer.MCP\McpLayerServer.MCP.csproj reference .\McpLayerServer.Application\McpLayerServer.Application.csproj
dotnet add .\McpLayerServer.MCP\McpLayerServer.MCP.csproj reference .\McpLayerServer.Infraestructure\McpLayerServer.Infraestructure.csproj
dotnet add .\McpLayerServer.MCP\McpLayerServer.MCP.csproj package Microsoft.Extensions.Hosting --version 11.0.1
dotnet add .\McpLayerServer.MCP\McpLayerServer.MCP.csproj package ModelContextProtocol --version 2.1.0
```

Después, crea en cada proyecto las carpetas y clases indicadas en la estructura
anterior. Implementa primero los DTO, el contrato y el caso de uso en
**Application**; luego el repositorio concreto en **Infraestructure**; por
último, la herramienta MCP y el host en **MCP**. En este repositorio, esos
proyectos ya están creados y configurados.

## Ampliar el MCP por capas

Para agregar otra operación, sigue el flujo de dependencias:

1. Define en **Application** el DTO necesario, si aplica, el contrato de
   repositorio y un caso de uso que dependa de ese contrato.
2. Implementa el contrato en **Infraestructure**. Aquí se conecta la fuente
   concreta de datos, por ejemplo una base de datos o una API.
3. En **MCP**, crea una clase de herramientas con `[McpServerToolType]` y un
   método con `[McpServerTool]`. Inyecta el caso de uso en la herramienta y
   delega en él.
4. Registra la implementación del repositorio y el caso de uso en el
   contenedor de dependencias de `Program.cs`. Agrega la clase de herramientas
   al servidor con `.WithTools<TuHerramienta>()`.
5. Si ejecutas desde VS Code, comprueba que el servidor está configurado en
   `.vscode/mcp.json` en la raíz del workspace.

Mantener el contrato y el caso de uso en Application evita que la lógica de
negocio dependa de MCP o de una tecnología concreta de almacenamiento.

## Ejecutar y probar

### Desde la terminal

Desde la raíz del repositorio:

```powershell
dotnet build "MCP Layer\McpLayerServer.MCP\McpLayerServer.MCP.csproj"
dotnet run --project "MCP Layer\McpLayerServer.MCP\McpLayerServer.MCP.csproj"
```

O, desde la carpeta `MCP Layer`:

```powershell
dotnet build ".\McpLayerServer.MCP\McpLayerServer.MCP.csproj"
dotnet run --project ".\McpLayerServer.MCP\McpLayerServer.MCP.csproj"
```

El servidor usa `stdio`: espera mensajes MCP del cliente en la entrada estándar
y escribe el protocolo en la salida estándar. Por eso, para hacer una llamada
de prueba, inicia el servidor desde un cliente MCP (por ejemplo, VS Code), no
escribas la solicitud directamente en esa terminal. Para detenerlo, pulsa
`Ctrl+C`.

### Desde VS Code y Copilot Chat

1. Abre en VS Code la raíz del repositorio, que contiene `.vscode/mcp.json`.
   Esa configuración ejecuta el proyecto con `dotnet run`.
2. Abre la paleta de comandos, selecciona **MCP: List Servers** (o la opción
   equivalente de MCP Servers) y elige `McpLayerServer.MCP`.
3. Inicia o reinicia el servidor. Si VS Code solicita confirmación, autoriza
   su uso.
4. En Copilot Chat, pide: **"Lista las cervezas disponibles con su precio y
   porcentaje de alcohol"**. Acepta la llamada a `get_beer_list` si se solicita.

La respuesta actual se obtiene de `GetBeerRepository` y contiene:

| Cerveza      | Precio | Alcohol |
| ------------ | -----: | ------: |
| Lager        |   3,50 |   5,0 % |
| IPA          |   4,00 |   6,5 % |
| Stout        |   4,50 |   7,0 % |
| Corona       |   2,50 |   3,5 % |
| Heineken 0.0 |   2,60 |   0,0 % |

Si el servidor no aparece en VS Code, comprueba que abriste la raíz correcta,
que `.vscode/mcp.json` está en esa raíz y que `dotnet build` termina sin
errores. Después, reinicia el servidor MCP desde VS Code.
