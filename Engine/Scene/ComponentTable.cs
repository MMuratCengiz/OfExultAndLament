using MoonWorks;

namespace Engine.Scene;

public class ComponentTable
{
    private readonly Lock _idLock = new();
    private readonly Dictionary<Type, int> _typeIds = [];
    private readonly List<IComponentArray> _componentArrays = [];

    private int _idCounter = 0;

    public void RegisterComponent<T>() where T : struct
    {
        lock (_idLock)
        {
            if (!_typeIds.ContainsKey(typeof(T)))
            {
                _componentArrays.Add(new ComponentArray<T>());
                _typeIds[typeof(T)] = _idCounter;
                _idCounter++;
            }
        }
    }

    public IEnumerable<T> GetComponentsOfType<T>() where T : struct
    {
        if (_typeIds.TryGetValue(typeof(T), out var componentId))
        {
            if (_componentArrays[componentId] is ComponentArray<T> componentArray)
            {
                return componentArray.GetArray();
            }
        }

        return [];
    }

    public int GetId<T>() where T : struct
    {
        return _typeIds[typeof(T)];
    }

    public void AddComponent<T>(int entityId, T component) where T : struct
    {
        FindArray<T>()?.AddComponent(entityId, component);
    }
    
    public T? GetComponent<T>(int entityId) where T : struct
    {
        return FindArray<T>()?.GetArray()[entityId];
    }

    private ComponentArray<T>? FindArray<T>() where T : struct
    {
        return FindArray<T>(typeof(T));
    }
    
    private ComponentArray<T>? FindArray<T>(Type type) where T : struct
    {
        if (_typeIds.TryGetValue(typeof(T), out var componentId))
        {
            if (_componentArrays[componentId] is ComponentArray<T> componentArray)
            {
                return componentArray;
            }
        }

        Logger.LogError($"Component with type {type}, not registered");
        return null;
    }
}