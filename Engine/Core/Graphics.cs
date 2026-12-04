using Engine.Core.SDL;

namespace Engine.Core;

public static class Graphics
{
    private static Device _device;

    public static void Init()
    {
        _device = new Device();
    }

    public static GpuCommandBuffer AcquireGpuCommandBuffer()
    {
        return _device.AcquireGpuCommandBuffer();
    }
}