#region Using directives
using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Blazorise.Scheduler.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
#endregion

namespace Blazorise.Scheduler.Components;

/// <summary>
/// Represents an all-day item in a scheduler, allowing interaction through click and drag events.
/// </summary>
/// <typeparam name="TItem">Represents the type of data displayed in the all-day slot, enabling customization of the item content.</typeparam>
public partial class _SchedulerDayAllDayItem<
    [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicProperties
        | DynamicallyAccessedMemberTypes.PublicFields
        | DynamicallyAccessedMemberTypes.PublicParameterlessConstructor
        | DynamicallyAccessedMemberTypes.NonPublicConstructors )] TItem>
{
    #region Members

    /// <summary>
    /// Defines a static readonly instance of SchedulerItemStyling with a default background set to Info.
    /// </summary>
    private static readonly SchedulerItemStyling DefaultItemStyling = new SchedulerItemStyling
    {
        Background = Background.Info,
        TextSize = FluentConstants.TextSizeExtraSmall,
    };

    #endregion

    #region Methods

    /// <summary>
    /// Handles the click event on the all-day item and invokes the <see cref="Clicked"/> callback.
    /// </summary>
    protected Task OnSlotClicked()
    {
        if ( Clicked is null )
            return Task.CompletedTask;

        return Clicked.Invoke( Item );
    }

    /// <summary>
    /// Handles the drag start event for the all-day item.
    /// </summary>
    /// <param name="e">The drag event arguments.</param>
    /// <param name="item">The item being dragged.</param>
    protected Task OnItemDragStart( DragEventArgs e, TItem item )
    {
        return Scheduler.StartDrag( item, Section, DragAnchorDate );
    }

    private string GetItemClass( string customClass )
    {
        if ( string.IsNullOrEmpty( customClass ) )
            return "b-scheduler-allday-item";


        return $"-scheduler-allday-item {customClass}";
    }

    private string GetItemStyle( string customStyle )
    {
        return customStyle;
    }

    private SchedulerItemStyling GetItemStyling( TItem item )
    {
        if ( Scheduler?.ItemStyling is null )
            return DefaultItemStyling;

        var itemStyling = new SchedulerItemStyling
        {
            Background = Background.Info,
            TextSize = FluentConstants.TextSizeExtraSmall,
        };

        Scheduler.ItemStyling( item, itemStyling );

        return itemStyling;
    }

    private Background GetItemBackground( SchedulerItemStyling itemStyling )
    {
        return HasCustomBackgroundStyle( itemStyling.Style )
            ? Background.Default
            : itemStyling.Background;
    }

    private static bool HasCustomBackgroundStyle( string style )
    {
        return style?.Contains( "background", StringComparison.OrdinalIgnoreCase ) == true;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Returns a string indicating whether the Scheduler is draggable. It returns 'true' if draggable, otherwise 'false'.
    /// </summary>
    private string DraggableAttribute => Scheduler?.Editable == true && Scheduler?.Draggable == true ? "true" : "false";

    /// <summary>
    /// Provides access to the parent <see cref="Scheduler{TItem}"/> component.
    /// </summary>
    [CascadingParameter] public Scheduler<TItem> Scheduler { get; set; }

    /// <summary>
    /// Specifies the data item displayed in this all-day slot.
    /// </summary>
    [Parameter] public TItem Item { get; set; }

    /// <summary>
    /// Determines whether the item overflows from the previous day.
    /// </summary>
    [Parameter] public bool OverflowingFromStart { get; set; }

    /// <summary>
    /// Determines whether the item overflows into the next day.
    /// </summary>
    [Parameter] public bool OverflowingOnEnd { get; set; }

    /// <summary>
    /// Specifies the flag that indicates whether the item occurs repeatedly.
    /// </summary>
    [Parameter] public bool IsRecurring { get; set; }

    /// <summary>
    /// Specifies the date under the pointer when dragging starts, used by month view to preserve multi-day item offsets.
    /// </summary>
    [Parameter] public DateOnly? DragAnchorDate { get; set; }

    /// <summary>
    /// Callback triggered when the item is clicked.
    /// </summary>
    [Parameter] public Func<TItem, Task> Clicked { get; set; }

    /// <summary>
    /// Specifies the area to be used when initiating transactional operations.
    /// </summary>
    [Parameter] public SchedulerSection Section { get; set; }

    #endregion
}