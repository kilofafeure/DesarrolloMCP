using System.ComponentModel;
using ModelContextProtocol.Server;

[McpServerToolType]
internal class GeneratorTools
{
    [McpServerTool]
    [Description(
        "Genera identificadores únicos para productos, socios y otros elementos del sistema." +
        "Utiliza esta herramienta cuando se solicite crear un nuevo identificador único para un producto, socio u otro elemento del sistema.")]
    public static string GenerateCode()
    {
        return $"000-{Guid.NewGuid()}";
    }
}