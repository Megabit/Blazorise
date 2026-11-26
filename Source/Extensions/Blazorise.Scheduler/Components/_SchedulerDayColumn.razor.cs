#region Using directives
using System.Diagnostics.CodeAnalysis;
#endregion

namespace Blazorise.Scheduler.Components;

/// <summary>
/// Declares the model member requirements of this Razor component.
/// </summary>
public partial class _SchedulerDayColumn<
    [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicProperties
        | DynamicallyAccessedMemberTypes.PublicFields
        | DynamicallyAccessedMemberTypes.PublicParameterlessConstructor
        | DynamicallyAccessedMemberTypes.NonPublicConstructors )] TItem>
{
}