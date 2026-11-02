#region Using directives
using System;
using System.Globalization;
using System.Text;
using Blazorise.Extensions;
using Blazorise.Utilities;
#endregion

namespace Blazorise.Bootstrap6.Providers;

public class Bootstrap6ThemeGenerator : ThemeGenerator
{
    #region Constructors

    public Bootstrap6ThemeGenerator( IThemeCache themeCache )
        : base( themeCache )
    {
    }

    #endregion

    #region Methods

    /// <inheritdoc />
    protected override string GetDockLayoutVariableName( string name )
        => $"--bs-dock-{name}";

    protected override void GenerateBodyVariables( Theme theme )
    {
        base.GenerateBodyVariables( theme );

        SetBootstrapVariable( "white", Var( ThemeVariables.White ) );
        SetBootstrapVariable( "black", Var( ThemeVariables.Black ) );
        SetBootstrapVariable( "body-font-family", Var( ThemeVariables.BodyFontFamily ) );
        SetBootstrapVariable( "body-font-size", Var( ThemeVariables.BodyFontSize ) );
        SetBootstrapVariable( "body-font-weight", Var( ThemeVariables.BodyFontWeight ) );
        SetBootstrapVariable( "bg-body", Var( ThemeVariables.BodyBackgroundColor ) );
        SetBootstrapVariable( "fg-body", Var( ThemeVariables.BodyTextColor ) );
    }

    protected override void GenerateBarVariables( Theme theme, ThemeBarOptions barOptions )
    {
        base.GenerateBarVariables( theme, barOptions );

        GenerateBarFontVariableAliases( barOptions, "--bs-navbar" );
    }

    protected override void GenerateColorVariables( Theme theme, string variant, string value )
    {
        base.GenerateColorVariables( theme, variant, value );

        var color = Var( ThemeVariables.Color( variant ) );
        var contrast = ToHex( GetContrastColor( theme, value ) );

        SetBootstrapVariable( $"{variant}-base", color );
        SetBootstrapVariable( $"{variant}-bg", color );
        SetBootstrapVariable( $"{variant}-fg", $"light-dark(color-mix(in oklch, {color} 80%, black), color-mix(in oklch, {color} 75%, white))" );
        SetBootstrapVariable( $"{variant}-fg-emphasis", $"light-dark(color-mix(in oklch, {color} 65%, black), color-mix(in oklch, {color} 60%, white))" );
        SetBootstrapVariable( $"{variant}-bg-subtle", $"color-mix(in oklch, {color} 12%, var(--bs-bg-body))" );
        SetBootstrapVariable( $"{variant}-bg-muted", $"color-mix(in oklch, {color} 25%, var(--bs-bg-body))" );
        SetBootstrapVariable( $"{variant}-border", $"color-mix(in oklch, {color} 45%, var(--bs-bg-body))" );
        SetBootstrapVariable( $"{variant}-contrast", contrast );
        SetBootstrapVariable( $"{variant}-focus-ring", $"color-mix(in oklch, {color} 50%, transparent)" );

        if ( variant == "link" )
        {
            SetBootstrapVariable( "link-color", color );
        }
    }

    protected override void GenerateBackgroundVariables( Theme theme, string variant, string inColor )
    {
        base.GenerateBackgroundVariables( theme, variant, inColor );

        var backgroundColor = Var( ThemeVariables.BackgroundColor( variant ) );
        var backgroundSubtleColor = Var( ThemeVariables.BackgroundSubtleColor( variant ) );

        if ( variant == "body" )
        {
            SetBootstrapColorVariable( "bg-body", backgroundColor );
        }
        else if ( variant == "muted" )
        {
            SetBootstrapColorVariable( "bg-2", backgroundColor );
        }
        else
        {
            if ( variant == "light" )
            {
                SetBootstrapColorVariable( "bg-3", backgroundColor );
            }

            SetBootstrapColorVariable( $"{variant}-bg-subtle", backgroundSubtleColor );
        }
    }

    protected override void GenerateBorderVariables( Theme theme, string variant, string inColor )
    {
        base.GenerateBorderVariables( theme, variant, inColor );

        var borderColor = Var( ThemeVariables.BorderColor( variant ) );
        var borderSubtleColor = Var( ThemeVariables.BorderSubtleColor( variant ) );

        if ( variant == "muted" )
        {
            SetBootstrapColorVariable( "border-color", borderColor );
        }
        else if ( variant != "body" )
        {
            SetBootstrapColorVariable( $"{variant}-border-subtle", borderSubtleColor );
        }
    }

    protected override void GenerateTextColorVariables( Theme theme, string variant, string inColor )
    {
        base.GenerateTextColorVariables( theme, variant, inColor );

        var textColor = Var( ThemeVariables.TextColor( variant ) );
        var textEmphasisColor = Var( ThemeVariables.TextEmphasisColor( variant ) );

        if ( variant == "body" )
        {
            SetBootstrapColorVariable( "fg-body", textColor );
            SetBootstrapColorVariable( "fg-1", textEmphasisColor );
        }
        else if ( variant == "muted" )
        {
            SetBootstrapColorVariable( "fg-3", textColor );
        }
        else if ( IsThemeVariant( variant ) )
        {
            SetBootstrapColorVariable( $"{variant}-fg-emphasis", textEmphasisColor );
        }
    }

