
using System.ComponentModel;
using ModelContextProtocol.Server;

[McpServerToolType]
internal class SalesTools
{
    const decimal TaxRate = 0.15m; // 15% tax rate

    [McpServerTool]
    [Description(
        "Calcula el total de una venta a partir de una lista de productos con precio ycantidad")]
    public static Sale  CalculateSale(
        [Description("Lista de productos con precio y cantidad.")] List<Product> products)
    {
        decimal totalAmount = 0;
        int totalProducts = 0;

        foreach (var product in products)
        {
            decimal productTotal = product.Price * product.Quantity;
            totalAmount += productTotal;
            totalProducts += product.Quantity;
        }

        // Apply tax
        totalAmount += totalAmount * TaxRate;

        return new Sale(totalProducts, totalAmount);
    }
}        

public record Product(string Name, decimal Price, int Quantity);

public record Sale(int TotalProdtucs, decimal TotalAmount);

