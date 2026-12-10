namespace MCPLayerServer.Application.Interfaces
{
    public interface IGetRepository<T>
    {
        List<T> Get();
    }
}
