
using System.ComponentModel;
using ModelContextProtocol.Server;
using System.IO;

[McpServerToolType]
internal class AsyncTools
{
    [McpServerTool]
    [Description(
        "Consulta de forma asíncrona el estado de un pedido utilizando su identificador")]
    public async Task<string> GetOrderStatusAsync(
        [Description("Identificador del pedido.")] int orderId)
    {
        // Simulate an asynchronous operation (e.g., a database query)
        await Task.Delay(1000); // Replace with actual async operation

        // Placeholder logic - replace with actual order status retrieval
        return $"El estado del pedido {orderId} es: En proceso";
    }
}       
