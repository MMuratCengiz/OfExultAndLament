using MoonWorks;
using MoonWorks.Graphics;
using Buffer = MoonWorks.Graphics.Buffer;

namespace Engine.Graphics.Resource;

public class GpuResourceStore : IDisposable
{
    private struct BufferChunk
    {
        public int Id;
        public Buffer Buffer;
        public int Offset;
        public int Remaining;
    }

    private BufferChunk _currentChunk;
    private readonly List<BufferChunk> _chunks = [];
    private readonly List<Mesh> _meshes = [];
    private readonly ResourceUploader _resourceUploader;
    private readonly GraphicsContext _context;

    public GpuResourceStore(GraphicsContext context)
    {
        _resourceUploader = new ResourceUploader(context.Device);
        _context = context;
        NewChunk();
    }

    public Mesh GetMesh(int meshId)
    {
        if (_meshes.Count < meshId)
        {
            Logger.LogError($"Mesh with id {meshId}, does not exist!");
            return default;
        }

        return _meshes[meshId];
    }

    public Mesh UploadMesh(ReadOnlySpan<byte> vertices, MeshFormat format = MeshFormat.Static3D)
    {
        var mesh = InitMesh(vertices.Length, format);

        EnsureChunk(vertices.Length);
        _resourceUploader.SetBufferData(_currentChunk.Buffer, (uint)_currentChunk.Offset, vertices, false);
        _meshes.Add(mesh);
        UpdateChunk(vertices.Length);
        return mesh;
    }
    
    public void Upload()
    {
        _resourceUploader.Upload();
    }

    public void Dispose()
    {
        foreach (var bufferChunk in _chunks)
        {
            bufferChunk.Buffer.Dispose();
        }

        GC.SuppressFinalize(this);
    }

    private Mesh InitMesh(int dataLength, MeshFormat format)
    {
        return new Mesh
        {
            ChunkId = _currentChunk.Id,
            MeshId = _meshes.Count,
            Format = format,
            BufferView = new BufferView
            {
                Buffer = _currentChunk.Buffer,
                Offset = _currentChunk.Offset,
                Size = dataLength
            }
        };
    }

    private void UpdateChunk(int dataLength)
    {
        _currentChunk.Remaining -= dataLength;
    }

    private void EnsureChunk(int dataLength)
    {
        if (_currentChunk.Remaining < dataLength)
        {
            NewChunk();
        }
    }

    private void NewChunk()
    {
        BufferCreateInfo bufferCreateInfo = new()
        {
            Size = 1024 * 1024,
            Usage = BufferUsageFlags.Vertex
        };

        _currentChunk = new BufferChunk
        {
            Id = _chunks.Count,
            Buffer = Buffer.Create(_context.Device, bufferCreateInfo),
            Offset = 0,
            Remaining = (int)bufferCreateInfo.Size
        };

        _chunks.Add(_currentChunk);
    }
}