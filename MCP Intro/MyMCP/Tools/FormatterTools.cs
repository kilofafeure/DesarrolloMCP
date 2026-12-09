
using System.ComponentModel;
using ModelContextProtocol.Server;

[McpServerToolType]
internal class FormatterTools
{
    [McpServerTool]
    [Description(
        "Aplica el formato La Curtia a una lista de nombres. Utiliza esta herramienta " +
        "cuando se solicite formatear una lista de nombres según el estilo La Curtia." +
        "El formato generado es LC-0001-<nombre>, con numeración secuencial para cada nombre" +
        "en la lista y el nombre en mayúsculas.")]
    public static List<string> FormatNames(
        [Description("Lista de nombres a formatear.")] List<string> names)
    {
        List<string> result = [];

        for (int i = 0; i < names.Count; i++)
        {
            string formattedName = $"LC-{i + 1:D4}-{names[i].Trim().ToUpperInvariant()}";
            result.Add(formattedName);
        }

        return result;
    }
}       
