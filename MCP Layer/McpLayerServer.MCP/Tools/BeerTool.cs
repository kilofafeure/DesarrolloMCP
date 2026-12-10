using System.ComponentModel;
using MCPLayerServer.Application.DTO;
using MCPLayerServer.Application.UseCase.Beer;
using ModelContextProtocol.Server;

[McpServerToolType]
internal class BeerTool(GetBeerUseCase getBeerUseCase)
{
    [McpServerTool]
    [Description(
        "Devuelve la lista de cervezas disponibles con su nombre, precio y porcentaje de alcohol.")]
    public List<BeerDTO> GetBeerList()
    {
        var beers = getBeerUseCase.GetList();
        return beers;
    }   
}      