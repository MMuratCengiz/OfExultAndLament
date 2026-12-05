using Friflo.Engine.ECS;
using MoonWorks.Graphics;

namespace Engine.Graphics;

public class ForwardRenderer
{
    private readonly GraphicsContext _context;
    private readonly ScenePipeline _pipeline;

    public ForwardRenderer(GraphicsContext context)
    {
        _context = context;
        _pipeline = new ScenePipeline(_context);

        ShaderCross.Initialize();
    }

    public void Draw(EntityStore currentSceneStore, double alpha)
    {
        var commandBuffer = _context.Device.AcquireCommandBuffer();

        var texture = commandBuffer.AcquireSwapchainTexture(_context.Window);

        var colorTargetInfo = new ColorTargetInfo
        {
            Texture = texture,
            ClearColor = new FColor { A = 1.0f, B = 1.0f, G = 0.5f, R = 0.5f },
            LoadOp = LoadOp.Clear,
            StoreOp = StoreOp.Store
        };

        var pass = commandBuffer.BeginRenderPass(colorTargetInfo);
        
        pass.BindGraphicsPipeline(_pipeline.Instance);
        pass.DrawPrimitives(3, 1, 0, 0);
        
        commandBuffer.EndRenderPass(pass);

        _context.Device.Submit(commandBuffer);
    }
}