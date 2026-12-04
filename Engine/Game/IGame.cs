using SDL;

namespace Graphics.Game;

public interface IGame : IDisposable
{
    public void Initialize();
    public void Update(float deltaTime);
    
    public void HandleEvent(SDL_Event ev);
}