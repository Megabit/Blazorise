namespace Blazorise;

/// <summary>
/// Describes an input appearance with at most one border, one surface, and one shape.
/// </summary>
public interface IFluentInputAppearance
{
    /// <summary>
    /// Gets the settings selected by the fluent modifiers.
    /// </summary>
    internal InputAppearanceOptions Options { get; }
}

/// <summary>
/// Offers the remaining border options.
/// </summary>
public interface IFluentInputAppearanceWithBorder : IFluentInputAppearance
{
    /// <inheritdoc cref="InputAppearance.Outlined"/>
    IFluentInputAppearance Outlined { get; }

    /// <inheritdoc cref="InputAppearance.Underlined"/>
    IFluentInputAppearance Underlined { get; }

    /// <inheritdoc cref="InputAppearance.Borderless"/>
    IFluentInputAppearance Borderless { get; }
}

/// <summary>
/// Offers the remaining surface options.
/// </summary>
public interface IFluentInputAppearanceWithSurface : IFluentInputAppearance
{
    /// <inheritdoc cref="InputAppearance.Filled"/>
    IFluentInputAppearance Filled { get; }

    /// <inheritdoc cref="InputAppearance.Transparent"/>
    IFluentInputAppearance Transparent { get; }
}

/// <summary>
/// Offers the remaining shape options.
/// </summary>
public interface IFluentInputAppearanceWithShape : IFluentInputAppearance
{
    /// <inheritdoc cref="InputAppearance.Square"/>
    IFluentInputAppearance Square { get; }

    /// <inheritdoc cref="InputAppearance.Rounded"/>
    IFluentInputAppearance Rounded { get; }

    /// <inheritdoc cref="InputAppearance.Pill"/>
    IFluentInputAppearance Pill { get; }
}

/// <summary>
/// Offers the remaining surface and shape options.
/// </summary>
public interface IFluentInputAppearanceWithSurfaceAndShape : IFluentInputAppearance
{
    /// <inheritdoc cref="InputAppearance.Filled"/>
    IFluentInputAppearanceWithShape Filled { get; }

    /// <inheritdoc cref="InputAppearance.Transparent"/>
    IFluentInputAppearanceWithShape Transparent { get; }

    /// <inheritdoc cref="InputAppearance.Square"/>
    IFluentInputAppearanceWithSurface Square { get; }

    /// <inheritdoc cref="InputAppearance.Rounded"/>
    IFluentInputAppearanceWithSurface Rounded { get; }

    /// <inheritdoc cref="InputAppearance.Pill"/>
    IFluentInputAppearanceWithSurface Pill { get; }
}

/// <summary>
/// Offers the remaining border and shape options.
/// </summary>
public interface IFluentInputAppearanceWithBorderAndShape : IFluentInputAppearance
{
    /// <inheritdoc cref="InputAppearance.Outlined"/>
    IFluentInputAppearanceWithShape Outlined { get; }

    /// <inheritdoc cref="InputAppearance.Underlined"/>
    IFluentInputAppearanceWithShape Underlined { get; }

    /// <inheritdoc cref="InputAppearance.Borderless"/>
    IFluentInputAppearanceWithShape Borderless { get; }

    /// <inheritdoc cref="InputAppearance.Square"/>
    IFluentInputAppearanceWithBorder Square { get; }

    /// <inheritdoc cref="InputAppearance.Rounded"/>
    IFluentInputAppearanceWithBorder Rounded { get; }

    /// <inheritdoc cref="InputAppearance.Pill"/>
    IFluentInputAppearanceWithBorder Pill { get; }
}

/// <summary>
/// Offers the remaining border and surface options.
/// </summary>
public interface IFluentInputAppearanceWithBorderAndSurface : IFluentInputAppearance
{
    /// <inheritdoc cref="InputAppearance.Outlined"/>
    IFluentInputAppearanceWithSurface Outlined { get; }

    /// <inheritdoc cref="InputAppearance.Underlined"/>
    IFluentInputAppearanceWithSurface Underlined { get; }

