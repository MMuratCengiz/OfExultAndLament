using Friflo.Engine.ECS;

namespace Engine.Scene;

public class Scene
{
    public EntityStore Store { get; private set; } = new();
}