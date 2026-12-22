namespace Blazorise;

/// <summary>
/// Defines the corner shape of an input.
/// </summary>
public enum InputShape
{
    /// <summary>
    /// Uses the inherited corner shape or the provider default.
    /// </summary>
    Default,

    /// <summary>
    /// Uses square corners.
    /// </summary>
    Square,

    /// <summary>
    /// Uses rounded corners.
    /// </summary>
    Rounded,

    /// <summary>
    /// Uses fully rounded ends.
    /// </summary>
    Pill,
}