    /// <inheritdoc cref="InputAppearance.Borderless"/>
    IFluentInputAppearanceWithSurface Borderless { get; }

    /// <inheritdoc cref="InputAppearance.Filled"/>
    IFluentInputAppearanceWithBorder Filled { get; }

    /// <inheritdoc cref="InputAppearance.Transparent"/>
    IFluentInputAppearanceWithBorder Transparent { get; }
}

internal sealed record FluentInputAppearance :
    IFluentInputAppearanceWithBorder,
    IFluentInputAppearanceWithSurface,
    IFluentInputAppearanceWithShape,
    IFluentInputAppearanceWithSurfaceAndShape,
    IFluentInputAppearanceWithBorderAndShape,
    IFluentInputAppearanceWithBorderAndSurface
{
    #region Members

    private readonly InputAppearanceOptions options;

    #endregion

    #region Constructors

    internal FluentInputAppearance( InputAppearanceOptions options )
    {
        this.options = options;
    }

    #endregion

    #region Methods

    internal FluentInputAppearance WithBorder( InputBorder border ) => new( options with { Border = border } );

    internal FluentInputAppearance WithSurface( InputSurface surface ) => new( options with { Surface = surface } );

    internal FluentInputAppearance WithShape( InputShape shape ) => new( options with { Shape = shape } );

    #endregion

    #region Properties

    /// <inheritdoc/>
    InputAppearanceOptions IFluentInputAppearance.Options => options;

    /// <inheritdoc/>
    IFluentInputAppearance IFluentInputAppearanceWithBorder.Outlined => WithBorder( InputBorder.Outlined );

    /// <inheritdoc/>
    IFluentInputAppearance IFluentInputAppearanceWithBorder.Underlined => WithBorder( InputBorder.Underlined );

    /// <inheritdoc/>
    IFluentInputAppearance IFluentInputAppearanceWithBorder.Borderless => WithBorder( InputBorder.Borderless );

    /// <inheritdoc/>
    IFluentInputAppearance IFluentInputAppearanceWithSurface.Filled => WithSurface( InputSurface.Filled );

    /// <inheritdoc/>
    IFluentInputAppearance IFluentInputAppearanceWithSurface.Transparent => WithSurface( InputSurface.Transparent );

    /// <inheritdoc/>
    IFluentInputAppearance IFluentInputAppearanceWithShape.Square => WithShape( InputShape.Square );

    /// <inheritdoc/>
    IFluentInputAppearance IFluentInputAppearanceWithShape.Rounded => WithShape( InputShape.Rounded );

    /// <inheritdoc/>
    IFluentInputAppearance IFluentInputAppearanceWithShape.Pill => WithShape( InputShape.Pill );

    /// <inheritdoc/>
    IFluentInputAppearanceWithShape IFluentInputAppearanceWithSurfaceAndShape.Filled => WithSurface( InputSurface.Filled );

    /// <inheritdoc/>
    IFluentInputAppearanceWithShape IFluentInputAppearanceWithSurfaceAndShape.Transparent => WithSurface( InputSurface.Transparent );

    /// <inheritdoc/>
    IFluentInputAppearanceWithSurface IFluentInputAppearanceWithSurfaceAndShape.Square => WithShape( InputShape.Square );

    /// <inheritdoc/>
    IFluentInputAppearanceWithSurface IFluentInputAppearanceWithSurfaceAndShape.Rounded => WithShape( InputShape.Rounded );

    /// <inheritdoc/>
    IFluentInputAppearanceWithSurface IFluentInputAppearanceWithSurfaceAndShape.Pill => WithShape( InputShape.Pill );

    /// <inheritdoc/>
    IFluentInputAppearanceWithShape IFluentInputAppearanceWithBorderAndShape.Outlined => WithBorder( InputBorder.Outlined );

    /// <inheritdoc/>
    IFluentInputAppearanceWithShape IFluentInputAppearanceWithBorderAndShape.Underlined => WithBorder( InputBorder.Underlined );

    /// <inheritdoc/>
    IFluentInputAppearanceWithShape IFluentInputAppearanceWithBorderAndShape.Borderless => WithBorder( InputBorder.Borderless );

    /// <inheritdoc/>
    IFluentInputAppearanceWithBorder IFluentInputAppearanceWithBorderAndShape.Square => WithShape( InputShape.Square );

    /// <inheritdoc/>
    IFluentInputAppearanceWithBorder IFluentInputAppearanceWithBorderAndShape.Rounded => WithShape( InputShape.Rounded );

    /// <inheritdoc/>
    IFluentInputAppearanceWithBorder IFluentInputAppearanceWithBorderAndShape.Pill => WithShape( InputShape.Pill );

    /// <inheritdoc/>
    IFluentInputAppearanceWithSurface IFluentInputAppearanceWithBorderAndSurface.Outlined => WithBorder( InputBorder.Outlined );

    /// <inheritdoc/>
    IFluentInputAppearanceWithSurface IFluentInputAppearanceWithBorderAndSurface.Underlined => WithBorder( InputBorder.Underlined );

    /// <inheritdoc/>
    IFluentInputAppearanceWithSurface IFluentInputAppearanceWithBorderAndSurface.Borderless => WithBorder( InputBorder.Borderless );

    /// <inheritdoc/>
    IFluentInputAppearanceWithBorder IFluentInputAppearanceWithBorderAndSurface.Filled => WithSurface( InputSurface.Filled );

    /// <inheritdoc/>
    IFluentInputAppearanceWithBorder IFluentInputAppearanceWithBorderAndSurface.Transparent => WithSurface( InputSurface.Transparent );

    #endregion
}

