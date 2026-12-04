namespace Graphics.Core;

// Resources are cleaned up in inverse order
public static class Disposer
{
    private static readonly Lock Lock = new();
    private static readonly List<IDisposable> Disposables = [];
    
    public static void Register(Action dispose)
    {
        Register(new DisposeEvent(dispose));
    }

    public static void Register(IDisposable disposable)
    {
        lock (Lock)
        {
            Disposables.Add(disposable);
        }
    }

    public static void Dispose()
    {
        lock (Lock)
        {
            // Cleanup starting from resources created last(ie, inverse creation order)
            Disposables.Reverse();
            
            foreach (var disposable in Disposables)
            {
                disposable.Dispose();
            }

            Disposables.Clear();
        }
    }
}