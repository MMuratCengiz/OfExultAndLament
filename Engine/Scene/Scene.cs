namespace Engine.Scene;

public class Scene
{
    private readonly ComponentTable _componentTable = new();
    private readonly List<GameObject> _gameObjects = [];

    public void RegisterComponent<T>() where T : struct
    {
        _componentTable.RegisterComponent<T>();
    }
    
    public T NewGameObject<T>() where T : GameObject, new()
    {
        var gameObject = new T();
        gameObject.Initialize(_gameObjects.Count, _componentTable);
        _gameObjects.Add(gameObject);
        return gameObject;
    }

    public IEnumerable<GameObject> GetGameObjects()
    {
        return _gameObjects;
    }
    
    public IEnumerable<T> GetComponentsOfType<T>() where T : struct
    {
        return _componentTable.GetComponentsOfType<T>();
    }
}