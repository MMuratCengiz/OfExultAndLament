using Engine.Graphics.Resource;
using glTFLoader.Schema;
using SDL3;

namespace Engine.Graphics;

public class ModelLoader(GpuResourceStore gpuResourceStore)
{
    public void Load(string gltfPath)
    {
        var gltf = glTFLoader.Interface.LoadModel(gltfPath);
        
        
        
        foreach (var buffer in gltf.Buffers)
        {
        }

        foreach (var mat in gltf.Materials)
        {
        }

        foreach (var gltfMesh in gltf.Meshes)
        {
            foreach (var primitive in gltfMesh.Primitives)
            {
            }
        }
    }
}