    protected override void GenerateColorStyles( StringBuilder sb, Theme theme, string variant, string color )
    {
        sb.Append( $".theme-{variant}" ).Append( '{' );

        foreach ( var role in new[] { "base", "bg", "fg", "fg-emphasis", "bg-subtle", "bg-muted", "border", "contrast", "focus-ring" } )
        {
            sb.Append( $"--bs-theme-{role}: var(--bs-{variant}-{role});" );
        }

        sb.AppendLine( "}" );

        base.GenerateColorStyles( sb, theme, variant, color );
    }

    protected override void GenerateBreakpointStyles( StringBuilder sb, Theme theme, string breakpointName, string breakpointSize )
    {
        // Bootstrap's compiled grid remains the source of truth for breakpoints.
        // Runtime CSS variables cannot change viewport or container query conditions.
    }

    protected override void GenerateBackgroundVariantStyles( StringBuilder sb, Theme theme, string variant )
    {
        var hexBackgroundColor = Var( ThemeVariables.BackgroundColor( variant ) );
        var hexBackgroundColorSubtle = Var( ThemeVariables.BackgroundSubtleColor( variant ) );

        sb.Append( $".bg-{variant}" ).Append( "{" )
            .Append( $"background-color: {hexBackgroundColor} !important;" )
            .AppendLine( "}" );

        sb.Append( $".bg-subtle-{variant}" ).Append( "{" )
            .Append( $"background-color: {hexBackgroundColorSubtle} !important;" )
            .AppendLine( "}" );

        sb.Append( $".jumbotron-{variant}" ).Append( "{" )
            .Append( $"background-color: {hexBackgroundColor} !important;" )
            .Append( $"color: {ToHex( GetContrastColor( theme, hexBackgroundColor ) )} !important;" )
            .AppendLine( "}" );
    }

    protected override void GenerateBorderVariantStyles( StringBuilder sb, Theme theme, string variant )
    {
        var hexBorderColor = Var( ThemeVariables.BorderColor( variant ) );
        var hexBorderColorSubtle = Var( ThemeVariables.BorderSubtleColor( variant ) );

        sb.Append( $".border-{variant}" ).Append( "{" )
            .Append( $"border-color: {hexBorderColor} !important;" )
            .AppendLine( "}" );

        sb.Append( $".border-subtle-{variant}" ).Append( "{" )
            .Append( $"border-color: {hexBorderColorSubtle} !important;" )
            .AppendLine( "}" );

        for ( var i = 1; i <= 5; ++i )
        {
            sb.Append( $".border-{i}.border-{variant}" ).Append( "{" )
                .Append( $"border-color: {hexBorderColor} !important;" )
                .AppendLine( "}" );

            sb.Append( $".border-{i}.border-subtle-{variant}" ).Append( "{" )
                .Append( $"border-color: {hexBorderColorSubtle} !important;" )
                .AppendLine( "}" );
        }

        foreach ( var (side, property) in new[] { ("top", "top"), ("end", "inline-end"), ("bottom", "bottom"), ("start", "inline-start") } )
        {
            for ( var i = 1; i <= 5; ++i )
            {
                sb.Append( $".border-{side}-{i}.border-{variant}" ).Append( "{" )
                    .Append( $"border-{property}-color: {hexBorderColor} !important;" )
                    .AppendLine( "}" );

                sb.Append( $".border-{side}-{i}.border-subtle-{variant}" ).Append( "{" )
                    .Append( $"border-{property}-color: {hexBorderColorSubtle} !important;" )
                    .AppendLine( "}" );
            }
        }
    }

    protected override void GenerateButtonVariantStyles( StringBuilder sb, Theme theme, string variant, ThemeButtonOptions options )
    {
        GenerateCssRule( sb, $".btn-solid.theme-{variant}",
            ( "--bs-btn-bg", Var( ThemeVariables.ButtonBackground( variant ) ) ),
            ( "--bs-btn-border-color", Var( ThemeVariables.ButtonBorder( variant ) ) ),
            ( "--bs-btn-color", Var( ThemeVariables.ButtonYiqBackground( variant ) ) ),
            ( "--bs-btn-hover-bg", Var( ThemeVariables.ButtonHoverBackground( variant ) ) ),
            ( "--bs-btn-hover-color", Var( ThemeVariables.ButtonYiqHoverBackground( variant ) ) ),
            ( "--bs-btn-hover-border-color", Var( ThemeVariables.ButtonHoverBorder( variant ) ) ),
            ( "--bs-btn-active-bg", Var( ThemeVariables.ButtonActiveBackground( variant ) ) ),
            ( "--bs-btn-active-color", Var( ThemeVariables.ButtonYiqActiveBackground( variant ) ) ),
            ( "--bs-btn-active-border-color", Var( ThemeVariables.ButtonActiveBorder( variant ) ) ) );
    }

    protected override void GenerateButtonOutlineVariantStyles( StringBuilder sb, Theme theme, string variant, ThemeButtonOptions options )
    {
        GenerateCssRule( sb, $".btn-outline.theme-{variant}",
            ( "--bs-btn-color", Var( ThemeVariables.OutlineButtonColor( variant ) ) ),
            ( "--bs-btn-border-color", Var( ThemeVariables.OutlineButtonColor( variant ) ) ),
            ( "--bs-btn-hover-bg", Var( ThemeVariables.OutlineButtonColor( variant ) ) ),
            ( "--bs-btn-hover-color", Var( ThemeVariables.OutlineButtonYiqColor( variant ) ) ) );
    }

