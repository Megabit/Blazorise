#region Using directives
using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
#endregion

namespace Blazorise.Scheduler;

/// <summary>
/// Represents a base class for a scheduler view component, allowing customization of time settings and scheduling parameters.
/// </summary>
/// <typeparam name="TItem">Specifies the type of items that the scheduler will manage, enabling flexibility in the data being scheduled.</typeparam>
public class BaseSchedulerView<
    [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicProperties
        | DynamicallyAccessedMemberTypes.PublicFields
        | DynamicallyAccessedMemberTypes.PublicParameterlessConstructor
        | DynamicallyAccessedMemberTypes.NonPublicConstructors )] TItem> : ComponentBase
{
    #region Properties

    /// <summary>
    /// Specifies the scheduler component that the view belongs to.
    /// </summary>
    [CascadingParameter] public Scheduler<TItem> Scheduler { get; set; }

    /// <summary>
    /// Specifies the first hour displayed in the view. Defaults to <c>TimeOnly.MinValue</c>.
    /// </summary>
    [Parameter] public TimeOnly? StartTime { get; set; }

    /// <summary>
    /// Specifies when the day ends. Defaults to <c>TimeOnly.MaxValue</c>.
    /// </summary>
    [Parameter] public TimeOnly? EndTime { get; set; }

    /// <summary>
    /// Represents the start time of a workday, using a nullable TimeOnly type. It allows for the specification of a workday's beginning time.
    /// </summary>
    [Parameter] public TimeOnly? WorkDayStart { get; set; }

    /// <summary>
    /// Represents the optional end time of a workday as a TimeOnly value. It can be null if not specified.
    /// </summary>
    [Parameter] public TimeOnly? WorkDayEnd { get; set; }

    /// <summary>
    /// Specifies the number of slots available per cell, defaulting to 2. This parameter can be adjusted to change the cell configuration.
    /// </summary>
    [Parameter] public int SlotsPerCell { get; set; } = 2;

    /// <summary>
    /// Specifies the height of the header cell in pixels. The default value is set to 60.
    /// </summary>
    [Parameter] public double HeaderCellHeight { get; set; } = 60;

    /// <summary>
    /// Specifies the first day of the week used for date calculations.
    /// </summary>
    [Parameter] public DayOfWeek FirstDayOfWeek { get; set; } = DayOfWeek.Sunday;

    /// <summary>
    /// Specifies the height of the view in pixels. This property is optional and can be set to null if no specific height is required.
    /// </summary>
    [Parameter] public double? ViewHeight { get; set; }

    /// <summary>
    /// Defines a template for rendering regular items in a scheduler view.
    /// </summary>
    [Parameter] public RenderFragment<SchedulerItemContext<TItem>> ItemTemplate { get; set; }

    /// <summary>
    /// Defines a template for rendering all-day items in a scheduler view.
    /// </summary>
    [Parameter] public RenderFragment<SchedulerAllDayItemContext<TItem>> AllDayItemTemplate { get; set; }

    /// <summary>
    /// Defines a template for customizing slot styling in a scheduler view.
    /// The fragment output is ignored; use the provided context to update the slot <see cref="SchedulerSlotContext.Styling"/>.
    /// </summary>
    [Parameter] public RenderFragment<SchedulerSlotContext> SlotStylingTemplate { get; set; }

    #endregion
}