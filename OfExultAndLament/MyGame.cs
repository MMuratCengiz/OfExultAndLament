using Engine.Core;
using Engine.Game;
using SDL;

namespace OfExultAndLament;

public class MyGame : IGame
{
    public void Initialize()
    {
    }

    public void Update(float deltaTime)
    {
        var commandBuffer = Graphics.AcquireGpuCommandBuffer();

        var colorTargetInfo = new SDL_GPUColorTargetInfo();
        colorTargetInfo.clear_color = new SDL_FColor {  .a = 1.0f,  .b = 1.0f,  .g = 0.0f,  .r = 0.0f };
        commandBuffer.BeginRendering()        
        commandBuffer.Submit();
    }

    public void HandleEvent(SDL_Event ev)
    {
    }

    public void Dispose()
    {
    }
}