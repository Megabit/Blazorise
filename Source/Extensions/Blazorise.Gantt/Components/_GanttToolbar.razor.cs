#region Using directives
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Blazorise.Gantt.Extensions;
using Blazorise.Localization;
using Blazorise.Utilities;
using Microsoft.AspNetCore.Components;
#endregion

namespace Blazorise.Gantt.Components;

/// <summary>
/// Internal toolbar renderer for <see cref="Gantt{TItem}"/>.
/// </summary>
/// <typeparam name="TItem">The item type.</typeparam>
public partial class _GanttToolbar<
    [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicProperties
        | DynamicallyAccessedMemberTypes.PublicFields
        | DynamicallyAccessedMemberTypes.PublicParameterlessConstructor
        | DynamicallyAccessedMemberTypes.NonPublicConstructors )] TItem> : BaseComponent, IDisposable
{
    #region Members

    #endregion

    #region Methods

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        LocalizerService.LocalizationChanged += OnLocalizationChanged;

        base.OnInitialized();
    }

    /// <inheritdoc />
    protected override void Dispose( bool disposing )
    {
        if ( disposing )
        {
            LocalizerService.LocalizationChanged -= OnLocalizationChanged;
        }
    }

    /// <inheritdoc />
    protected override void BuildClasses( ClassBuilder builder )
    {
        builder.Append( "b-gantt-toolbar" );

        base.BuildClasses( builder );
    }

    private async void OnLocalizationChanged( object sender, EventArgs e )
    {
        await InvokeAsync( StateHasChanged );
    }

    private Task OnPreviousClick() => PreviousClicked.InvokeAsync();

    private Task OnNextClick() => NextClicked.InvokeAsync();

    private Task OnTodayClick() => TodayClicked.InvokeAsync();

    private Task OnDayViewClick() => DayViewClicked.InvokeAsync();

    private Task OnWeekViewClick() => WeekViewClicked.InvokeAsync();

    private Task OnMonthViewClick() => MonthViewClicked.InvokeAsync();

    private Task OnYearViewClick() => YearViewClicked.InvokeAsync();

    private Task OnAddTaskClick() => AddTaskClicked.InvokeAsync();

    private Task OnExpandAllClick() => ExpandAllClicked.InvokeAsync();

    private Task OnCollapseAllClick() => CollapseAllClicked.InvokeAsync();

    private Task OnSearchTextValueChanged( string value ) => SearchTextChanged.InvokeAsync( value );

    private Task OnColumnVisibilityChanged( string key, bool value )
        => ColumnVisibilityChanged.InvokeAsync( new GanttColumnVisibilityChangedEventArgs( key, value ) );

    #endregion

    #region Properties

    private string RangeText
    {
        get
        {
            if ( TimelineRangeStart.HasValue && TimelineRangeEnd.HasValue )
            {
                return FormatTimelineRangeText( TimelineRangeStart.Value, TimelineRangeEnd.Value );
            }

            if ( SelectedView == GanttView.Week )
            {
                var start = SelectedDate.StartOfWeek( FirstDayOfWeek );
                var end = start.AddDays( 6 );

                return Localizer.Localize( Gantt.Localizers?.ToolbarRangeLocalizer, "{0:MMM dd} - {1:MMM dd, yyyy}", start, end );
            }

            if ( SelectedView == GanttView.Month )
            {
                return Localizer.Localize( Gantt.Localizers?.ToolbarRangeLocalizer, "{0:MMMM yyyy}", SelectedDate );
            }

            if ( SelectedView == GanttView.Year )
            {
                return Localizer.Localize( Gantt.Localizers?.ToolbarRangeLocalizer, "{0:yyyy}", SelectedDate );
            }

            return Localizer.Localize( Gantt.Localizers?.ToolbarRangeLocalizer, "{0:MMMM dd, yyyy}", SelectedDate );
        }
    }

    private bool ShowViewButtons => ShowDayViewButton || ShowWeekViewButton || ShowMonthViewButton || ShowYearViewButton;

    private string FormatTimelineRangeText( DateTime rangeStart, DateTime rangeEnd )
    {
        if ( SelectedView == GanttView.Day )
        {
            var displayEnd = rangeEnd > rangeStart
                ? rangeEnd.AddHours( -1 )
                : rangeEnd;

            return Localizer.Localize( Gantt.Localizers?.ToolbarRangeLocalizer, "{0:MMM dd, yyyy HH:mm} - {1:MMM dd, yyyy HH:mm}", rangeStart, displayEnd );
        }

        if ( SelectedView == GanttView.Year )
        {
            var displayEnd = rangeEnd > rangeStart
                ? YearViewTimelineScale == GanttYearViewTimelineScale.Week
                    ? rangeEnd.AddDays( -7 )
                    : rangeEnd.AddMonths( -1 )
                : rangeEnd;

            var rangeStartYear = YearViewTimelineScale == GanttYearViewTimelineScale.Week
                ? GetWeekYear( rangeStart )
                : rangeStart.Year;

            var displayEndYear = YearViewTimelineScale == GanttYearViewTimelineScale.Week
                ? GetWeekYear( displayEnd )
                : displayEnd.Year;

            return rangeStartYear == displayEndYear
                ? Localizer.Localize( Gantt.Localizers?.ToolbarRangeLocalizer, "{0}", rangeStartYear )
                : Localizer.Localize( Gantt.Localizers?.ToolbarRangeLocalizer, "{0} - {1}", rangeStartYear, displayEndYear );
        }

        var end = rangeEnd > rangeStart
            ? rangeEnd.AddDays( -1 )
            : rangeEnd;

        return Localizer.Localize( Gantt.Localizers?.ToolbarRangeLocalizer, "{0:MMM dd} - {1:MMM dd, yyyy}", rangeStart, end );
    }

    private int GetWeekYear( DateTime value )
    {
        var date = value.Date;

        if ( date >= GetFirstWeekStartOfYear( date.Year + 1 ) )
            return date.Year + 1;

        if ( date < GetFirstWeekStartOfYear( date.Year ) )
            return date.Year - 1;

        return date.Year;
    }

    private DateTime GetFirstWeekStartOfYear( int year )
        => GetStartOfWeek( new DateTime( year, 1, 4 ), FirstDayOfWeek );

    private static DateTime GetStartOfWeek( DateTime value, DayOfWeek firstDayOfWeek )
    {
        var dayStart = value.Date;
        var diff = ( 7 + ( dayStart.DayOfWeek - firstDayOfWeek ) ) % 7;

        return dayStart.AddDays( -diff );
    }

    /// <summary>
    /// Gets the text localizer used for toolbar labels.
    /// </summary>
    [Inject] protected ITextLocalizer<Gantt<TItem>> Localizer { get; set; }

    /// <summary>
    /// Gets the localization service used to react to culture changes.
    /// </summary>
    [Inject] protected ITextLocalizerService LocalizerService { get; set; }

    /// <summary>
    /// Gets the parent Gantt component.
    /// </summary>
    [CascadingParameter] public Gantt<TItem> Gantt { get; set; }

    /// <summary>
    /// Specifies the currently displayed date.
    /// </summary>
    [Parameter] public DateOnly SelectedDate { get; set; }

    /// <summary>
    /// Specifies the active Gantt view.
    /// </summary>
    [Parameter] public GanttView SelectedView { get; set; }

    /// <summary>
    /// Specifies the visible timeline range start used for toolbar range text.
    /// </summary>
    [Parameter] public DateTime? TimelineRangeStart { get; set; }

    /// <summary>
    /// Specifies the visible timeline range end used for toolbar range text.
    /// </summary>
    [Parameter] public DateTime? TimelineRangeEnd { get; set; }

    /// <summary>
    /// Specifies the timeline scale used by the year view.
    /// </summary>
    [Parameter] public GanttYearViewTimelineScale YearViewTimelineScale { get; set; } = GanttYearViewTimelineScale.Month;

    /// <summary>
    /// Specifies the first day of the week used for date calculations.
    /// </summary>
    [Parameter] public DayOfWeek FirstDayOfWeek { get; set; }

    /// <summary>
    /// Determines whether toolbar navigation buttons are enabled.
    /// </summary>
    [Parameter] public bool NavigationEnabled { get; set; } = true;

    /// <summary>
    /// Specifies the search text used to filter tree rows.
    /// </summary>
    [Parameter] public string SearchText { get; set; }

    /// <summary>
    /// Specifies the width of search input in pixels.
    /// </summary>
    [Parameter] public double SearchInputWidth { get; set; } = 220d;

    /// <summary>
    /// Specifies the column picker entries shown in the toolbar.
    /// </summary>
    [Parameter] public IReadOnlyList<GanttColumnPickerItem> ColumnPickerItems { get; set; } = Array.Empty<GanttColumnPickerItem>();

    /// <summary>
    /// Determines whether Add Task button is visible.
    /// </summary>
    [Parameter] public bool ShowAddTaskButton { get; set; } = true;

    /// <summary>
    /// Determines whether expand-all and collapse-all commands are visible.
    /// </summary>
    [Parameter] public bool ShowToggleAllCommands { get; set; } = true;

    /// <summary>
    /// Determines whether the day view button is visible.
    /// </summary>
    [Parameter] public bool ShowDayViewButton { get; set; }

    /// <summary>
    /// Determines whether the week view button is visible.
    /// </summary>
    [Parameter] public bool ShowWeekViewButton { get; set; }

    /// <summary>
    /// Determines whether the month view button is visible.
    /// </summary>
    [Parameter] public bool ShowMonthViewButton { get; set; }

    /// <summary>
    /// Determines whether the year view button is visible.
    /// </summary>
    [Parameter] public bool ShowYearViewButton { get; set; }

    /// <summary>
    /// Notifies when the previous-period button is clicked.
    /// </summary>
    [Parameter] public EventCallback PreviousClicked { get; set; }

    /// <summary>
    /// Notifies when the next-period button is clicked.
    /// </summary>
    [Parameter] public EventCallback NextClicked { get; set; }

    /// <summary>
    /// Notifies when the today button is clicked.
    /// </summary>
    [Parameter] public EventCallback TodayClicked { get; set; }

    /// <summary>
    /// Notifies when the day view button is clicked.
    /// </summary>
    [Parameter] public EventCallback DayViewClicked { get; set; }

    /// <summary>
    /// Notifies when the week view button is clicked.
    /// </summary>
    [Parameter] public EventCallback WeekViewClicked { get; set; }

    /// <summary>
    /// Notifies when the month view button is clicked.
    /// </summary>
    [Parameter] public EventCallback MonthViewClicked { get; set; }

    /// <summary>
    /// Notifies when the year view button is clicked.
    /// </summary>
    [Parameter] public EventCallback YearViewClicked { get; set; }

    /// <summary>
    /// Notifies when the add-task button is clicked.
    /// </summary>
    [Parameter] public EventCallback AddTaskClicked { get; set; }

    /// <summary>
    /// Notifies when the expand-all button is clicked.
    /// </summary>
    [Parameter] public EventCallback ExpandAllClicked { get; set; }

    /// <summary>
    /// Notifies when the collapse-all button is clicked.
    /// </summary>
    [Parameter] public EventCallback CollapseAllClicked { get; set; }

    /// <summary>
    /// Notifies when the search text changes.
    /// </summary>
    [Parameter] public EventCallback<string> SearchTextChanged { get; set; }

    /// <summary>
    /// Notifies when a column visibility option changes.
    /// </summary>
    [Parameter] public EventCallback<GanttColumnVisibilityChangedEventArgs> ColumnVisibilityChanged { get; set; }

    #endregion
}