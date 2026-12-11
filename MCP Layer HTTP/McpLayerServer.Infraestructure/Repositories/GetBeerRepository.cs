
using MCPLayerServer.Application.DTO;
using MCPLayerServer.Application.Interfaces;

namespace McpLayerServer.Infraestructure.Repositories
{
    public class GetBeerRepository : IGetBeerRepository
    {
        private readonly List<BeerDTO> _beers =
        [
            new() { Name = "Lager", Price = 3.5m, Alcohol = 5.0m },
            new() { Name = "IPA", Price = 4.0m, Alcohol = 6.5m },
            new() { Name = "Stout", Price = 4.5m, Alcohol = 7.0m },
            new() { Name = "Corona", Price = 2.5m, Alcohol = 3.5m },
            new() { Name = "Heineken 0.0", Price = 2.6m, Alcohol = 0.0m }
        ];

        public List<BeerDTO> GetList()
        {
            return _beers;
        }
    }
}