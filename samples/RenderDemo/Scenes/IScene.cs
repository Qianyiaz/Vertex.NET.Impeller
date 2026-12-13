using Vertex.NET.Impeller;

namespace RenderDemo.Scenes;

public sealed class SceneParameters(int width, int height)
{
    public int Width { get; } = width;
    public int Height { get; } = height;
}

public interface IScene
{
    void Render(ImpellerDisplayListBuilder builder, SceneParameters parameters);
}