namespace Engine.Core;

public class Config
{
    private static readonly Config Instance = new();
    private readonly int _height = 1080;
    private readonly string _title = "Hello!";
    private readonly int _width = 1920;

    private Config()
    {
        // TODO read _title, _width, _height from file
    }

    public static string Title { get; } = Instance._title;
    public static int Width { get; } = Instance._width;
    public static int Height { get; } = Instance._height;
}