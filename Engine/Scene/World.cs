namespace Engine.Scene;

public class World
{
    private ComponentTable _componentTable;

    public World()
    {
        _componentTable = new ComponentTable();
    }

    public void RegisterComponent<T>() where T : struct
    {
        _componentTable.RegisterComponent<T>();
    }
}