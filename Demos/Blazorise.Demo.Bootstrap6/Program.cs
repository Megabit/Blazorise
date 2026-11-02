#region Using directives
using System.Threading.Tasks;
using Blazorise.Bootstrap6;
using Blazorise.Icons.Bootstrap;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
#endregion

namespace Blazorise.Demo.Bootstrap6;

public class Program
{
    public static async Task Main( string[] args )
    {
        var builder = WebAssemblyHostBuilder.CreateDefault( args );

        builder.Services
            .SetupDemoServices( builder.Configuration["Licensing:ProductToken"], builder.Configuration["ReCaptchaSiteKey"] )
            .AddBootstrap6Providers()
            .AddBootstrapIcons();

        builder.RootComponents.Add<WasmApp>( "#app" );
        var host = builder.Build();

        await host.RunAsync();
    }
}