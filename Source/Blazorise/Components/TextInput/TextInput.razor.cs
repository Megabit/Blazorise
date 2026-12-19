#region Using directives
using System;
using System.Threading.Tasks;
using Blazorise.Extensions;
using Blazorise.Modules;
using Blazorise.Utilities;
using Microsoft.AspNetCore.Components;
#endregion

namespace Blazorise;

/// <summary>
/// Component that allows you to display and edit single-line text.
/// </summary>
public partial class TextInput : BaseBufferedTextInput<string, TextInputClasses, TextInputStyles>, IAsyncDisposable
{
    #region Methods

    /// <inheritdoc/>
    protected override void CaptureParameters( ParameterView parameters )
    {
        base.CaptureParameters( parameters );

        if ( parameters.IsParameterChanged( Appearance ) || parameters.IsParameterChanged( Plaintext ) )
        {
            DirtyClasses();
        }
    }

    /// <inheritdoc/>
    protected async override Task OnFirstAfterRenderAsync()
    {
        await JSModule.Initialize( ElementRef, ElementId, MaskType.ToMaskTypeString(), EditMask );

        await base.OnFirstAfterRenderAsync();
    }

    /// <inheritdoc/>
    protected override async ValueTask DisposeAsync( bool disposing )
    {
        if ( disposing && Rendered )
        {
            await JSModule.SafeDestroy( ElementRef, ElementId );
        }

        await base.DisposeAsync( disposing );
    }

    /// <inheritdoc/>
    protected override void BuildClasses( ClassBuilder builder )
    {
        builder.Append( ClassProvider.TextInput( Plaintext ) );
        builder.Append( ClassProvider.TextInputColor( Color ) );
        builder.Append( ClassProvider.TextInputSize( ThemeSize ) );
        builder.Append( ClassProvider.TextInputValidation( ValidationStatus ) );

        if ( !Plaintext )
        {
            builder.Append( ClassProvider.TextInputAppearance( EffectiveAppearance ) );
        }

        base.BuildClasses( builder );
    }

    /// <inheritdoc/>
    protected override void BuildStyles( StyleBuilder builder )
    {
        builder.Append( StyleProvider.TextInputColor( Color ) );

        base.BuildStyles( builder );
    }

    /// <inheritdoc/>
    protected override Task<ParseValue<string>> ParseValueFromStringAsync( string value )
    {
        return Task.FromResult( new ParseValue<string>( true, value, null ) );
    }

    #endregion

    #region Properties

    /// <inheritdoc/>
    protected override OnScreenKeyboardLayout DefaultOnScreenKeyboardLayout => InputMode switch
    {
        TextInputMode.Email => OnScreenKeyboardLayout.Email,
        TextInputMode.Url => OnScreenKeyboardLayout.Url,
        TextInputMode.Tel => OnScreenKeyboardLayout.Telephone,
        TextInputMode.Numeric => OnScreenKeyboardLayout.Numeric,
        TextInputMode.Decimal => OnScreenKeyboardLayout.Decimal,
        _ => Role switch
        {
            TextRole.Email => OnScreenKeyboardLayout.Email,
            TextRole.Url => OnScreenKeyboardLayout.Url,
            TextRole.Telephone => OnScreenKeyboardLayout.Telephone,
            _ => OnScreenKeyboardLayout.Text,
        },
    };

    /// <summary>
    /// Gets the string representation of the input role.
    /// </summary>
    protected string Type => Role.ToTextRoleString();

    /// <summary>
    /// Gets the string representation of the input mode.
    /// </summary>
    protected string Mode => InputMode.ToTextInputMode();

    /// <inheritdoc/>
    protected override string DefaultValue => string.Empty;

    /// <summary>
    /// Specifies the <see cref="IJSTextInputModule"/> instance.
    /// </summary>
    [Inject] public IJSTextInputModule JSModule { get; set; }

    /// <summary>
    /// Gets the input appearance after applying the theme defaults.
    /// </summary>
    protected InputAppearanceOptions EffectiveAppearance => InputAppearanceOptions.ResolveAppearance( Appearance, ThemeOptions?.InputOptions?.Appearance );

    /// <summary>
    /// Overrides the theme's input border, surface, or shape. Use <see cref="InputAppearance.Default"/> to restore provider defaults.
    /// </summary>
    [Parameter] public IFluentInputAppearance Appearance { get; set; }

    /// <summary>
    /// Specifies the role of the input text.
    /// </summary>
    [Parameter] public TextRole Role { get; set; } = TextRole.Text;

    /// <summary>
    /// Hints at the type of data that might be entered by the user while editing the element or its contents.
    /// </summary>
    [Parameter] public TextInputMode InputMode { get; set; } = TextInputMode.None;

    /// <summary>
    /// A string representing a edit mask expression.
    /// </summary>
    [Parameter] public string EditMask { get; set; }

    /// <summary>
    /// Specify the mask type used by the editor.
    /// </summary>
    [Parameter] public MaskType MaskType { get; set; }

    /// <summary>
    /// Specifies the maximum number of characters allowed in the input element.
    /// </summary>
    [Parameter] public int? MaxLength { get; set; }

    /// <summary>
    /// The size attribute specifies the visible width, in characters, of an input element. See <see href="https://www.w3schools.com/tags/att_input_size.asp">w3schools.com</see>.
    /// </summary>
    [Parameter] public int? VisibleCharacters { get; set; }

    #endregion
}