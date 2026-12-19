#region Using directives
using System.Threading.Tasks;
using Blazorise.Extensions;
using Blazorise.Utilities;
using Microsoft.AspNetCore.Components;
#endregion

namespace Blazorise.Bootstrap6.Components;

public partial class Modal : Blazorise.Modal
{
    #region Members

    private ComponentParameterInfo<bool> paramFocusTrap;

    #endregion

    #region Methods

    /// <inheritdoc />
    public override Task SetParametersAsync( ParameterView parameters )
    {
        parameters.TryGetParameter( FocusTrap, out paramFocusTrap );

        return base.SetParametersAsync( parameters );
    }

    /// <inheritdoc />
    protected override void BuildClasses( ClassBuilder builder )
    {
        builder.Append( "dialog-scrollable", Scrollable );
        builder.Append( "dialog-instant", !Animated );
        builder.Append( "dialog-nonmodal", !EffectiveFocusTrap );

        base.BuildClasses( builder );
    }

    #endregion

    #region Properties

    protected bool EffectiveFocusTrap => paramFocusTrap.Defined ? FocusTrap : Options?.ModalFocusTrap ?? true;

    protected bool ShouldRenderBackdrop => !EffectiveFocusTrap && ShowBackdrop && ( IsVisible || State.Hiding );

    protected string BackdropElementId => $"{ElementId}-backdrop";

    protected string ModalString => EffectiveFocusTrap ? "true" : "false";

    protected string BackdropString => ShowBackdrop ? "true" : "false";

    [Inject] protected BlazoriseOptions Options { get; set; }

    #endregion
}