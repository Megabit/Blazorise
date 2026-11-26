#region Using directives
using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
#endregion

namespace Blazorise.Gantt;

/// <summary>
/// Week view configuration.
/// </summary>
/// <typeparam name="TItem">The item type.</typeparam>
public partial class GanttWeekView<
    [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicProperties
        | DynamicallyAccessedMemberTypes.PublicFields
        | DynamicallyAccessedMemberTypes.PublicParameterlessConstructor
        | DynamicallyAccessedMemberTypes.NonPublicConstructors )] TItem> : BaseGanttView<TItem>
{
    /// <summary>
    /// Specifies the first day of the week used for date calculations.
    /// </summary>
    [Parameter] public DayOfWeek? FirstDayOfWeek { get; set; }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        Gantt?.NotifyGanttWeekView( this );

        base.OnInitialized();
    }
}