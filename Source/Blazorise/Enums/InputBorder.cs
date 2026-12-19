namespace Blazorise;

/// <summary>
/// Defines the border of an input.
/// </summary>
public enum InputBorder
{
    /// <summary>
    /// Uses the inherited border or the provider default.
    /// </summary>
    Default,

    /// <summary>
    /// Draws an outline around the input.
    /// </summary>
    Outlined,

    /// <summary>
    /// Draws a line along the bottom of the input.
    /// </summary>
    Underlined,

    /// <summary>
    /// Removes the resting border while preserving focus feedback.
    /// </summary>
    Borderless,
}