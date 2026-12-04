namespace Graphics.Core;

public class Config
{
    private string _title = "Hello!";
    private int _width = 1920;
    private int _height = 1080;

    private static readonly Config Instance = new();
    
    public static string Title { get; } = Instance._title;
    public static int Width { get; } = Instance._width;
    public static int Height { get; } = Instance._height;

    private Config()
    {
        // TODO read _title, _width, _height from file
    }
}