    protected override void GenerateButtonStyles( StringBuilder sb, Theme theme, ThemeButtonOptions options )
    {
        if ( !string.IsNullOrEmpty( options?.BorderRadius ) )
        {
            sb.Append( ".btn-solid, .btn-outline, .btn-text" ).Append( "{" )
                .Append( $"border-radius: {GetBorderRadius( theme, options?.BorderRadius, Var( ThemeVariables.BorderRadius ) )};" )
                .AppendLine( "}" );
        }

        if ( !string.IsNullOrEmpty( options?.SmallBorderRadius ) )
        {
            sb.Append( ".btn-sm" ).Append( "{" )
                .Append( $"border-radius: {GetBorderRadius( theme, options?.SmallBorderRadius, Var( ThemeVariables.BorderRadiusSmall ) )};" )
                .AppendLine( "}" );
        }

        if ( !string.IsNullOrEmpty( options?.LargeBorderRadius ) )
        {
            sb.Append( ".btn-lg" ).Append( "{" )
                .Append( $"border-radius: {GetBorderRadius( theme, options?.LargeBorderRadius, Var( ThemeVariables.BorderRadiusLarge ) )};" )
                .AppendLine( "}" );
        }

        if ( !string.IsNullOrEmpty( options?.Padding ) )
        {
            sb.Append( ".btn-solid, .btn-outline, .btn-text" ).Append( "{" )
                .Append( $"padding: {options.Padding};" )
                .AppendLine( "}" );
        }

        if ( !string.IsNullOrEmpty( options?.Margin ) )
        {
            sb.Append( ".btn-solid, .btn-outline, .btn-text" ).Append( "{" )
                .Append( $"margin: {options.Margin};" )
                .AppendLine( "}" );
        }

        if ( options?.DisabledOpacity is not null )
        {
            sb.Append( ".btn-solid:disabled, .btn-outline:disabled, .btn-text:disabled" ).Append( "{" )
                .Append( $"opacity: {options.DisabledOpacity.ToCultureInvariantString()};" )
                .AppendLine( "}" );
        }
    }

    protected override void GenerateDropdownStyles( StringBuilder sb, Theme theme, ThemeDropdownOptions options )
    {
        if ( !string.IsNullOrEmpty( options?.BorderRadius ) )
        {
            sb.Append( ".menu" ).Append( "{" )
                .Append( $"border-radius: {GetBorderRadius( theme, options?.BorderRadius, Var( ThemeVariables.BorderRadius ) )};" )
                .AppendLine( "}" );
        }

        if ( !string.IsNullOrEmpty( theme.ColorOptions?.Primary ) )
        {
            var primary = Var( ThemeVariables.Color( "primary" ), theme.ColorOptions.Primary );
            var backgroundColor = ParseColor( primary );

            if ( !backgroundColor.IsEmpty )
            {
                var background = ToHex( backgroundColor );
                var color = ToHex( GetContrastColor( theme, background ) );

                sb.Append( ".menu-item.active," )
                    .Append( ".menu-item:active" ).Append( "{" )
                    .Append( GetGradientBg( theme, background, options?.GradientBlendPercentage ) )
                    .Append( $"color: {color} !important;" )
                    .AppendLine( "}" );
            }
        }
    }

    protected override void GenerateInputStyles( StringBuilder sb, Theme theme, ThemeInputOptions options )
    {
        GenerateCssRule( sb, ".form-control, .input-group-text",
            ( "--bs-control-border-radius", options?.BorderRadius ),
            ( "--bs-control-fg", options?.Color ),
            ( "--bs-focus-ring-width", theme.ButtonOptions?.BoxShadowSize ) );

        if ( !string.IsNullOrEmpty( options?.CheckColor ) )
        {
            foreach ( var control in new[] { "check", "radio", "switch" } )
            {
                GenerateCssRule( sb, $".{control}",
                    ( $"--bs-{control}-checked-bg", options.CheckColor ),
                    ( $"--bs-{control}-checked-border-color", options.CheckColor ) );
            }
        }

        if ( !string.IsNullOrEmpty( options?.SliderColor ) )
        {
            GenerateCssRule( sb, ".form-range, .range-slider",
                ( "--bs-range-track-fill-bg", options.SliderColor ),
                ( "--bs-range-thumb-bg", options.SliderColor ) );
        }
    }

    protected override void GenerateBadgeVariantStyles( StringBuilder sb, Theme theme, string variant, string inBackgroundColor )
    {
        GenerateCssRule( sb, $".badge.theme-{variant}",
            ( "--bs-badge-bg", $"var(--bs-{variant}-bg)" ),
            ( "--bs-badge-color", $"var(--bs-{variant}-contrast)" ) );

        GenerateCssRule( sb, $".badge-subtle.theme-{variant}",
            ( "--bs-badge-bg", $"var(--bs-{variant}-bg-subtle)" ),
            ( "--bs-badge-color", $"var(--bs-{variant}-fg)" ) );
    }

    protected override void GenerateSwitchVariantStyles( StringBuilder sb, Theme theme, string variant, string inBackgroundColor, ThemeSwitchOptions options )
    {
        GenerateCssRule( sb, $".switch:has(> .theme-{variant})",
            ( "--bs-switch-checked-bg", $"var(--bs-{variant}-bg)" ),
            ( "--bs-switch-checked-border-color", $"var(--bs-{variant}-bg)" ) );
    }

