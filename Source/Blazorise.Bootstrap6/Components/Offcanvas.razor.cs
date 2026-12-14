#region Using directives
using System.Threading.Tasks;
using Blazorise.Modules;
using Blazorise.Utilities;
using Microsoft.AspNetCore.Components;
#endregion

namespace Blazorise.Bootstrap6.Components;

public partial class Offcanvas : Blazorise.Offcanvas
{
    #region Methods

    /// <inheritdoc />
    protected override void BuildClasses( ClassBuilder builder )
    {
        builder.Append( "drawer-instant", !Animated );

        base.BuildClasses( builder );
    }

    /// <inheritdoc />
    protected override async Task HandleVisibilityStyles( bool visible )
    {
        ExecuteAfterRender( async () =>
        {
            if ( visible )
            {
                await JSModalModule.OpenModal( ElementRef, false );
            }
            else
            {
                await JSModalModule.CloseModal( ElementRef );
            }
        } );

        await base.HandleVisibilityStyles( visible );
    }

    #endregion

    #region Properties

    /// <inheritdoc />
    protected override bool ShouldAutoGenerateId => true;

    protected string BackdropString => ShowBackdrop ? "true" : "false";

    [Inject] public IJSModalModule JSModalModule { get; set; }

    #endregion
}