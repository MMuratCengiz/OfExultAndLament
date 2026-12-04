using SDL;

namespace Graphics.Core;

public class Systems
{
    public static void Init()
    {
        if (!SDL3.SDL_Init(SDL_InitFlags.SDL_INIT_VIDEO | SDL_InitFlags.SDL_INIT_AUDIO))
        {
            throw new EngineException("Failed to initialize SDL3");
        }
        
        Window.Init();
        Graphics.Init();
    }
}