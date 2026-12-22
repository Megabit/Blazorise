namespace Blazorise;

/// <summary>
/// Describes the independent visual settings of an input.
/// </summary>
/// <param name="Border">The border treatment.</param>
/// <param name="Surface">The input background.</param>
/// <param name="Shape">The corner shape.</param>
public readonly record struct InputAppearanceOptions( InputBorder Border, InputSurface Surface, InputShape Shape )
{
    /// <summary>
    /// Combines the component's appearance with the theme's input defaults.
    /// </summary>
    /// <param name="appearance">The component appearance, or null to inherit all theme settings.</param>
    /// <param name="themeAppearance">The default appearance configured by the theme.</param>
    /// <returns>The border, surface, and shape to apply to the input.</returns>
    internal static InputAppearanceOptions ResolveAppearance( IFluentInputAppearance appearance, IFluentInputAppearance themeAppearance )
    {
        var defaults = themeAppearance?.Options ?? default;

        if ( appearance is null )
        {
            return defaults;
        }

        var options = appearance.Options;

        // InputAppearance.Default explicitly opts out of the theme.
        if ( options == default || defaults == default )
        {
            return options;
        }

        return new InputAppearanceOptions(
            options.Border == InputBorder.Default ? defaults.Border : options.Border,
            options.Surface == InputSurface.Default ? defaults.Surface : options.Surface,
            options.Shape == InputShape.Default ? defaults.Shape : options.Shape );
    }
}