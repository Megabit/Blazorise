#region Using directives
using System.Threading.Tasks;
using Blazorise.Modules;
using Microsoft.JSInterop;
#endregion

namespace Blazorise.Tests.bUnit;

internal sealed class MockJsUtilitiesModule : JSUtilitiesModule
{
    public MockJsUtilitiesModule( IJSRuntime jsRuntime, IVersionProvider versionProvider, BlazoriseOptions options )
        : base( jsRuntime, versionProvider, options )
    {
    }

    public override ValueTask InitializeAccessibility( ReducedMotionMode reducedMotion ) => ValueTask.CompletedTask;
}