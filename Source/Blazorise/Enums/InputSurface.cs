namespace Blazorise;

/// <summary>
/// Defines the background of an input.
/// </summary>
public enum InputSurface
{
    /// <summary>
    /// Uses the inherited background or the provider default.
    /// </summary>
    Default,

    /// <summary>
    /// Uses the provider's filled input background.
    /// </summary>
    Filled,

    /// <summary>
    /// Uses a transparent input background.
    /// </summary>
    Transparent,
}