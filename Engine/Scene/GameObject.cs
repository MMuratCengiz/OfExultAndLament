namespace Engine.Scene;

public abstract class GameObject
{
    public int Id { get; private set; }
    
    private ComponentTable? _componentTable;

    internal GameObject() // Game object creation needs to be owned by the Scene
    {
    }

    internal void Initialize(int id, ComponentTable? table)
    {
        Id = id;
        _componentTable = table;
    }

    public void Add<T>(T component) where T : struct
    {
        _componentTable!.AddComponent(Id, component);
    }

    public T? Get<T>() where T : struct
    {
        return _componentTable!.GetComponent<T>(Id);
    }
}