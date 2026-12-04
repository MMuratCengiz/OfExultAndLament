using SDL;

namespace Graphics.Core;

public static unsafe class Window
{
    internal static SDL_Window* SdlWindow { get; private set; }

    public static void Init()
    {
        var flags = SDL_WindowFlags.SDL_WINDOW_HIGH_PIXEL_DENSITY;
        if (OperatingSystem.IsLinux() || OperatingSystem.IsAndroid())
        {
            flags |= SDL_WindowFlags.SDL_WINDOW_VULKAN;
        }

        SdlWindow = SDL3.SDL_CreateWindow(Config.Title, Config.Width, Config.Height, flags);
        if (SdlWindow == null)
        {
            throw new EngineException("Unable to create SDL3 Window", SDL3.SDL_GetError());
        }

        Disposer.Register(() => { SDL3.SDL_DestroyWindow(SdlWindow);});
    }
    
    public static void UpdateTitle(string title)
    {
        SDL3.SDL_SetWindowTitle(SdlWindow, title);
    }

    public static void Resize(int w, int h)
    {
        SDL3.SDL_SetWindowSize(SdlWindow, w, h);
    }
}