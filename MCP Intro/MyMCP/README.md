# Introducción a MCP con C#

Este proyecto es una introducción práctica a **Model Context Protocol (MCP)**. MCP es un protocolo que permite a un cliente de IA, como GitHub Copilot, descubrir y utilizar herramientas que ofrece un servidor. En este proyecto, el servidor MCP está escrito en C# con el SDK `ModelContextProtocol` y se comunica con el cliente mediante **stdio**.

El servidor registra varios grupos de herramientas de ejemplo. Son herramientas dentro de un único servidor MCP, no servidores independientes. Algunas simulan operaciones para mostrar cómo se exponen funciones a un cliente; no conectan con una base de datos ni guardan cambios.

## Requisitos

- El SDK de .NET compatible con el `TargetFramework` del proyecto (`net11.0`).
- Visual Studio Code con GitHub Copilot Chat y soporte para servidores MCP, o cualquier otro cliente MCP compatible con transporte stdio.

Comprueba los SDK instalados con:

```powershell
dotnet --list-sdks
```

## Arrancar el servidor

Desde la raíz del repositorio, ejecuta:

```powershell
dotnet run --project "MCP Intro/MyMCP/MyMCP.csproj"
```

También puedes abrir una terminal en la carpeta `MCP Intro/MyMCP` y ejecutar:

```powershell
dotnet run
```

El servidor espera la conexión de un cliente por la entrada y salida estándar (stdio). Por ello, que el proceso quede ejecutándose sin mostrar una interfaz no es un error: el cliente MCP inicia y administra el proceso. Los registros se envían a stderr para no interferir con los mensajes del protocolo.

## Probarlo desde Visual Studio Code

El proyecto incluye una configuración MCP en `.vscode/mcp.json`. Para usarla:

1. Abre en VS Code la carpeta del proyecto `MCP Intro/MyMCP` o el repositorio.
2. Si es necesario, revisa `args` en `.vscode/mcp.json`: la ruta actual apunta a `C:/Desarrollo/MCP/MCP Intro/MyMCP/MyMCP.csproj` y debes cambiarla si el repositorio está en otra ubicación.
3. Abre Copilot Chat y, desde la lista de herramientas o servidores MCP, inicia o habilita `MyMCP`.
4. Pide una de las operaciones de ejemplo de la sección siguiente. Acepta la invocación de la herramienta cuando Copilot lo solicite.

También puedes registrar el servidor en la configuración MCP del cliente con una configuración equivalente a esta, ajustando la ruta al proyecto:

```json
{
  "servers": {
    "MyMCP": {
      "type": "stdio",
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "C:/ruta/al/repositorio/MCP Intro/MyMCP/MyMCP.csproj"
      ]
    }
  }
}
```

## Herramientas incluidas

| Grupo | Operación | Qué demuestra |
|---|---|---|
| `RandomNumberTools` | `GetRandomNumber` | Genera un número aleatorio. Por defecto utiliza el intervalo de 0 (incluido) a 100 (excluido); también acepta mínimo y máximo. |
| `GeneratorTools` | `GenerateCode` | Crea un identificador de ejemplo con un GUID. |
| `RegisterTools` | `RegisterUser` | Recibe nombre y correo y devuelve un mensaje de confirmación; no persiste el usuario. |
| `FormatterTools` | `FormatNames` | Formatea nombres como `LC-0001-NOMBRE`, con numeración secuencial y mayúsculas. |
| `SalesTools` | `CalculateSale` | Calcula el subtotal de productos, las unidades y el total con un impuesto del 15 %. |
| `FileTools` | `ReadFileContent` | Lee y devuelve el contenido de un archivo de texto indicado por ruta. |
| `AsyncTools` | `GetOrderStatusAsync` | Simula una consulta asíncrona y devuelve el estado de ejemplo de un pedido. |

## Ejemplos para probar en Copilot Chat

- «Genera un número aleatorio entre 10 y 20».
- «Genera un identificador para un producto».
- «Registra a Ana Pérez con el correo ana@example.com».
- «Formatea los nombres Ana, Luis y Marta con el formato La Curtia».
- «Calcula la venta de 2 unidades a 10.50 y 1 unidad a 5».
- «Lee el archivo `C:\ruta\al\archivo.txt`».
- «Consulta el estado del pedido 123».

Cuando se solicite leer un archivo, proporciona una ruta a un archivo de texto que exista y al que el proceso tenga acceso. Las herramientas de registro, ventas y pedidos son demostraciones y no modifican sistemas externos.

## Estructura

- `Program.cs`: configura el host MCP, el transporte stdio y registra los grupos de herramientas.
- `Tools/`: contiene las implementaciones de las herramientas.
- `.vscode/mcp.json`: configuración de desarrollo para iniciar el servidor desde VS Code.
- `.mcp/server.json`: metadatos de ejemplo para empaquetar y distribuir el servidor.

## Más información

- [Documentación oficial de MCP](https://modelcontextprotocol.io/)
- [SDK de MCP para C#](https://csharp.sdk.modelcontextprotocol.io/)
- [Servidores MCP en VS Code](https://code.visualstudio.com/docs/copilot/chat/mcp-servers)
