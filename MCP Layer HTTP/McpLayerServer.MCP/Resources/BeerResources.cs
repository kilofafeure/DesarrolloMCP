using ModelContextProtocol.Server;
using System.ComponentModel;

[McpServerResourceType]
public class BeerResources
{
    [McpServerResource(UriTemplate = "beer://sales-policies", Name= "BeerSalesPolicies")]
    [Description("Políticas de venta de cerveza.")]
    public static string GetSalesPolicies()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Assets", "beer-policies.md");
        
        if (File.Exists(path))
        {
            return File.ReadAllText(path);
        }

        return "No se encontraron las políticas de venta de cerveza.";
    }
}