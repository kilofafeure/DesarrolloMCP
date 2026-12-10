using ModelContextProtocol.Server;
using System.ComponentModel;

[McpServerResourceType]
public class ScheduleResources
{
    [McpServerResource(UriTemplate = "company://schedule")]
    [Description("Horarios de atención.")]
    public static string GetHorario()
    {
        return """
                Lunes a Viernes: 9:00 AM - 6:00 PM
                Sábado: 10:00 AM - 4:00 PM
                Domingo: Cerrado
                """;
    }
}