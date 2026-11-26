#region Using directives
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
#endregion

namespace Blazorise.Gantt;

/// <summary>
/// Base class for all Gantt chart view definitions.
/// </summary>
/// <typeparam name="TItem">The item type.</typeparam>
public class BaseGanttView<
    [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicProperties
        | DynamicallyAccessedMemberTypes.PublicFields
        | DynamicallyAccessedMemberTypes.PublicParameterlessConstructor
        | DynamicallyAccessedMemberTypes.NonPublicConstructors )] TItem> : ComponentBase
{
    /// <summary>
    /// Parent Gantt chart component.
    /// </summary>
    [CascadingParameter] public Gantt<TItem> Gantt { get; set; }

    /// <summary>
    /// Height of each timeline row in pixels.
    /// </summary>
    [Parameter] public double RowHeight { get; set; } = 44;

    /// <summary>
    /// Width of each timeline cell in pixels.
    /// </summary>
    [Parameter] public double TimelineCellWidth { get; set; } = 72;

    /// <summary>
    /// Number of extra slots shown before the anchor period.
    /// </summary>
    [Parameter] public int LeadingSlots { get; set; }

    /// <summary>
    /// Number of extra slots shown after the anchor period.
    /// </summary>
    [Parameter] public int TrailingSlots { get; set; }

    /// <summary>
    /// Template for rendering the row cell.
    /// </summary>
    [Parameter] public RenderFragment<GanttRowContext<TItem>> RowTemplate { get; set; }

    /// <summary>
    /// Template for rendering the timeline item bar.
    /// </summary>
    [Parameter] public RenderFragment<GanttItemContext<TItem>> ItemTemplate { get; set; }
}