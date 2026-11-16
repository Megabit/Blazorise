namespace Blazorise;

/// <summary>
/// Represents the options available for configuring Blazorise accessibility integrations.
/// </summary>
public class BlazoriseAccessibilityOptions
{
    /// <summary>
    /// Gets or sets how component animations respond to the browser's reduced-motion preference.
    /// Defaults to <see cref="ReducedMotionMode.Never"/>.
    /// </summary>
    /// <remarks>
    /// Configure this option during service registration. Blazorise applies overrides automatically after the first interactive component render.
    /// During prerendering, components follow the browser preference. Disabling a component's animation or setting its duration to zero takes precedence in every mode.
    /// </remarks>
    public ReducedMotionMode ReducedMotion { get; set; } = ReducedMotionMode.Never;

    /// <summary>
    /// If true, <see cref="FieldLabel"/> can automatically render the <c>for</c> attribute for inputs registered in the same <see cref="Field"/>.
    /// </summary>
    public bool UseLabelForAttribute { get; set; } = true;

    /// <summary>
    /// If true, non-labelable controls can automatically render the <c>aria-labelledby</c> attribute from the label component inside the same <see cref="Field"/> or <see cref="Fields"/>.
    /// </summary>
    public bool UseAriaLabelledByAttribute { get; set; } = true;

    /// <summary>
    /// If true, input components can automatically render the <c>aria-invalid</c> attribute from the current validation status.
    /// </summary>
    public bool UseAutoAriaInvalidAttribute { get; set; } = true;

    /// <summary>
    /// If true, input components can automatically render the <c>aria-describedby</c> attribute from the current <see cref="FieldHelp"/> and validation message elements.
    /// </summary>
    public bool UseAutoAriaDescribedByAttribute { get; set; } = true;

    /// <summary>
    /// If true, input components can automatically render the <c>aria-required</c> attribute for required fields.
    /// </summary>
    public bool UseAutoAriaRequiredAttribute { get; set; } = true;

    /// <summary>
    /// If true, input components wrapped in <see cref="Validation"/> can trigger validation when they lose focus, even when the value has not changed.
    /// </summary>
    public bool UseValidationOnBlur { get; set; } = false;

    /// <summary>
    /// Gets or sets the options used to configure the on-screen keyboard.
    /// </summary>
    public BlazoriseOnScreenKeyboardOptions OnScreenKeyboard { get; set; } = new();
}