# MCP por capas

Este ejemplo implementa un servidor MCP en C# con arquitectura por capas. Expone
cuatro herramientas:

- `get_beer_list`: devuelve cervezas con nombre, precio y graduación alcohólica.
- `get_posts`: devuelve posts obtenidos de JSONPlaceholder, con `UserId`, `Id`,
  `Title` y `Body`.
- `add_product`: guarda un producto con nombre y precio en SQLite.
- `get_products`: obtiene los productos guardados en SQLite.

También publica dos recursos MCP informativos: `company://schedule` y
`beer://sales-policies`, además de prompts MCP para recomendaciones,
descripciones de cervezas y validación de ventas.

La solución separa el transporte MCP, la lógica de aplicación y el acceso a
datos para que cada responsabilidad tenga su lugar.

## Requisitos

- .NET SDK 11.
- VS Code con GitHub Copilot Chat para probar la herramienta como cliente MCP.

## Estructura

```text
MCP Layer HTTP/
├── McpLayerServer.Application/
│   ├── DTO/
│   │   ├── BeerDTO.cs
│   │   ├── PostDTO.cs
│   │   └── ProductDTO.cs
│   ├── Interfaces/
│   │   ├── IGetBeerRepository.cs
│   │   ├── IGetRepository.cs
│   │   └── ISaveRepository.cs
│   └── UseCase/
│       ├── Beer/
│       │   └── GetBeerUseCase.cs
│       ├── Post/
│       │   └── GetPostUseCase.cs
│       └── Product/
│           ├── AddProductUseCase.cs
│           └── GetProductUseCase.cs
├── McpLayerServer.Infraestructure/
│   └── Repositories/
│       ├── GetBeerRepository.cs
│       ├── PostRepository.cs
│       └── ProductRepository.cs
└── McpLayerServer.MCP/
    ├── Assets/
    │   └── beer-policies.md
    ├── Prompts/
    │   └── BeerPrompts.cs
    ├── Resources/
    │   ├── BeerResources.cs
    │   └── ScheduleResources.cs
    ├── Tools/
    │   ├── BeerTool.cs
    │   ├── PostTool.cs
    │   └── ProductTool.cs
    ├── .vscode/
    │   └── mcp.json
    ├── Program.cs
    └── McpLayerServer.MCP.csproj
```

La raíz de `MCP Layer HTTP` también contiene `opencode.json`, con la
configuración del cliente OpenCode para el endpoint HTTP.

### Responsabilidad de cada proyecto

- **McpLayerServer.Application** contiene los datos que maneja la aplicación
  (`BeerDTO`, `PostDTO` y `ProductDTO`), el contrato genérico
  `IGetRepository<T>` para
  obtener una lista mediante `Get()`, el contrato genérico `ISaveRepository<T>`
  para guardar mediante `Save(T)`, el contrato de cervezas
  (`IGetBeerRepository`) y los casos de uso de cerveza, posts y productos.
  Esta capa define lo que se necesita, sin depender del transporte MCP ni de
  cómo se almacenan los datos.
- **McpLayerServer.Infraestructure** implementa los contratos de aplicación en
  `GetBeerRepository` (lista en memoria) y `PostRepository` (solicitud HTTP a
  JSONPlaceholder). `ProductRepository` implementa lectura y escritura de
  `ProductDTO` usando `Microsoft.Data.Sqlite`.
- **McpLayerServer.MCP** es el ejecutable web y punto de entrada. `BeerTool`,
  `PostTool` y `ProductTool` exponen las operaciones como herramientas MCP.
  `BeerResources` y `ScheduleResources` exponen información mediante recursos
  MCP. `Program.cs` configura el host, la inyección de dependencias, los logs y
  el transporte HTTP Streamable en `http://localhost:5000/mcp`.

Las referencias entre proyectos van hacia el núcleo de la aplicación:

```text
McpLayerServer.MCP ───────────────> Application
McpLayerServer.MCP ───────────────> Infraestructure
McpLayerServer.Infraestructure ───> Application
```

## Recorrido de una llamada

