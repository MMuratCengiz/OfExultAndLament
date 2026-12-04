using SDL;

namespace Engine.Core.SDL;

public unsafe class Device : IDisposable
{
    private static SDL_GPUDevice* _device;

    public Device()
    {
        const SDL_GPUShaderFormat gpuFormat =
            (SDL_GPUShaderFormat)(SDL3.SDL_GPU_SHADERFORMAT_SPIRV | SDL3.SDL_GPU_SHADERFORMAT_DXIL |
                                  SDL3.SDL_GPU_SHADERFORMAT_MSL);
        _device = SDL3.SDL_CreateGPUDevice(gpuFormat, false, (byte*)null);
        if (_device == null) throw new EngineException("Unable to create SDL3 Device", SDL3.SDL_GetError());

        if (!SDL3.SDL_ClaimWindowForGPUDevice(_device, Window.SdlWindow))
            throw new EngineException("Unable to use window for device", SDL3.SDL_GetError());
    }

    public void Dispose()
    {
        SDL3.SDL_DestroyGPUDevice(_device);
    }

    public GpuCommandBuffer AcquireGpuCommandBuffer()
    {
        return new GpuCommandBuffer(_device);
    }
}