using System.ComponentModel;
using MCPLayerServer.Application.DTO;
using MCPLayerServer.Application.UseCase.Product;
using ModelContextProtocol.Server;

[McpServerToolType]
internal class ProductTool(
    AddProductUseCase addProductUseCase,
    GetProductUseCase getProductUseCase)
{
    [McpServerTool]
    [Description("Agrega un producto a SQLite y devuelve el producto guardado.")]
    public async Task<ProductDTO> AddProduct(
        [Description("Nombre del producto.")] string name,
        [Description("Precio del producto.")] decimal price)
    {
        var product = new ProductDTO
        {
            Id = Guid.NewGuid(),
            Name = name,
            Price = price
        };

        await addProductUseCase.AddProduct(product);
        return product;
    }

    [McpServerTool(ReadOnly = true)]
    [Description("Obtiene la lista de productos guardados en SQLite.")]
    public List<ProductDTO> GetProducts()
    {
        return getProductUseCase.Get();
    }
}
