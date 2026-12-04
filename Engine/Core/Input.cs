using SDL;

namespace Graphics.Core;

public static unsafe class Input
{
    public static SDL_Event PollEvent()
    {
        SDL_Event* ev = null;
        SDL3.SDL_PollEvent(ev);
        return *ev;
    }
}