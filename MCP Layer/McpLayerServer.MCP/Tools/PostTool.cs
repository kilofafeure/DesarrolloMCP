using System.ComponentModel;
using MCPLayerServer.Application.DTO;
using MCPLayerServer.Application.UseCase.Post;
using ModelContextProtocol.Server;

[McpServerToolType]
internal class PostTool(GetPostUseCase getPostUseCase)
{
    [McpServerTool(ReadOnly = true)]
    [Description("Regresa los posts con su title y body")]
    public List<PostDTO> GetPosts()
    {
        return getPostUseCase.Get();
    }
}
