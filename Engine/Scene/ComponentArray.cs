namespace Engine.Scene;

public class ComponentArray<T> : IComponentArray where T : struct
{
    private readonly T[] _components = [];

    public ComponentArray()
    {
    }
    
    public void EntityAdded(int entityId)
    {
    }

    public void EntityRemoved(int entityId)
    {
    }
    
    public T[] GetArray()
    {
        return _components;
    }

    public void AddComponent(int entityId, T item)
    {
        _components[entityId] = item;
    }
}