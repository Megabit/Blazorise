#region Using directives
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Blazorise.Modules;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
#endregion

namespace Blazorise.PdfViewer;

/// <summary>
/// Coordinates PDF rendering and document actions in the browser.
/// </summary>
public class JSPdfViewerModule : BaseJSModule,
    IJSDestroyableModule
{
    #region Constructors

    /// <summary>
    /// Default module constructor.
    /// </summary>
    /// <param name="jsRuntime">JavaScript runtime instance.</param>
    /// <param name="versionProvider">Version provider.</param>
    /// <param name="options">Blazorise options.</param>
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( PdfModel ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( PdfPasswordRequestModel ) )]
    public JSPdfViewerModule( IJSRuntime jsRuntime, IVersionProvider versionProvider, BlazoriseOptions options )
        : base( jsRuntime, versionProvider, options )
    {
    }

    #endregion

    #region Methods

    /// <summary>
    /// Creates a browser viewer for the supplied PDF source and settings.
    /// </summary>
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( PdfViewerJSOptions ) )]
    public virtual async ValueTask Initialize( DotNetObjectReference<PdfViewer> dotNetObjectReference, ElementReference elementRef, string elementId, PdfViewerJSOptions options )
    {
        await InvokeVoidAsync( "initialize", dotNetObjectReference, elementRef, elementId, options );
    }

    /// <summary>
    /// Releases the viewer and its document resources.
    /// </summary>
    public virtual async ValueTask Destroy( ElementReference elementRef, string elementId )
    {
        await InvokeVoidAsync( "destroy", elementRef, elementId );
    }

    /// <summary>
    /// Applies changed viewer settings without recreating the component.
    /// </summary>
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( PdfViewerUpdateJSOptions ) )]
    public virtual async ValueTask UpdateOptions( ElementReference elementRef, string elementId, PdfViewerUpdateJSOptions options )
    {
        await InvokeVoidAsync( "updateOptions", elementRef, elementId, options );
    }

    /// <summary>
    /// Navigates to the page preceding the current one.
    /// </summary>
    public virtual async ValueTask PreviousPage( ElementReference elementRef, string elementId )
    {
        await InvokeVoidAsync( "prevPage", elementRef, elementId );
    }

    /// <summary>
    /// Navigates to the page following the current one.
    /// </summary>
    public virtual async ValueTask NextPage( ElementReference elementRef, string elementId )
    {
        await InvokeVoidAsync( "nextPage", elementRef, elementId );
    }

    /// <summary>
    /// Displays a specific one-based document page.
    /// </summary>
    public virtual async ValueTask GoToPage( ElementReference elementRef, string elementId, int pageNumber )
    {
        await InvokeVoidAsync( "goToPage", elementRef, elementId, pageNumber );
    }

    /// <summary>
    /// Changes the magnification used to render PDF pages.
    /// </summary>
    public virtual async ValueTask SetScale( ElementReference elementRef, string elementId, double scale )
    {
        await InvokeVoidAsync( "setScale", elementRef, elementId, scale );
    }

    /// <summary>
    /// Opens the browser print flow for the document source.
    /// </summary>
    public virtual async ValueTask Print( ElementReference elementRef, string elementId, string source )
    {
        await InvokeVoidAsync( "print", elementRef, elementId, source );
    }

    /// <summary>
    /// Downloads the document source under the requested filename.
    /// </summary>
    public virtual async ValueTask Download( ElementReference elementRef, string elementId, string source, string fileName )
    {
        await InvokeVoidAsync( "download", elementRef, elementId, source, fileName );
    }

    #endregion

    #region Properties

    /// <inheritdoc/>
    public override string ModuleFileName => $"./_content/Blazorise.PdfViewer/pdfviewer.js?v={VersionProvider.Version}";

    #endregion
}