using SDL;

namespace Engine.Core.SDL;

public unsafe class RenderPass(SDL_GPURenderPass* renderPass)
{
    public void End()
    {
        SDL3.SDL_EndGPURenderPass(renderPass);
    }
}