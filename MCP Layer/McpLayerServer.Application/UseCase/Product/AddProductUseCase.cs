using MCPLayerServer.Application.DTO;
using MCPLayerServer.Application.Interfaces;

namespace MCPLayerServer.Application.UseCase.Product
{
    public class AddProductUseCase(ISaveRepository<ProductDTO> repository)
    {
        private readonly ISaveRepository<ProductDTO> _repository = repository;

        public async Task AddProduct(ProductDTO product)
        {
            await _repository.Save(product);
        }
    }
}
