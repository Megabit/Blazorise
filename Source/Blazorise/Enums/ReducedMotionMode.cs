namespace Blazorise;

/// <summary>
/// Defines how Blazorise applies reduced motion to component animations.
/// </summary>
public enum ReducedMotionMode
{
    /// <summary>
    /// Follows the browser's reduced-motion preference.
    /// </summary>
    System,

    /// <summary>
    /// Reduces motion regardless of the browser's preference.
    /// </summary>
    Always,

    /// <summary>
    /// Allows normal motion regardless of the browser's preference. Component animation settings still apply.
    /// </summary>
    Never,
}