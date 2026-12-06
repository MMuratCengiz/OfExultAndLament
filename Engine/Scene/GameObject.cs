namespace Engine.Scene;

public class GameObject(ComponentTable table)
{
    private readonly Component[] _components = new Component[32];

    public void Add<T>(T component) where T : Component
    {
        _components[component.Id] = component;
    }

    public T? Get<T>() where T : Component
    {
        return _components[Component.GetId<T>()] as T;
    }
}