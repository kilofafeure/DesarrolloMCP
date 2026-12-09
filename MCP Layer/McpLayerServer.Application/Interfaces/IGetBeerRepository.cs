using MCPLayerServer.Application.DTO;

namespace MCPLayerServer.Application.Interfaces
{
    public interface IGetBeerRepository
    {
        List<BeerDTO> GetList();
    }
}