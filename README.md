# Desarrollo MCP

Repositorio de ejemplos de servidores **Model Context Protocol (MCP)** en C#
con .NET 11. Los ejemplos incluyen servidores con transporte `stdio` y una
variante por capas con transporte HTTP Streamable.

## Proyectos

### MCP introductorio

[`MCP Intro/MyMCP`](MCP%20Intro/MyMCP/README.md) es un único servidor que
registra varias herramientas de ejemplo: generación de números e
identificadores, formato de nombres, cálculo de ventas, lectura de archivos y
una respuesta asíncrona simulada. La mayoría de estas herramientas demuestran
el uso de MCP y no guardan datos en servicios externos.

### MCP por capas

[`MCP Layer/McpLayerServer.MCP`](MCP%20Layer/McpLayerServer.MCP/README.md)
expone la herramienta `get_beer_list`. Separa la aplicación, la implementación
del repositorio y el adaptador MCP:

```text
Cliente MCP -> BeerTools -> GetBeerUseCase -> IGetBeerRepository
            -> GetBeerRepository -> lista de cervezas en memoria
```

Consulta el README de cada proyecto para instrucciones específicas, estructura
detallada y ejemplos de uso.

### MCP por capas con HTTP

[`MCP Layer HTTP`](MCP%20Layer%20HTTP/README.md) es una copia independiente
del servidor por capas, configurada para HTTP Streamable en
`http://localhost:5000/mcp`. Conserva las herramientas, recursos y prompts de
la versión stdio y añade configuración para VS Code y OpenCode. Sus proyectos
están incluidos en `MCP.slnx`, así que `dotnet build MCP.slnx` también compila
esta variante. Para iniciarla:

```powershell
dotnet build "MCP Layer HTTP\McpLayerServer.MCP\McpLayerServer.MCP.csproj"
dotnet run --project "MCP Layer HTTP\McpLayerServer.MCP\McpLayerServer.MCP.csproj"
```

Es posible ejecutar la variante HTTP y los ejemplos stdio de forma
independiente; cada uno utiliza su propio transporte y configuración de
cliente.

## Requisitos

- .NET SDK 11.
- VS Code con GitHub Copilot Chat, u otro cliente compatible con MCP sobre
  `stdio` o HTTP Streamable, según el servidor que quieras probar.

## Compilar

Desde la raíz del repositorio:

```powershell
dotnet build MCP.slnx
```

## Ejecutar

Desde la raíz del repositorio, inicia uno de los servidores:

```powershell
dotnet run --project "MCP Intro/MyMCP/MyMCP.csproj"
dotnet run --project "MCP Layer/McpLayerServer.MCP/McpLayerServer.MCP.csproj"
```

El servidor permanece ejecutándose a la espera de un cliente. Esto es lo
esperado en un servidor `stdio`: no escribas la petición MCP directamente en la
terminal.

Para el servidor HTTP por capas, usa los comandos y la configuración de
[`MCP Layer HTTP/README.md`](MCP%20Layer%20HTTP/README.md). El servidor escucha
en `http://localhost:5000/mcp`; la respuesta de inicio MCP puede probarse
enviando una solicitud `initialize` a ese endpoint.

## Probar en VS Code

Abre la raíz del repositorio en VS Code. La configuración
`.vscode/mcp.json` de la raíz inicia el servidor stdio `MCP Layer`. Inicia el
servidor desde la vista **MCP Servers** y, en Copilot Chat, pide:

> Lista las cervezas disponibles con su precio y porcentaje de alcohol.

Copilot puede solicitar autorización antes de llamar a `get_beer_list`. Para
probar las herramientas introductorias, sigue los pasos y ejemplos de
[`MCP Intro/MyMCP/README.md`](MCP%20Intro/MyMCP/README.md). Su configuración MCP
local contiene una ruta absoluta que puede requerir ajustes si el repositorio
está en otra ubicación.

Para conectar con la variante HTTP, inicia ese servidor y abre en VS Code la
carpeta `MCP Layer HTTP/McpLayerServer.MCP`, que contiene su propio
`.vscode/mcp.json`. Esa configuración conecta con `http://localhost:5000/mcp`;
no sustituye la configuración stdio de la raíz del repositorio.
