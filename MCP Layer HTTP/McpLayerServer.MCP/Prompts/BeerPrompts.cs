using ModelContextProtocol.Server;
using System.ComponentModel;

[McpServerPromptType]
public class BeerPrompts
{
    [McpServerPrompt(Name= "recommend_sales")]
    [Description("Generar recomendaciones de ventas de cervezas.")]
    public static string RecommendSales()
    {
              return """
                Actúa como un experto en ventas de cervezas.
                Genera cinco estrategias de ventas para aumentar las ventas de cervezas en un bar o restaurante.
                Presenta las recomendaciones en un formato de lista numerada, con su descripción y beneficio esperado.
                Asegúrate de que las recomendaciones sean prácticas y aplicables en un entorno de bar o restaurante.
                """;
    }

    [McpServerPrompt(Name= "beer_description")]
    [Description("Genera una descripción de la cerveza.")]
    public static string BeerDescription(
        [Description("Nombre de la cerveza.")] string beerName,
        [Description("Tipo de cerveza (por ejemplo, lager, ale, stout).")] string beerType,
        [Description("Características de la cerveza (por ejemplo, sabor, aroma, color).")] string beerCharacteristics
    )
    {
              return $"""
                Genera una descripción comercial para la siguiente cerveza:
                Nombre: {beerName}
                Tipo: {beerType}
                Características: {beerCharacteristics}
                La descripción debe:
                - Tener un máximo de 100 palabras.
                - Utilizar un leguaje atractivo, persuasivo y comercial.
                - Resaltar los aspectos más atractivos de la cerveza.
                - Incluir recomencaciones de maridaje con alimentos.
                - No inventar características del producto.
                """;
    }

    [McpServerPrompt(Name= "validate_sale")]
    [Description("Valida una venta de cerveza según las políticas de venta.")]
    public static string ValidateSale(
        [Description("Descripción de la venta a validar.")] string sale
     )
    {
              return $"""
                Valida la siguiente venta usando únicamente estas políticas:

                {BeerResources.GetSalesPolicies()}

                Venta: {sale}
                
                Indica si la venta es válida o no, el descuento aplcable y el motivo.
                """;
    }    
}