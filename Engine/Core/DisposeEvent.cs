namespace Graphics.Core;

public class DisposeEvent(Action dispose) : IDisposable
{
    public void Dispose()
    {
        dispose.Invoke();
    }
}