    protected override void GenerateStepsStyles( StringBuilder sb, Theme theme, ThemeStepsOptions stepsOptions )
    {
        if ( stepsOptions is null )
        {
            return;
        }

        GenerateCssRule( sb, ".stepper-tabs",
            ( "--bs-stepper-color", Var( ThemeVariables.StepsItemIcon, "var(--bs-fg-body)" ) ),
            ( "--bs-stepper-text-color", Var( ThemeVariables.StepsItemText, "var(--bs-fg-body)" ) ),
            ( "--bs-stepper-active-bg", Var( ThemeVariables.StepsItemIconActive, "var(--bs-primary-bg)" ) ),
            ( "--bs-stepper-active-color", Var( ThemeVariables.StepsItemIconActiveYiq, "var(--bs-primary-contrast)" ) ),
            ( "--bs-stepper-active-text-color", Var( ThemeVariables.StepsItemTextActive, "var(--bs-primary-fg)" ) ),
            ( "--bs-stepper-completed-bg", Var( ThemeVariables.StepsItemIconCompleted, "var(--bs-success-bg)" ) ),
            ( "--bs-stepper-completed-color", Var( ThemeVariables.StepsItemIconCompletedYiq, "var(--bs-success-contrast)" ) ),
            ( "--bs-stepper-completed-text-color", Var( ThemeVariables.StepsItemTextCompleted, "var(--bs-success-fg-emphasis)" ) ) );
    }

    protected override void GenerateStepsVariantStyles( StringBuilder sb, Theme theme, string variant, string inBackgroundColor, ThemeStepsOptions stepsOptions )
    {
        GenerateCssRule( sb, $".stepper-tabs > .stepper-item.theme-{variant}",
            ( "--bs-theme-bg", Var( ThemeVariables.VariantStepsItemIcon( variant ) ) ),
            ( "--bs-theme-contrast", Var( ThemeVariables.VariantStepsItemIconYiq( variant ) ) ),
            ( "--bs-theme-fg", Var( ThemeVariables.VariantStepsItemText( variant ) ) ) );
    }

    protected override void GenerateRatingStyles( StringBuilder sb, Theme theme, ThemeRatingOptions ratingOptions )
    {
        if ( ratingOptions?.HoverOpacity is not null )
        {
            sb
                .Append( ".rating .rating-item.rating-item-hover" ).Append( "{" )
                .Append( $"opacity: {string.Format( CultureInfo.InvariantCulture, "{0:F1}", ratingOptions.HoverOpacity )};" )
                .AppendLine( "}" );
        }
    }

    protected override void GenerateRatingVariantStyles( StringBuilder sb, Theme theme, string variant, string inBackgroundColor, ThemeRatingOptions ratingOptions )
    {
        sb
            .Append( $".rating .rating-item.rating-item-{variant}" ).Append( "{" )
            .Append( $"color: {Var( ThemeVariables.VariantRatingColor( variant ) )};" )
            .AppendLine( "}" );
    }

    protected override void GenerateAlertVariantStyles( StringBuilder sb, Theme theme, string variant, string inBackgroundColor, string inBorderColor, string inColor, ThemeAlertOptions options )
    {
        var backgroundColor = ParseColor( inBackgroundColor );
        var borderColor = ParseColor( inBorderColor );
        var textColor = ParseColor( inColor );

        var alertLinkColor = Darken( textColor, 10f );

        var background = ToHex( backgroundColor );
        var border = ToHex( borderColor );
        var text = ToHex( textColor );
        var alertLink = ToHex( alertLinkColor );

        sb.Append( $".alert.alert.theme-{variant}" ).Append( "{" )
            .Append( $"--bs-alert-color: {text};" )
            .Append( $"--bs-alert-bg: {background};" )
            .Append( $"--bs-alert-border-color: {border};" )
            .Append( $"--bs-alert-link-color: {alertLink};" );

        if ( theme.IsGradient )
        {
            sb.Append( GetGradientBg( theme, background, options?.GradientBlendPercentage ) );
        }

        sb.AppendLine( "}" );
    }

    protected override void GenerateTableVariantStyles( StringBuilder sb, Theme theme, string variant, string inBackgroundColor, string inBorderColor )
    {
        var backgroundColor = ParseColor( inBackgroundColor );
        var stripedBackgroundColor = Darken( backgroundColor, 2.5f );
        var hoverBackgroundColor = Darken( backgroundColor, 5 );
        var activeBackgroundColor = Darken( backgroundColor, 5 );
        var borderColor = ParseColor( inBorderColor );

        var background = ToHex( backgroundColor );
        var color = ToHex( GetContrastColor( theme, background ) );
        var stripedBackground = ToHex( stripedBackgroundColor );
        var stripedColor = ToHex( GetContrastColor( theme, stripedBackground ) );
        var hoverBackground = ToHex( hoverBackgroundColor );
        var hoverColor = ToHex( GetContrastColor( theme, hoverBackground ) );
        var activeBackground = ToHex( activeBackgroundColor );
        var activeColor = ToHex( GetContrastColor( theme, activeBackground ) );
        var border = ToHex( borderColor );

        sb.Append( $".table .theme-{variant}" )
            .Append( "{" )
            .Append( $"--bs-table-color: {color};" )
            .Append( $"--bs-table-bg: {background};" )
            .Append( $"--bs-table-border-color: {border};" )
            .Append( $"--bs-table-striped-bg: {stripedBackground};" )
            .Append( $"--bs-table-striped-color: {stripedColor};" )
            .Append( $"--bs-table-active-bg: {activeBackground};" )
            .Append( $"--bs-table-active-color: {activeColor};" )
            .Append( $"--bs-table-hover-bg: {hoverBackground};" )
            .Append( $"--bs-table-hover-color: {hoverColor};" )
            .Append( "color: var(--bs-table-color);" )
            .Append( "border-color: var(--bs-table-border-color);" )
            .AppendLine( "}" );
    }

