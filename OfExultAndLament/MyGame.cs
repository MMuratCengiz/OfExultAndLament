using MoonWorks;
using MoonWorks.Graphics;

namespace OfExultAndLament;

public class MyGame(
    AppInfo appInfo,
    WindowCreateInfo windowCreateInfo,
    FramePacingSettings framePacingSettings,
    bool debugMode = false)
    : Game(appInfo, windowCreateInfo,
        framePacingSettings, ShaderFormat.DXIL | ShaderFormat.SPIRV | ShaderFormat.MSL, debugMode)
{
    protected override void Step()
    {
    }

    protected override void Update(TimeSpan delta)
    {
    }

    protected override void Draw(double alpha)
    {
        var commandBuffer = GraphicsDevice.AcquireCommandBuffer();

        var texture = commandBuffer.AcquireSwapchainTexture(MainWindow);

        var colorTargetInfo = new ColorTargetInfo
        {
            Texture = texture,
            ClearColor = new FColor { A = 1.0f, B = 1.0f, G = 0.5f, R = 0.5f },
            LoadOp = LoadOp.Clear,
            StoreOp = StoreOp.Store
        };
        
        var pass = commandBuffer.BeginRenderPass(colorTargetInfo);
        commandBuffer.EndRenderPass(pass);
        
        GraphicsDevice.Submit(commandBuffer);
    }
}