```text
Copilot Chat
  -> herramienta MCP get_beer_list (BeerTool)
  -> GetBeerUseCase
  -> IGetBeerRepository
  -> GetBeerRepository
  -> lista de BeerDTO devuelta al cliente

Copilot Chat
  -> herramienta MCP get_posts (PostTool)
  -> GetPostUseCase
  -> IGetRepository<PostDTO>
  -> PostRepository
  -> JSONPlaceholder
  -> lista de PostDTO devuelta al cliente

Copilot Chat
  -> herramientas MCP add_product / get_products (ProductTool)
  -> AddProductUseCase / GetProductUseCase
  -> ISaveRepository<ProductDTO> / IGetRepository<ProductDTO>
  -> ProductRepository
  -> SQLite (data.db)

MCP client -> beer://sales-policies -> BeerResources -> Assets/beer-policies.md
MCP client -> company://schedule -> ScheduleResources -> horario publicado
```

## Prompts MCP

- `recommend_sales`: genera recomendaciones prácticas para aumentar las ventas
  de cervezas.
- `beer_description`: genera una descripción comercial a partir del nombre,
  tipo y características de una cerveza.
- `validate_sale`: valida una descripción de venta usando exclusivamente las
  políticas publicadas en `beer://sales-policies`.

Por ejemplo, si `sale` es `2000` y representa 2000 cervezas:

- La venta no es válida porque supera el máximo de 100 cervezas por persona.
- Por cantidad, 2000 cervezas supera el umbral de 24 y correspondería a un
  15 % de descuento, pero ese descuento no se aplica a una venta inválida.
- La edad del comprador no se puede verificar si no se indica.

El prompt no debe interpretar `2000` como importe o cantidad sin contexto. Si
el valor es el importe, debe indicar que falta el número de cervezas vendidas
para evaluar el límite y el descuento.

`Program.cs` registra `IGetBeerRepository` con su implementación
`GetBeerRepository`, registra `GetBeerUseCase` y agrega `BeerTool` al servidor.
También registra `IGetRepository<PostDTO>` mediante un cliente HTTP tipado con
`PostRepository`, registra `GetPostUseCase` y agrega `PostTool` al servidor.
Para productos, registra una única instancia de `ProductRepository` detrás de
`ISaveRepository<ProductDTO>` y `IGetRepository<ProductDTO>`, además de
`AddProductUseCase` y `GetProductUseCase`, y agrega `ProductTool`.
También registra los recursos con `.WithResources<ScheduleResources>()` y
`.WithResources<BeerResources>()`.

`ProductRepository` crea o abre `data.db` en `AppContext.BaseDirectory` y crea
la tabla `Products` si todavía no existe. El proyecto Infrastructure referencia
`Microsoft.Data.Sqlite` directamente; no usa Entity Framework Core.
El archivo `Assets/beer-policies.md` se copia al directorio de salida para que
`BeerResources` pueda leer las políticas usando `AppContext.BaseDirectory`.

## Herramientas MCP implementadas

### `get_beer_list`

- Clase: `BeerTool`.
- Caso de uso: `GetBeerUseCase`.
- Fuente: lista en memoria proporcionada por `GetBeerRepository`.
- Devuelve: `List<BeerDTO>`.

### `get_posts`

- Clase: `PostTool`.
- Caso de uso: `GetPostUseCase`.
- Contrato: `IGetRepository<PostDTO>`.
- Fuente: solicitud HTTP a `https://jsonplaceholder.typicode.com/posts`.
- Devuelve: `List<PostDTO>`.
- Se marca como de solo lectura con `[McpServerTool(ReadOnly = true)]`.

El repositorio de posts lanza `InvalidDataException` si el endpoint devuelve
una respuesta deserializada como `null`. También puede producir una excepción
de deserialización o HTTP si la respuesta no cumple el formato esperado.

### `add_product`

- Clase: `ProductTool`; caso de uso: `AddProductUseCase`.
- Recibe el nombre y el precio del producto.
- Genera el `Guid` del producto, lo guarda en SQLite y devuelve el producto
  guardado.
- Incluye descripciones MCP para la herramienta y para cada parámetro.

### `get_products`

- Clase: `ProductTool`; caso de uso: `GetProductUseCase`.
- Lee y devuelve los productos guardados como `List<ProductDTO>`.
- Está marcado como de solo lectura y describe al cliente MCP qué información
  obtiene.

`ProductDTO` contiene `Id` (`Guid`), `Name` (`string`) y `Price` (`decimal`).
La lectura y escritura usan el mismo archivo `data.db`.

