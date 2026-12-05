using Engine;
using Engine.Graphics;
using MoonWorks;
using MoonWorks.Graphics;

namespace OfExultAndLament;

public class MyGame : Game
{
    private readonly GraphicsContext _graphicsContext;
    private readonly ForwardRenderer _renderer;

    public MyGame(
        AppInfo appInfo,
        WindowCreateInfo windowCreateInfo,
        FramePacingSettings framePacingSettings,
        bool debugMode = false)
        : base(appInfo, windowCreateInfo,
            framePacingSettings, ShaderFormat.DXIL | ShaderFormat.SPIRV | ShaderFormat.MSL, debugMode)
    {
        _graphicsContext = new GraphicsContext(GraphicsDevice, MainWindow, RootTitleStorage);
        _renderer = new ForwardRenderer(_graphicsContext);
    }

    protected override void Step()
    {
    }

    protected override void Update(TimeSpan delta)
    {
    }

    protected override void Draw(double alpha)
    {
        _renderer.Draw(alpha);
    }
}