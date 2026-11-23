#region Using directives
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Blazorise.Modules;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
#endregion

namespace Blazorise.Maps;

internal class JSMapModule : BaseJSModule, IJSDestroyableModule
{
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( MapJSOptions ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( MapLayerDefinition ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( MapMarkerDefinition ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( MapCoordinate ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( MapBounds ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( MapPoint ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( MapSize ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( MapView ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( MapShapeStyle ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( MapMarkerIcon ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( MapOptions ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( MapControlOptions ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( MapAnimationOptions ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( MapFitBoundsOptions ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( MapViewUpdatedEventArgs ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( MapMouseEventArgs ) )]
    public JSMapModule( IJSRuntime jsRuntime, IVersionProvider versionProvider, BlazoriseOptions options )
        : base( jsRuntime, versionProvider, options )
    {
    }

    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( MapJSOptions ) )]
    public ValueTask Initialize( DotNetObjectReference<MapAdapter> adapterReference, ElementReference elementRef, string elementId, MapJSOptions options )
        => InvokeSafeVoidAsync( "initialize", adapterReference, elementRef, elementId, options );

    public ValueTask Destroy( ElementReference elementRef, string elementId )
        => InvokeSafeVoidAsync( "destroy", elementRef, elementId );

    public ValueTask SetView( ElementReference elementRef, string elementId, MapView view, MapAnimationOptions options )
        => InvokeSafeVoidAsync( "setView", elementRef, elementId, view, options );

    public ValueTask PanTo( ElementReference elementRef, string elementId, MapCoordinate center, MapAnimationOptions options )
        => InvokeSafeVoidAsync( "panTo", elementRef, elementId, center, options );

    public ValueTask FitBounds( ElementReference elementRef, string elementId, MapBounds bounds, MapFitBoundsOptions options )
        => InvokeSafeVoidAsync( "fitBounds", elementRef, elementId, bounds, options );

    public ValueTask ZoomIn( ElementReference elementRef, string elementId )
        => InvokeSafeVoidAsync( "zoomIn", elementRef, elementId );

    public ValueTask ZoomOut( ElementReference elementRef, string elementId )
        => InvokeSafeVoidAsync( "zoomOut", elementRef, elementId );

    public ValueTask InvalidateSize( ElementReference elementRef, string elementId )
        => InvokeSafeVoidAsync( "invalidateSize", elementRef, elementId );

    public ValueTask SetLayer( ElementReference elementRef, string elementId, MapLayerDefinition layer )
        => InvokeSafeVoidAsync( "setLayer", elementRef, elementId, layer );

    public ValueTask RemoveLayer( ElementReference elementRef, string elementId, string layerId )
        => InvokeSafeVoidAsync( "removeLayer", elementRef, elementId, layerId );

    public ValueTask<MapView> GetView( ElementReference elementRef, string elementId )
        => InvokeSafeAsync<MapView>( "getView", elementRef, elementId );

    public ValueTask<MapBounds> GetBounds( ElementReference elementRef, string elementId )
        => InvokeSafeAsync<MapBounds>( "getBounds", elementRef, elementId );

    /// <inheritdoc/>
    public override string ModuleFileName => $"./_content/Blazorise.Maps/blazorise.maps.js?v={VersionProvider.Version}";
}