    protected override void GenerateCardStyles( StringBuilder sb, Theme theme, ThemeCardOptions options )
    {
        if ( !string.IsNullOrEmpty( options?.BorderRadius ) )
        {
            sb.Append( ".card" ).Append( "{" )
                .Append( $"border-radius: {GetBorderRadius( theme, options?.BorderRadius, Var( ThemeVariables.BorderRadius ) )};" )
                .AppendLine( "}" );
        }

        if ( !string.IsNullOrEmpty( options?.ImageTopRadius ) )
        {
            sb.Append( ".card-img-top" ).Append( "{" )
                .Append( $"border-top-left-radius: {options.ImageTopRadius};" )
                .Append( $"border-top-right-radius: {options.ImageTopRadius};" )
                .AppendLine( "}" );
        }
    }

    protected override void GenerateModalStyles( StringBuilder sb, Theme theme, ThemeModalOptions options )
    {
        if ( !string.IsNullOrEmpty( options?.BorderRadius ) )
        {
            sb.Append( ".dialog" ).Append( "{" )
                .Append( $"border-radius: {GetBorderRadius( theme, options?.BorderRadius, Var( ThemeVariables.BorderRadius ) )};" )
                .AppendLine( "}" );
        }
    }

    protected override void GenerateTabsStyles( StringBuilder sb, Theme theme, ThemeTabsOptions options )
    {
        if ( !string.IsNullOrEmpty( options?.BorderRadius ) )
        {
            var borderRadius = GetBorderRadius( theme, options?.BorderRadius, Var( ThemeVariables.BorderRadius ) );

            sb.Append( ".nav-tabs .nav-link" ).Append( "{" )
                .Append( $"border-top-left-radius: {borderRadius};" )
                .Append( $"border-top-right-radius: {borderRadius};" )
                .AppendLine( "}" );

            sb.Append( ".nav-pills .nav-link" ).Append( "{" )
                .Append( $"border-radius: {borderRadius};" )
                .AppendLine( "}" );
        }

        if ( !string.IsNullOrEmpty( theme.ColorOptions?.Primary ) )
        {
            sb
                .Append( ".nav-pills .nav-link.active," )
                .Append( ".nav-pills .show>.nav-link" )
                .Append( "{" )
                .Append( $"background-color: {Var( ThemeVariables.Color( "primary" ) )};" )
                .AppendLine( "}" );

            sb
                .Append( ".nav.nav-tabs .nav-item a.nav-link:not(.active)" )
                .Append( "{" )
                .Append( $"color: {Var( ThemeVariables.Color( "primary" ) )};" )
                .AppendLine( "}" );
        }
    }

    protected override void GenerateProgressStyles( StringBuilder sb, Theme theme, ThemeProgressOptions options )
    {
        if ( !string.IsNullOrEmpty( options?.BorderRadius ) )
        {
            sb.Append( ".progress" ).Append( "{" )
                .Append( $"border-radius: {GetBorderRadius( theme, options?.BorderRadius, Var( ThemeVariables.BorderRadius ) )};" )
                .AppendLine( "}" );
        }

        if ( !string.IsNullOrEmpty( theme.ColorOptions?.Primary ) )
        {
            sb.Append( ".progress-bar" ).Append( "{" )
                .Append( $"--bs-progress-bar-bg: {Var( ThemeVariables.Color( "primary" ) )};" )
                .AppendLine( "}" );
        }

        base.GenerateProgressStyles( sb, theme, options );
    }

    protected override void GenerateAlertStyles( StringBuilder sb, Theme theme, ThemeAlertOptions options )
    {
        if ( !string.IsNullOrEmpty( options?.BorderRadius ) )
        {
            sb.Append( ".alert" ).Append( "{" )
                .Append( $"border-radius: {GetBorderRadius( theme, options?.BorderRadius, Var( ThemeVariables.BorderRadius ) )};" )
                .AppendLine( "}" );
        }
    }

    protected override void GenerateBreadcrumbStyles( StringBuilder sb, Theme theme, ThemeBreadcrumbOptions options )
    {
        if ( !string.IsNullOrEmpty( options?.BorderRadius ) )
        {
            sb.Append( ".breadcrumb" ).Append( "{" )
                .Append( $"border-radius: {GetBorderRadius( theme, options?.BorderRadius, Var( ThemeVariables.BorderRadius ) )};" )
                .AppendLine( "}" );
        }

        if ( !string.IsNullOrEmpty( Var( ThemeVariables.BreadcrumbColor ) ) )
        {
            sb.Append( ".breadcrumb-item>a" ).Append( "{" )
                .Append( $"color: {Var( ThemeVariables.BreadcrumbColor )};" )
                .AppendLine( "}" );
        }
    }

    protected override void GenerateBadgeStyles( StringBuilder sb, Theme theme, ThemeBadgeOptions options )
    {
        if ( !string.IsNullOrEmpty( options?.BorderRadius ) )
        {
            sb.Append( ".badge:not(.rounded-pill)" ).Append( "{" )
                .Append( $"border-radius: {GetBorderRadius( theme, options?.BorderRadius, Var( ThemeVariables.BorderRadius ) )};" )
                .AppendLine( "}" );
        }
    }

