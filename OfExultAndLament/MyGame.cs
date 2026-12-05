using Engine;
using Engine.Graphics;
using Engine.Scene;
using Friflo.Engine.ECS;
using MoonWorks;
using MoonWorks.Graphics;
using OfExultAndLament.Scenes;

namespace OfExultAndLament;

public class MyGame : Game
{
    private Scene? _currentScene = null;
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

    private void Load()
    {
        _currentScene = new EntryScene();
    }

    protected override void Step()
    {
    }

    protected override void Update(TimeSpan delta)
    {
    }

    protected override void Draw(double alpha)
    {
        if (_currentScene != null)
        {
            _renderer.Draw(_currentScene.Store, alpha);
        }
    }
}