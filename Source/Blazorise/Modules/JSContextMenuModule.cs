#region Using directives
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
#endregion

namespace Blazorise.Modules;

/// <summary>
/// Default implementation of the context menu JS module.
/// </summary>
public class JSContextMenuModule : BaseJSModule, IJSContextMenuModule
{
    #region Constructors

    /// <summary>
    /// Default module constructor.
    /// </summary>
    /// <param name="jsRuntime">JavaScript runtime instance.</param>
    /// <param name="versionProvider">Version provider.</param>
    /// <param name="options">Blazorise options.</param>
    public JSContextMenuModule( IJSRuntime jsRuntime, IVersionProvider versionProvider, BlazoriseOptions options )
        : base( jsRuntime, versionProvider, options )
    {
    }

    #endregion

    #region Methods

    /// <inheritdoc/>
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( ContextMenuJSOptions ) )]
    public virtual ValueTask Initialize( ElementReference elementRef, string elementId, string menuElementId, double? clientX, double? clientY, string contextElementSelector, ContextMenuJSOptions options )
        => InvokeSafeVoidAsync( "initialize", elementRef, elementId, menuElementId, clientX, clientY, contextElementSelector, options );

    /// <inheritdoc/>
    public virtual ValueTask RestoreFocus( ElementReference elementRef, string elementId )
        => InvokeSafeVoidAsync( "restoreFocus", elementRef, elementId );

    /// <inheritdoc/>
    public virtual async ValueTask Destroy( ElementReference elementRef, string elementId )
    {
        if ( IsUnsafe )
            return;

        await InvokeSafeVoidAsync( "destroy", elementRef, elementId );
    }

    #endregion

    #region Properties

    /// <inheritdoc/>
    public override string ModuleFileName => $"./_content/Blazorise/contextMenu.js?v={VersionProvider.Version}";

    #endregion
}