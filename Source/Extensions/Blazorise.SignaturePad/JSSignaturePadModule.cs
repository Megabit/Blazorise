#region Using directives
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Blazorise.Modules;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
#endregion

namespace Blazorise.SignaturePad
{
    /// <summary>
    /// Default implementation of the signature pad JS module.
    /// </summary>
    public class JSSignaturePadModule : BaseJSModule,
        IJSDestroyableModule
    {
        #region Constructors

        /// <summary>
        /// Default module constructor.
        /// </summary>
        /// <param name="jsRuntime">JavaScript runtime instance.</param>
        /// <param name="versionProvider">Version provider.</param>
        /// <param name="options">Blazorise options.</param>
        public JSSignaturePadModule( IJSRuntime jsRuntime, IVersionProvider versionProvider, BlazoriseOptions options )
            : base( jsRuntime, versionProvider, options )
        {
        }

        #endregion

        #region Methods

        /// <summary>
        /// Attaches the browser signature pad to its canvas and applies its initial settings.
        /// </summary>
        [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( SignaturePadJSOptions ) )]
        public virtual async ValueTask Initialize( DotNetObjectReference<SignaturePad> dotNetObjectReference, ElementReference elementRef, string elementId, SignaturePadJSOptions options )
        {
            var moduleInstance = await Module;

            await moduleInstance.InvokeVoidAsync( "initialize", dotNetObjectReference, elementRef, elementId, options );
        }

        /// <summary>
        /// Releases browser resources associated with a signature canvas.
        /// </summary>
        public virtual async ValueTask Destroy( ElementReference canvasRef, string elementId )
        {
            var moduleInstance = await Module;

            await moduleInstance.InvokeVoidAsync( "destroy", canvasRef, elementId );
        }

        /// <summary>
        /// Applies changed drawing and export settings without recreating the canvas.
        /// </summary>
        [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties, typeof( SignaturePadUpdateJSOptions ) )]
        public virtual async ValueTask UpdateOptions( ElementReference elementRef, string elementId, SignaturePadUpdateJSOptions options )
        {
            var moduleInstance = await Module;

            await moduleInstance.InvokeVoidAsync( "updateOptions", elementRef, elementId, options );
        }

        /// <summary>
        /// Removes every stroke from the selected canvas.
        /// </summary>
        public virtual async ValueTask Clear( ElementReference canvasRef, string elementId )
        {
            var moduleInstance = await Module;

            await moduleInstance.InvokeVoidAsync( "clear", canvasRef, elementId );
        }

        /// <summary>
        /// Removes the most recent stroke and returns the updated image data URL.
        /// </summary>
        public virtual async ValueTask<string> Undo( ElementReference canvasRef, string elementId )
        {
            var moduleInstance = await Module;

            return await moduleInstance.InvokeAsync<string>( "undo", canvasRef, elementId );
        }

        /// <summary>
        /// Reads the JavaScript signature-pad instance associated with the canvas.
        /// </summary>
        public virtual async ValueTask<SignaturePad> GetData( ElementReference canvasRef )
        {
            var moduleInstance = await Module;

            return await moduleInstance.InvokeAsync<SignaturePad>( "getData", canvasRef );
        }

        /// <summary>
        /// Replaces the canvas contents with encoded signature data.
        /// </summary>
        public virtual async ValueTask SetData( ElementReference canvasRef, string elementId, byte[] data )
        {
            var moduleInstance = await Module;

            await moduleInstance.InvokeVoidAsync( "setData", canvasRef, elementId, data );
        }

        #endregion

        #region Properties

        /// <inheritdoc/>
        public override string ModuleFileName => $"./_content/Blazorise.SignaturePad/signaturepad.js?v={VersionProvider.Version}";

        #endregion
    }
}