    protected override void GeneratePaginationStyles( StringBuilder sb, Theme theme, ThemePaginationOptions options )
    {
        if ( !string.IsNullOrEmpty( options?.BorderRadius ) )
        {
            var borderRadius = GetBorderRadius( theme, options?.BorderRadius, Var( ThemeVariables.BorderRadius ) );

            sb.Append( ".page-item:first-child .page-link" ).Append( "{" )
                .Append( $"border-top-left-radius: {borderRadius};" )
                .Append( $"border-bottom-left-radius: {borderRadius};" )
                .AppendLine( "}" );

            sb.Append( ".page-item:last-child .page-link" ).Append( "{" )
                .Append( $"border-top-right-radius: {borderRadius};" )
                .Append( $"border-bottom-right-radius: {borderRadius};" )
                .AppendLine( "}" );
        }

        if ( !string.IsNullOrEmpty( options?.LargeBorderRadius ) )
        {
            var largeBorderRadius = GetBorderRadius( theme, options?.LargeBorderRadius, Var( ThemeVariables.BorderRadius ) );

            sb.Append( ".pagination-lg .page-item:first-child .page-link" ).Append( "{" )
                .Append( $"border-top-left-radius: {largeBorderRadius};" )
                .Append( $"border-bottom-left-radius: {largeBorderRadius};" )
                .AppendLine( "}" );

            sb.Append( ".pagination-lg .page-item:last-child .page-link" ).Append( "{" )
                .Append( $"border-top-right-radius: {largeBorderRadius};" )
                .Append( $"border-bottom-right-radius: {largeBorderRadius};" )
                .AppendLine( "}" );
        }

        if ( !string.IsNullOrEmpty( theme.ColorOptions?.Primary ) )
        {
            var primary = Var( ThemeVariables.Color( "primary" ), theme.ColorOptions.Primary );

            sb.Append( ".page-link" ).Append( "{" )
                .Append( $"color: {primary};" )
                .AppendLine( "}" );

            sb.Append( ".page-link:hover" ).Append( "{" )
                .Append( $"color: {ToHex( Darken( primary, 15f ) )};" )
                .AppendLine( "}" );

            sb.Append( ".page-item.active .page-link" ).Append( "{" )
                .Append( $"color: {ToHex( GetContrastColor( theme, primary ) )};" )
                .Append( $"background-color: {primary};" )
                .Append( $"border-color: {primary};" )
                .AppendLine( "}" );
        }
    }

    protected override void GenerateBarStyles( StringBuilder sb, Theme theme, ThemeBarOptions options )
    {
        foreach ( var (variant, _) in theme.ValidBackgroundColors )
        {
            var yiqColor = Var( ThemeVariables.BackgroundYiqColor( variant ) );

            if ( string.IsNullOrEmpty( yiqColor ) )
            {
                continue;
            }

            sb.Append( $".navbar.bg-{variant} .navbar-brand .nav-item .nav-link" ).Append( "{" )
                .Append( $"color: {yiqColor};" )
                .AppendLine( "}" );
        }

        if ( options is null )
        {
            return;
        }

        if ( options.ColorScope.HasFlag( ThemeBarColorScope.Horizontal ) )
        {
            GenerateHorizontalBarStyles( sb, theme, options.LightColors, "light" );
            GenerateHorizontalBarStyles( sb, theme, options.DarkColors, "dark" );
        }

        if ( options.ColorScope.HasFlag( ThemeBarColorScope.Vertical ) )
        {
            GenerateCssRule( sb, ".navbar[data-mode^=vertical]",
                (ThemeVariables.BarDarkBackground, Var( ThemeVariables.BarDarkBackground )),
                (ThemeVariables.BarDarkColor, Var( ThemeVariables.BarDarkColor )),
                (ThemeVariables.BarItemDarkActiveBackground, Var( ThemeVariables.BarItemDarkActiveBackground )),
                (ThemeVariables.BarItemDarkActiveColor, Var( ThemeVariables.BarItemDarkActiveColor )),
                (ThemeVariables.BarItemDarkHoverBackground, Var( ThemeVariables.BarItemDarkHoverBackground )),
                (ThemeVariables.BarItemDarkHoverColor, Var( ThemeVariables.BarItemDarkHoverColor )),
                (ThemeVariables.BarDropdownDarkBackground, Var( ThemeVariables.BarDropdownDarkBackground )),
                (ThemeVariables.BarBrandDarkBackground, Var( ThemeVariables.BarBrandDarkBackground )),
                (ThemeVariables.BarLightBackground, Var( ThemeVariables.BarLightBackground )),
                (ThemeVariables.BarLightColor, Var( ThemeVariables.BarLightColor )),
                (ThemeVariables.BarItemLightActiveBackground, Var( ThemeVariables.BarItemLightActiveBackground )),
                (ThemeVariables.BarItemLightActiveColor, Var( ThemeVariables.BarItemLightActiveColor )),
                (ThemeVariables.BarItemLightHoverBackground, Var( ThemeVariables.BarItemLightHoverBackground )),
                (ThemeVariables.BarItemLightHoverColor, Var( ThemeVariables.BarItemLightHoverColor )),
                (ThemeVariables.BarDropdownLightBackground, Var( ThemeVariables.BarDropdownLightBackground )),
                (ThemeVariables.BarBrandLightBackground, Var( ThemeVariables.BarBrandLightBackground )) );

            GenerateVerticalBarActiveStyles(
                sb,
                theme,
                ".navbar[data-mode^=vertical].navbar-light",
                options.LightColors?.ItemColorOptions );

            GenerateVerticalBarActiveStyles(
                sb,
                theme,
                ".navbar[data-mode^=vertical].navbar-dark",
                options.DarkColors?.ItemColorOptions );
        }
    }

