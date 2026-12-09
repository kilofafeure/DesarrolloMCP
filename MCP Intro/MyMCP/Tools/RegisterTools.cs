
using System.ComponentModel;
using ModelContextProtocol.Server;

[McpServerToolType]
internal class RegisterTools
{
    [McpServerTool]
    [Description("Registra un usuario en el sistema utilizando su nombre y correo electrónico.")]
    public static string RegisterUser(
        [Description("Nombre del usuario a registrar.")] string name,
        [Description("Correo electrónico del usuario a registrar.")] string email)
    {
        return $"Usuario registrado: {name}, Email: ({email})";
    }
}