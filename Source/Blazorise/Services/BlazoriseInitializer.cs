#region Using directives
using System.Threading.Tasks;
using Blazorise.Modules;
#endregion

namespace Blazorise;

/// <summary>
/// Applies global Blazorise options to the application's browser document.
/// </summary>
internal sealed class BlazoriseInitializer
{
    #region Members

    private readonly IJSUtilitiesModule jsUtilitiesModule;

    private readonly ReducedMotionMode reducedMotion;

    private Task initializationTask;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new application initializer.
    /// </summary>
    /// <param name="jsUtilitiesModule">The shared browser utilities module.</param>
    /// <param name="options">The global Blazorise options.</param>
    public BlazoriseInitializer( IJSUtilitiesModule jsUtilitiesModule, BlazoriseOptions options )
    {
        this.jsUtilitiesModule = jsUtilitiesModule;
        reducedMotion = options.AccessibilityOptions?.ReducedMotion ?? ReducedMotionMode.Never;

        // System mode is already handled by CSS and the shared animation helpers.
        if ( reducedMotion == ReducedMotionMode.System )
        {
            initializationTask = Task.CompletedTask;
        }
    }

    #endregion

    #region Methods

    /// <summary>
    /// Applies the application policy, sharing one operation between first renders.
    /// </summary>
    /// <returns>A task that represents the initialization operation.</returns>
    public async Task InitializeAsync()
    {
        var task = initializationTask ??= jsUtilitiesModule.InitializeAccessibility( reducedMotion ).AsTask();

        try
        {
            await task;
        }
        catch
        {
            if ( ReferenceEquals( initializationTask, task ) )
            {
                initializationTask = null;
            }

            throw;
        }
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets whether the application policy is ready.
    /// </summary>
    public bool Initialized => initializationTask?.IsCompletedSuccessfully == true;

    #endregion
}