    private void GenerateHorizontalBarStyles( StringBuilder sb, Theme theme, ThemeBarColorOptions colors, string contrast )
    {
        if ( colors is null )
        {
            return;
        }

        var selector = $".navbar[data-mode=horizontal].navbar-{contrast}";
        var itemColors = colors.ItemColorOptions;

        GenerateCssRule( sb, selector,
            ("background", string.IsNullOrEmpty( colors.BackgroundColor ) ? null : GetGradientBgValue( theme, colors.BackgroundColor, colors.GradientBlendPercentage )),
            ("color", colors.Color),
            ("--bs-navbar-color", colors.Color),
            ("--bs-navbar-brand-color", colors.Color),
            ("--bs-navbar-brand-hover-color", colors.Color),
            ("--bs-navbar-hover-color", itemColors?.HoverColor),
            ("--bs-navbar-active-color", itemColors?.ActiveColor) );

        var linkSelector = $"{selector} .navbar-nav .nav-item:not(.disabled) .nav-link:not(.disabled):not([aria-disabled=true])";

        GenerateCssRule( sb, $"{linkSelector}:hover, {linkSelector}:focus",
            ("background-color", itemColors?.HoverBackgroundColor) );

        GenerateCssRule( sb, $"{linkSelector}.active, {selector} .navbar-nav .nav-item.active:not(.disabled) .nav-link:not(.disabled):not([aria-disabled=true])",
            ("color", string.IsNullOrEmpty( itemColors?.ActiveColor ) ? null : "var(--bs-navbar-active-color)"),
            ("background-color", itemColors?.ActiveBackgroundColor) );

        GenerateCssRule( sb, $"{selector} .navbar-brand", ("background-color", colors.BrandColorOptions?.BackgroundColor) );
        GenerateCssRule( sb, $"{selector} .navbar-brand .nav-link:not(.disabled)", ("color", colors.Color) );
        GenerateCssRule( sb, $"{selector} .menu",
            ("--bs-menu-bg", colors.DropdownColorOptions?.BackgroundColor),
            ("--bs-menu-item-color", colors.Color),
            ("--bs-menu-item-hover-color", itemColors?.HoverColor),
            ("--bs-menu-item-hover-bg", itemColors?.HoverBackgroundColor),
            ("--bs-menu-item-active-color", itemColors?.ActiveColor),
            ("--bs-menu-item-active-bg", itemColors?.ActiveBackgroundColor) );
    }

    private void GenerateVerticalBarActiveStyles(
        StringBuilder sb,
        Theme theme,
        string selector,
        ThemeBarItemColorOptions colors )
    {
        var activeBackground = string.IsNullOrEmpty( colors?.ActiveBackgroundColor )
            ? Var( ThemeVariables.Color( "primary" ), "#0d6efd" )
            : ToHex( ParseColor( colors.ActiveBackgroundColor ) );

        var activeColor = string.IsNullOrEmpty( colors?.ActiveColor )
            ? ToHex( GetContrastColor( theme, activeBackground ) )
            : ToHex( ParseColor( colors.ActiveColor ) );

        sb.Append( selector ).Append( " .dropdown[data-visible] > .menu-container > .menu .menu-item.active," )
            .Append( selector ).Append( " .dropdown[data-visible] > .menu-container > .menu .menu-item:active," )
            .Append( selector ).Append( " .navbar-collapse > .nav > .nav-item > .nav-link.active," )
            .Append( selector ).Append( " .navbar-collapse > .nav > .nav-item > .dropdown[data-visible] > .nav-link.active" )
            .Append( "{" )
            .Append( $"color: {activeColor} !important;" )
            .Append( $"background: {activeBackground} !important;" )
            .AppendLine( "}" );
    }

    protected override void GenerateParagraphVariantStyles( StringBuilder sb, Theme theme, string variant, string inTextColor )
    {
        var textColor = variant == "body" && !string.IsNullOrEmpty( theme.BodyOptions?.TextColor )
            ? ParseColor( theme.BodyOptions.TextColor )
            : ParseColor( inTextColor );

        var hexTextColor = ToHex( textColor );
        var hexTextColorEmphasis = ToHex( ShadeColor( textColor, theme.TextColorOptions.EmphasisShadeWeight ?? 60 ) );

        sb.Append( $".fg-{variant}" )
            .Append( "{" )
            .Append( $"color: {hexTextColor} !important;" )
            .AppendLine( "}" );

        sb.Append( $".fg-emphasis-{variant}" )
            .Append( "{" )
            .Append( $"color: {hexTextColorEmphasis} !important;" )
            .AppendLine( "}" );
    }

    protected override void GenerateInputVariantStyles( StringBuilder sb, Theme theme, string variant, string inColor )
    {
        sb.Append( $".form-control-{variant}" )
            .Append( "{" )
            .Append( $"--bs-control-border-color: {inColor};" )
            .AppendLine( "}" );
    }

    protected override void GenerateListGroupItemStyles( StringBuilder sb, Theme theme, ThemeListGroupItemOptions options )
    {
        if ( !string.IsNullOrEmpty( theme.ColorOptions?.Primary ) )
        {
            var white = Var( ThemeVariables.White );
            var primary = Var( ThemeVariables.Color( "primary" ) );

            sb
                .Append( ".list-group-item.active" )
                .Append( "{" )
                .Append( $"color: {white};" )
                .Append( GetGradientBg( theme, primary, options?.GradientBlendPercentage ) )
                .Append( $"border-color: {primary};" )
                .AppendLine( "}" );
        }
    }

