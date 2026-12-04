using SDL;

namespace Graphics.Game;

using Core;

public static class GameRunner
{
    public static void Run(IGame game)
    {
        Systems.Init();
        
        var running = true;
        while (running)
        {
            unsafe
            {
                SDL_Event ev;
                while (SDL3.SDL_PollEvent(&ev))
                {
                    switch ((SDL_EventType)ev.type)
                    {
                        case SDL_EventType.SDL_EVENT_QUIT:
                            running = false;
                            break;
                    }
                }
            }
        }
        
        game.Dispose();
        Disposer.Dispose();
    }
    
    
}