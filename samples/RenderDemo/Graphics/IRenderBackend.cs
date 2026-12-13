using Hexa.NET.GLFW;
using Vertex.NET.Impeller;

namespace RenderDemo.Graphics;

public interface IRenderBackend : IDisposable
{
    bool InitializeContext(GLFWwindowPtr window);

    void Resize(int width, int height);

    void RenderFrame(ImpellerDisplayList displayList);
}