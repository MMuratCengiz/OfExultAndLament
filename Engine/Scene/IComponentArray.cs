using System.Collections;

namespace Engine.Scene;

public interface IComponentArray
{
    public void EntityAdded(int entityId);
    public void EntityRemoved(int entityId);
}