/// <summary>
/// Creates immutable input appearances that can be shared by themes and components.
/// </summary>
public static class InputAppearance
{
    private static readonly FluentInputAppearance cached = new( default( InputAppearanceOptions ) );

    /// <summary>
    /// Creates an appearance from settings chosen at runtime.
    /// </summary>
    public static IFluentInputAppearance From( InputAppearanceOptions options ) => new FluentInputAppearance( options );

    /// <summary>
    /// Uses the provider defaults, ignoring any appearance set by the theme.
    /// </summary>
    public static IFluentInputAppearance Default => cached;

    /// <summary>
    /// Draws an outline around the input.
    /// </summary>
    public static IFluentInputAppearanceWithSurfaceAndShape Outlined { get; } = cached.WithBorder( InputBorder.Outlined );

    /// <summary>
    /// Draws a line along the bottom of the input.
    /// </summary>
    public static IFluentInputAppearanceWithSurfaceAndShape Underlined { get; } = cached.WithBorder( InputBorder.Underlined );

    /// <summary>
    /// Removes the resting border while preserving focus feedback.
    /// </summary>
    public static IFluentInputAppearanceWithSurfaceAndShape Borderless { get; } = cached.WithBorder( InputBorder.Borderless );

    /// <summary>
    /// Uses the provider's filled input background.
    /// </summary>
    public static IFluentInputAppearanceWithBorderAndShape Filled { get; } = cached.WithSurface( InputSurface.Filled );

    /// <summary>
    /// Uses a transparent input background.
    /// </summary>
    public static IFluentInputAppearanceWithBorderAndShape Transparent { get; } = cached.WithSurface( InputSurface.Transparent );

    /// <summary>
    /// Uses square corners.
    /// </summary>
    public static IFluentInputAppearanceWithBorderAndSurface Square { get; } = cached.WithShape( InputShape.Square );

    /// <summary>
    /// Uses rounded corners.
    /// </summary>
    public static IFluentInputAppearanceWithBorderAndSurface Rounded { get; } = cached.WithShape( InputShape.Rounded );

    /// <summary>
    /// Uses fully rounded ends.
    /// </summary>
    public static IFluentInputAppearanceWithBorderAndSurface Pill { get; } = cached.WithShape( InputShape.Pill );
}