namespace MCPLayerServer.Application.Interfaces
{
    public interface ISaveRepository<T>
    {
        Task Save(T item);
    }
}
