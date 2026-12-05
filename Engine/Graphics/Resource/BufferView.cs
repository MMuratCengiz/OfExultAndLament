using Buffer = MoonWorks.Graphics.Buffer;

namespace Engine.Graphics.Resource;

public struct BufferView
{
    public Buffer Buffer;
    public int Offset;
    public int Size;
}