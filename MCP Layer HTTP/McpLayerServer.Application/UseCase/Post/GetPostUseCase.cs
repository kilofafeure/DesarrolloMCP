using MCPLayerServer.Application.DTO;
using MCPLayerServer.Application.Interfaces;

namespace MCPLayerServer.Application.UseCase.Post
{
    public class GetPostUseCase(IGetRepository<PostDTO> repository) : IGetRepository<PostDTO>
    {
        private readonly IGetRepository<PostDTO> _repository = repository;

        public List<PostDTO> Get()
        {
            return _repository.Get();
        }
    }
}