    protected override void GenerateListGroupItemVariantStyles( StringBuilder sb, Theme theme, string variant, string inBackgroundColor, string inColor, ThemeListGroupItemOptions options )
    {
        var backgroundColor = ParseColor( inBackgroundColor );
        var hoverBackgroundColor = Darken( backgroundColor, 5 );

        var background = ToHex( backgroundColor );
        var hoverBackground = ToHex( hoverBackgroundColor );
        var color = ToHex( ParseColor( inColor ) );

        var border = ToHex( TintColor(
            ParseColor( theme.ColorOptions[variant].Invoke() ),
            theme.BorderOptions?.SubtleTintWeight ?? 60 ) );

        var white = Var( ThemeVariables.White );

        sb
            .Append( $".list-group-item.theme-{variant}" )
            .Append( "{" )
            .Append( $"color: {color};" )
            .Append( GetGradientBg( theme, background, options?.GradientBlendPercentage ) )
            .Append( $"--bs-list-group-border-color: {border};" )
            .AppendLine( "}" );

        sb
            .Append( $".list-group-item.theme-{variant}.list-group-item-action:focus," )
            .Append( $".list-group-item.theme-{variant}.list-group-item-action:hover" )
            .Append( "{" )
            .Append( $"color: {color};" )
            .Append( GetGradientBg( theme, hoverBackground, options?.GradientBlendPercentage ) )
            .AppendLine( "}" );

        sb
            .Append( $".list-group-item.theme-{variant}.list-group-item-action.active" )
            .Append( "{" )
            .Append( $"color: {white};" )
            .Append( GetGradientBg( theme, color, options?.GradientBlendPercentage ) )
            .Append( $"border-color: {color};" )
            .AppendLine( "}" );
    }

    protected override void GenerateSpacingStyles( StringBuilder sb, Theme theme, ThemeSpacingOptions options )
    {
        if ( options is null )
        {
            return;
        }

        foreach ( var breakpoint in new[] { ("", "0"), ("sm", "576px"), ("md", "768px"), ("lg", "1024px"), ("xl", "1280px"), ("2xl", "1536px") } )
        {
            var prefix = string.IsNullOrEmpty( breakpoint.Item1 ) ? string.Empty : breakpoint.Item1 == "2xl" ? "\\32 xl\\:" : breakpoint.Item1 + "\\:";

            if ( breakpoint.Item1.Length > 0 )
            {
                sb.Append( $"@media (min-width: {breakpoint.Item2}){{" );
            }

            foreach ( var spacing in options )
            {
                var size = Bootstrap6ClassProvider.MapSpacingSize( spacing.Key );
                var length = spacing.Value();

                foreach ( var property in new[] { ("margin", "m"), ("padding", "p") } )
                {
                    GenerateCssRule( sb, $".{prefix}{property.Item2}-{size}", ( property.Item1, length ) );
                    GenerateCssRule( sb, $".{prefix}{property.Item2}t-{size}", ( $"{property.Item1}-top", length ) );
                    GenerateCssRule( sb, $".{prefix}{property.Item2}b-{size}", ( $"{property.Item1}-bottom", length ) );
                    GenerateCssRule( sb, $".{prefix}{property.Item2}s-{size}", ( $"{property.Item1}-inline-start", length ) );
                    GenerateCssRule( sb, $".{prefix}{property.Item2}e-{size}", ( $"{property.Item1}-inline-end", length ) );
                    GenerateCssRule( sb, $".{prefix}{property.Item2}x-{size}", ( $"{property.Item1}-inline", length ) );
                    GenerateCssRule( sb, $".{prefix}{property.Item2}y-{size}", ( $"{property.Item1}-block", length ) );
                }
            }

            if ( breakpoint.Item1.Length > 0 )
            {
                sb.Append( '}' );
            }
        }
    }

    protected override System.Drawing.Color GetContrastColor( Theme theme, string hexColor )
    {
        return GetBootstrapContrastColor( theme, ParseColor( hexColor ) );
    }

    protected override System.Drawing.Color GetContrastColor( Theme theme, System.Drawing.Color color )
    {
        return GetBootstrapContrastColor( theme, color );
    }

    private static bool IsThemeVariant( string variant )
    {
        return variant is "primary"
            or "secondary"
            or "success"
            or "info"
            or "warning"
            or "danger"
            or "light"
            or "dark";
    }

    private void SetBootstrapVariable( string name, string value )
    {
        if ( string.IsNullOrWhiteSpace( name ) || string.IsNullOrWhiteSpace( value ) )
        {
            return;
        }

        Variables[$"--bs-{name}"] = value;
    }

    private void SetBootstrapColorVariable( string name, string value ) => SetBootstrapVariable( name, value );

    private static System.Drawing.Color GetBootstrapContrastColor( Theme theme, System.Drawing.Color background )
    {
        var dark = HtmlColorCodeParser.TryParse( theme?.Black, out var darkColor ) ? darkColor : System.Drawing.Color.FromArgb( 52, 58, 64 );
        var light = HtmlColorCodeParser.TryParse( theme?.White, out var lightColor ) ? lightColor : System.Drawing.Color.White;

        return ColorUtilities.GetAccessibleContrastColor( background, dark, light, theme?.LuminanceThreshold ?? 150 );
    }

    #endregion
}