## Recursos MCP

### `beer://sales-policies`

`BeerResources` lee `Assets/beer-policies.md` desde `AppContext.BaseDirectory`.
El contenido publicado indica:

- Solo se permite la venta a mayores de 16 años.
- No se permite vender más de 100 cervezas por persona.
- Las compras de 12 cervezas o más tienen un 10 % de descuento.
- Las compras de 24 cervezas o más tienen un 15 % de descuento.
- Solo se aceptan devoluciones por productos defectuosos.

Si el archivo no está disponible, el recurso devuelve el mensaje de que no se
encontraron las políticas.

### `company://schedule`

`ScheduleResources` publica este horario:

- Lunes a viernes: 9:00-18:00.
- Sábado: 10:00-16:00.
- Domingo: cerrado.

Estos recursos proporcionan información; el servidor no tiene una herramienta
para tramitar compras o ventas de cerveza.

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
   al servidor con `.WithTools<TuHerramienta>()`. Si coincide con el nombre
   real de la clase, este registro debe quedar al nivel del namespace del
   proyecto MCP.
5. Si ejecutas desde VS Code, comprueba que el servidor está configurado en
   `.vscode/mcp.json` de `MCP Layer HTTP/McpLayerServer.MCP`. Abre esa carpeta
   de proyecto como workspace para que VS Code detecte esta configuración.

Mantener el contrato y el caso de uso en Application evita que la lógica de
negocio dependa de MCP o de una tecnología concreta de almacenamiento.

## Ejecutar y probar

### Desde la terminal

Desde la raíz del repositorio:

```powershell
dotnet build "MCP Layer HTTP\McpLayerServer.MCP\McpLayerServer.MCP.csproj"
dotnet run --project "MCP Layer HTTP\McpLayerServer.MCP\McpLayerServer.MCP.csproj"
```

O, desde la carpeta `MCP Layer HTTP`:

```powershell
dotnet build ".\McpLayerServer.MCP\McpLayerServer.MCP.csproj"
dotnet run --project ".\McpLayerServer.MCP\McpLayerServer.MCP.csproj"
```

El servidor escucha por HTTP Streamable en `http://localhost:5000/mcp`. Para
detenerlo, pulsa `Ctrl+C`.

### Desde VS Code y Copilot Chat

1. Abre `MCP Layer HTTP/McpLayerServer.MCP` como carpeta de workspace en VS
   Code. Así se detecta su `.vscode/mcp.json`, que registra el endpoint HTTP.
2. Inicia el servidor desde la terminal, con el comando indicado arriba; el
   archivo de configuración del cliente conecta con
   `http://localhost:5000/mcp` y no inicia el proceso del servidor.
3. En Copilot Chat, pide: **"Lista las cervezas disponibles con su precio y
   porcentaje de alcohol"**. También puedes pedir **"Dame el listado de posts"**
   o usar las herramientas de productos `add_product` y `get_products`.

### Desde OpenCode

Inicia el servidor y usa la configuración `opencode.json` de la raíz de esta
carpeta para conectar a `http://localhost:5000/mcp`.

La respuesta actual se obtiene de `GetBeerRepository` y contiene:

| Cerveza      | Precio | Alcohol |
| ------------ | -----: | ------: |
| Lager        |   3,50 |   5,0 % |
| IPA          |   4,00 |   6,5 % |
| Stout        |   4,50 |   7,0 % |
| Corona       |   2,50 |   3,5 % |
| Heineken 0.0 |   2,60 |   0,0 % |

`get_posts` obtiene 100 posts de JSONPlaceholder. Cada post contiene:

| Campo      | Tipo       | Contenido                 |
| ---------- | ---------- | ------------------------- |
| `UserId` | `int`    | Identificador del usuario |
| `Id`     | `int`    | Identificador del post    |
| `Title`  | `string` | Título del post          |
| `Body`   | `string` | Contenido del post        |

Si el servidor no aparece en VS Code, comprueba que iniciaste el servidor HTTP
con `dotnet run`, que el cliente apunta a `http://localhost:5000/mcp` y que la
carpeta `MCP Layer HTTP/McpLayerServer.MCP` está abierta como workspace para
detectar su `.vscode/mcp.json`. Después, reinicia o vuelve a conectar el cliente
MCP.
