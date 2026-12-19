#region Using directives
using System.Threading.Tasks;
using Blazorise.Modules;
#endregion

namespace Blazorise.Demo.Services;

/// <summary>
/// Keeps the demo motion preference within the current application session.
/// </summary>
public sealed class DemoMotionService
{
    #region Members

    private readonly IJSUtilitiesModule jsUtilitiesModule;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes the demo preference from the configured accessibility options.
    /// </summary>
    /// <param name="jsUtilitiesModule">The shared browser utilities module.</param>
    /// <param name="options">The configured Blazorise options.</param>
    public DemoMotionService( IJSUtilitiesModule jsUtilitiesModule, BlazoriseOptions options )
    {
        this.jsUtilitiesModule = jsUtilitiesModule;
        ReducedMotion = options.AccessibilityOptions?.ReducedMotion ?? ReducedMotionMode.Never;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Applies the selected motion preference to the current browser document.
    /// </summary>
    /// <param name="reducedMotion">The selected reduced-motion mode.</param>
    /// <returns>A task that represents the update operation.</returns>
    public async Task SetReducedMotionAsync( ReducedMotionMode reducedMotion )
    {
        if ( ReducedMotion == reducedMotion )
        {
            return;
        }

        await jsUtilitiesModule.InitializeAccessibility( reducedMotion );

        ReducedMotion = reducedMotion;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the selected reduced-motion mode.
    /// </summary>
    public ReducedMotionMode ReducedMotion { get; private set; }

    #endregion
}