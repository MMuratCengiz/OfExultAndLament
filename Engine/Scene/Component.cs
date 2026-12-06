namespace Engine.Scene;

public abstract class Component
{
    private static readonly Lock IdLock = new();
    private static readonly Dictionary<Type, int> TypeIds = [];
    private static int _idCounter = 0;

    public int Id { get; private set; }

    protected Component()
    {
        lock (IdLock)
        {
            if (! TypeIds.ContainsKey(GetType()))
            {
                TypeIds[GetType()] = _idCounter;
                Id = _idCounter;
                _idCounter++;
            }
        }
    }

    public static int GetId<T>() where T : Component
    {
        return TypeIds[typeof(T)];
    }
}