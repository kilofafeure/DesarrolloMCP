using System.Net.Http.Json;
using MCPLayerServer.Application.DTO;
using MCPLayerServer.Application.Interfaces;

namespace McpLayerServer.Infraestructure.Repositories
{
    public class PostRepository(HttpClient httpClient) : IGetRepository<PostDTO>
    {
        private const string PostsUrl = "https://jsonplaceholder.typicode.com/posts";
        private readonly HttpClient _httpClient = httpClient;

        public List<PostDTO> Get()
        {
            var posts = _httpClient.GetFromJsonAsync<List<PostDTO>>(PostsUrl)
                .GetAwaiter()
                .GetResult();

            return posts ?? throw new InvalidDataException(
                "The posts endpoint returned an empty response.");
        }
    }
}
