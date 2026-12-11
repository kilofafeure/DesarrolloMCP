using MCPLayerServer.Application.DTO;
using MCPLayerServer.Application.Interfaces;

namespace MCPLayerServer.Application.UseCase.Beer
{
    public class GetBeerUseCase(IGetBeerRepository repository) : IGetBeerRepository
    {
        private readonly IGetBeerRepository _repository = repository;

        public List<BeerDTO> GetList()
        {
            return _repository.GetList();
        }
    }
}