using Vertex.NET.Impeller;

namespace RenderDemo.Scenes;

public readonly record struct SceneParameters(int Width, int Height);

public interface IScene
{
    void Render(ImpellerDisplayListBuilder builder, SceneParameters parameters);
}