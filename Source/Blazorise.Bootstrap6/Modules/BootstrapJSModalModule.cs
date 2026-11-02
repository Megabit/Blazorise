#region Using directives
using Blazorise.Modules;
using Microsoft.JSInterop;
#endregion

namespace Blazorise.Bootstrap6.Modules;

internal class BootstrapJSModalModule : JSModalModule
{
    public BootstrapJSModalModule( IJSRuntime jsRuntime, IVersionProvider versionProvider, BlazoriseOptions options )
        : base( jsRuntime, versionProvider, options )
    {
    }

    public override string ModuleFileName => $"./_content/Blazorise.Bootstrap6/modal.js?v={VersionProvider.Version}";
}