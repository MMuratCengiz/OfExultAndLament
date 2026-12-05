namespace Engine.Scene;

public class ComponentTable
{
    private readonly Lock _idLock = new();
    private readonly Dictionary<Type, int> _typeIds = [];
    private int _idCounter = 0;

    public void RegisterComponent<T>()
    {
        lock (_idLock)
        {
            if (!_typeIds.ContainsKey(typeof(T)))
            {
                _typeIds[typeof(T)] = _idCounter;
                _idCounter++;
            }
        }
    }

    public Span<T> GetComponentsOfType<T>()
    {
        
    }

    public int GetId<T>() where T : Component
    {
        return _typeIds[typeof(T)];
    }
}