using MoonWorks;
using MoonWorks.Graphics;
using MoonWorks.Storage;

namespace Engine;

public class GraphicsContext(GraphicsDevice device, Window window, TitleStorage storage)
{
    public GraphicsDevice Device => device;

    public Window Window => window;

    public TitleStorage Storage => storage;
}