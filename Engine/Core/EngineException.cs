namespace Graphics.Core;

public class EngineException(string message, string? details = null)
    : Exception(message + (details ?? $" because: {details}"))
{
}