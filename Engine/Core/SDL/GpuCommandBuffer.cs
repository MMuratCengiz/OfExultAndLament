using SDL;

namespace Engine.Core.SDL;

public unsafe class GpuCommandBuffer(SDL_GPUDevice* device) : IDisposable
{
    private readonly SDL_GPUCommandBuffer* _commandBuffer = SDL3.SDL_AcquireGPUCommandBuffer(device);

    public RenderPass BeginRendering(ReadOnlySpan<SDL_GPUColorTargetInfo> colorTargets,
        in SDL_GPUDepthStencilTargetInfo depthTargets)
    {
        fixed (SDL_GPUColorTargetInfo* fColorTargets = colorTargets)
        {
            fixed (SDL_GPUDepthStencilTargetInfo* fDepthTargets = &depthTargets)
            {
                var pass = SDL3.SDL_BeginGPURenderPass(_commandBuffer, fColorTargets, (uint)colorTargets.Length,
                    fDepthTargets);
                return new RenderPass(pass);
            }
        }
    }

    public void Submit()
    {
        SDL3.SDL_SubmitGPUCommandBuffer(_commandBuffer);
    }
    
    public void Dispose()
    {
    }
}