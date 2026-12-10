using MCPLayerServer.Application.DTO;
using MCPLayerServer.Application.Interfaces;

namespace MCPLayerServer.Application.UseCase.Product
{
    public class GetProductUseCase(IGetRepository<ProductDTO> repository)
        : IGetRepository<ProductDTO>
    {
        private readonly IGetRepository<ProductDTO> _repository = repository;

        public List<ProductDTO> Get()
        {
            return _repository.Get();
        }
    }
}
