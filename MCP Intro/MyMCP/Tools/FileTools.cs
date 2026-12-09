
using System.ComponentModel;
using ModelContextProtocol.Server;
using System.IO;

[McpServerToolType]
internal class FileTools
{
    [McpServerTool]
    [Description(
        "Lee el contenido real de un archivo de texto del equipo mediante MCP")]
    public static string ReadFileContent(
        [Description("Ruta del archivo de texto a leer.")] string filePath)
    {
        if (!File.Exists(filePath))
        {
            // throw new System.IO.FileNotFoundException($"El archivo '{filePath}' no existe.");
            return $"El archivo '{filePath}' no existe.";
        }

        return File.ReadAllText(filePath);
    }
}       
