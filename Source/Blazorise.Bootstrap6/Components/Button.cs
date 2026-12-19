#region Using directives
using Microsoft.AspNetCore.Components;
#endregion

namespace Blazorise.Bootstrap6.Components;

public class Button : Blazorise.Button
{
    #region Methods

    /// <inheritdoc />
    protected override RenderFragment ProvideDefaultLoadingTemplate()
    {
        return builder =>
        {
            builder.OpenElement( 0, "span" );
            builder.AddAttribute( 1, "class", "spinner-border spinner-border-sm" );
            builder.AddAttribute( 2, "aria-hidden", "true" );
            builder.CloseElement();
            builder.AddContent( 3, ChildContent );
        };
    }

    #endregion
}