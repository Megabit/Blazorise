#region Using directives
using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Blazorise.Localization;
using Blazorise.Gantt.Utilities;
using Microsoft.AspNetCore.Components;
using Blazorise.Gantt.Extensions;
#endregion

namespace Blazorise.Gantt.Components;

/// <summary>
/// Internal modal used for item edit and insert operations.
/// </summary>
/// <typeparam name="TItem">The item type.</typeparam>
public partial class _GanttItemModal<
    [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicProperties
        | DynamicallyAccessedMemberTypes.PublicFields
        | DynamicallyAccessedMemberTypes.PublicParameterlessConstructor
        | DynamicallyAccessedMemberTypes.NonPublicConstructors )] TItem> : BaseComponent, IDisposable
{
    #region Members

    private Modal modalRef;

    private Validations validationsRef;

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

    private async void OnLocalizationChanged( object sender, EventArgs e )
    {
        await InvokeAsync( StateHasChanged );
    }

    private void OnValidateTitle( ValidatorEventArgs e )
    {
        if ( !TitleEditable )
        {
            e.Status = ValidationStatus.None;
            e.ErrorText = null;
            return;
        }

        var value = e.Value as string;

        e.Status = string.IsNullOrWhiteSpace( value )
            ? ValidationStatus.Error
            : ValidationStatus.None;

        e.ErrorText = e.Status == ValidationStatus.Error
            ? Localizer.Localize( Gantt.Localizers?.TitleRequiredLocalizer, LocalizationConstants.TitleRequired )
            : null;
    }

    private void OnValidateStartDate( ValidatorEventArgs e )
    {
        if ( !StartEditable )
        {
            e.Status = ValidationStatus.None;
            e.ErrorText = null;
            return;
        }

        if ( !TryGetDateOnlyValue( e.Value, out var startDate ) || IsUnassignedDate( startDate ) )
        {
            e.Status = ValidationStatus.Error;
            e.ErrorText = Localizer.Localize( Gantt.Localizers?.StartRequiredLocalizer, LocalizationConstants.StartRequired );
            return;
        }

        if ( IsUnassignedDate( EndDate ) )
        {
            e.Status = ValidationStatus.None;
            e.ErrorText = null;
            return;
        }

        var start = new DateTime( startDate.Year, startDate.Month, startDate.Day, StartTime.Hour, StartTime.Minute, 0 );
        var end = GetEndValue();

        SetRangeValidationResult( e, start, end );
    }

    private void OnValidateStartTime( ValidatorEventArgs e )
    {
        if ( !StartEditable )
        {
            e.Status = ValidationStatus.None;
            e.ErrorText = null;
            return;
        }

        var startTime = e.Value as TimeOnly?;

        if ( startTime is null || IsUnassignedDate( StartDate ) || IsUnassignedDate( EndDate ) )
        {
            e.Status = ValidationStatus.None;
            e.ErrorText = null;
            return;
        }

        var start = new DateTime( StartDate.Year, StartDate.Month, StartDate.Day, startTime.Value.Hour, startTime.Value.Minute, 0 );
        var end = GetEndValue();

        SetRangeValidationResult( e, start, end );
    }

    private void OnValidateEndDate( ValidatorEventArgs e )
    {
        if ( !EndEditable )
        {
            e.Status = ValidationStatus.None;
            e.ErrorText = null;
            return;
        }

        if ( !TryGetDateOnlyValue( e.Value, out var endDate ) || IsUnassignedDate( endDate ) )
        {
            e.Status = ValidationStatus.Error;
            e.ErrorText = Localizer.Localize( Gantt.Localizers?.EndRequiredLocalizer, LocalizationConstants.EndRequired );
            return;
        }

        if ( IsUnassignedDate( StartDate ) )
        {
            e.Status = ValidationStatus.None;
            e.ErrorText = null;
            return;
        }

        var start = GetStartValue();
        var end = new DateTime( endDate.Year, endDate.Month, endDate.Day, EndTime.Hour, EndTime.Minute, 0 );

        SetRangeValidationResult( e, start, end );
    }

    private void OnValidateEndTime( ValidatorEventArgs e )
    {
        if ( !EndEditable )
        {
            e.Status = ValidationStatus.None;
            e.ErrorText = null;
            return;
        }

        var endTime = e.Value as TimeOnly?;

        if ( endTime is null || IsUnassignedDate( StartDate ) || IsUnassignedDate( EndDate ) )
        {
            e.Status = ValidationStatus.None;
            e.ErrorText = null;
            return;
        }

        var start = GetStartValue();
        var end = new DateTime( EndDate.Year, EndDate.Month, EndDate.Day, endTime.Value.Hour, endTime.Value.Minute, 0 );

        SetRangeValidationResult( e, start, end );
    }

    private void SetRangeValidationResult( ValidatorEventArgs e, DateTime start, DateTime end )
    {
        e.Status = end <= start
            ? ValidationStatus.Error
            : ValidationStatus.None;

        e.ErrorText = e.Status == ValidationStatus.Error
            ? Localizer.Localize( Gantt.Localizers?.EndBeforeStartLocalizer, LocalizationConstants.EndBeforeStart )
            : null;
    }

    private Task OnStartDateChanged( DateOnly value )
    {
        if ( !StartEditable )
            return Task.CompletedTask;

        var previousStart = GetStartValue();
        StartDate = value;

        if ( IsUnassignedDate( StartDate ) )
            return Task.CompletedTask;

        if ( DurationEditable )
        {
            SyncEndFromDuration();
            return Task.CompletedTask;
        }

        ShiftEndByStartDelta( previousStart );

        return Task.CompletedTask;
    }

    private Task OnStartTimeChanged( TimeOnly value )
    {
        if ( !StartEditable )
            return Task.CompletedTask;

        var previousStart = GetStartValue();
        StartTime = value;

        if ( IsUnassignedDate( StartDate ) )
            return Task.CompletedTask;

        if ( DurationEditable )
        {
            SyncEndFromDuration();
            return Task.CompletedTask;
        }

        ShiftEndByStartDelta( previousStart );

        return Task.CompletedTask;
    }

    private Task OnEndDateChanged( DateOnly value )
    {
        if ( !EndEditable )
            return Task.CompletedTask;

        EndDate = value;

        if ( IsUnassignedDate( EndDate ) )
            return Task.CompletedTask;

        if ( DurationEditable )
        {
            SyncDurationFromEnd();
            SyncEndFromDuration();
        }

        return Task.CompletedTask;
    }

    private Task OnEndTimeChanged( TimeOnly value )
    {
        if ( !EndEditable )
            return Task.CompletedTask;

        EndTime = value;

        if ( IsUnassignedDate( EndDate ) || IsUnassignedDate( StartDate ) )
            return Task.CompletedTask;

        if ( DurationEditable )
        {
            SyncDurationFromEnd();
            SyncEndFromDuration();
        }

        return Task.CompletedTask;
    }

    private Task OnDurationIncrease()
    {
        if ( !DurationEditable )
            return Task.CompletedTask;

        DurationDays += 1;

        if ( DurationEditable )
        {
            SyncEndFromDuration();
        }

        return Task.CompletedTask;
    }

    private Task OnDurationDecrease()
    {
        if ( !DurationEditable )
            return Task.CompletedTask;

        DurationDays = Math.Max( 1, DurationDays - 1 );

        if ( DurationEditable )
        {
            SyncEndFromDuration();
        }

        return Task.CompletedTask;
    }

    private Task OnDurationChanged( int value )
    {
        if ( !DurationEditable )
            return Task.CompletedTask;

        DurationDays = NormalizeDurationDays( value );

        if ( DurationEditable )
        {
            SyncEndFromDuration();
        }

        return Task.CompletedTask;
    }

    private Task OnProgressChanged( int value )
    {
        if ( !ProgressEditable )
            return Task.CompletedTask;

        ProgressPercentage = NormalizeProgressPercentage( value );

        return Task.CompletedTask;
    }

    /// <summary>
    /// Shows modal for provided item.
    /// </summary>
    public async Task ShowModal( TItem item, GanttEditState editState, TItem parentItem = default )
    {
        EditItem = item;
        EditState = editState;
        ParentItem = parentItem;

        Title = TitleAvailable ? Gantt.PropertyMapper.GetTitle( EditItem ) : null;
        Description = DescriptionAvailable ? Gantt.PropertyMapper.GetDescription( EditItem ) : null;

        var start = StartAvailable ? Gantt.PropertyMapper.GetStart( EditItem ) : DateTime.Now;
        var end = EndAvailable ? Gantt.PropertyMapper.GetEnd( EditItem ) : start.AddHours( 1 );

        if ( end <= start )
            end = start.AddHours( 1 );

        if ( DurationEditable )
        {
            var mappedDuration = Gantt.PropertyMapper.GetDuration( EditItem );

            DurationDays = mappedDuration > 0
                ? mappedDuration
                : NormalizeDurationDays( CalculateDurationInDays( start, end ) );

            end = start.AddDays( DurationDays );
        }
        else
        {
            DurationDays = NormalizeDurationDays( CalculateDurationInDays( start, end ) );
        }

        if ( ProgressAvailable )
        {
            ProgressUsesFractionScale = ResolveProgressUsesFractionScale();
            var progress = Gantt.PropertyMapper.GetProgressPercentage( EditItem );

            ProgressPercentage = NormalizeProgressPercentage( progress is null
                ? 0
                : (int)Math.Round( progress.Value, MidpointRounding.AwayFromZero ) );
        }
        else
        {
            ProgressUsesFractionScale = false;
            ProgressPercentage = 0;
        }

        StartDate = DateOnly.FromDateTime( start );
        StartTime = TimeOnly.FromDateTime( start );

        EndDate = DateOnly.FromDateTime( end );
        EndTime = TimeOnly.FromDateTime( end );

        if ( validationsRef is not null )
            await validationsRef.ClearAll();

        await modalRef.Show();
    }

    private async Task Cancel()
    {
        if ( validationsRef is not null )
            await validationsRef.ClearAll();

        await modalRef.Hide();
    }

    private async Task Submit()
    {
        if ( validationsRef is not null && !await validationsRef.ValidateAll() )
            return;

        var start = new DateTime( StartDate.Year, StartDate.Month, StartDate.Day, StartTime.Hour, StartTime.Minute, 0 );
        var end = new DateTime( EndDate.Year, EndDate.Month, EndDate.Day, EndTime.Hour, EndTime.Minute, 0 );
        var duration = NormalizeDurationDays( DurationDays );

        if ( DurationEditable )
            end = start.AddDays( duration );

        if ( end <= start )
            return;

        if ( EditItem is null )
            return;

        if ( IdAvailable )
        {
            var id = Gantt.PropertyMapper.GetId( EditItem );

            if ( id is null )
                Gantt.PropertyMapper.SetId( EditItem, Gantt.CreateNewId() );
        }

        if ( ParentIdAvailable && ParentItem is not null )
        {
            Gantt.PropertyMapper.SetParentId( EditItem, Gantt.PropertyMapper.GetId( ParentItem ) );
        }

        if ( TitleAvailable && TitleEditable )
            Gantt.PropertyMapper.SetTitle( EditItem, Title );

        if ( DescriptionAvailable && DescriptionEditable )
            Gantt.PropertyMapper.SetDescription( EditItem, Description );

        if ( StartAvailable && StartEditable )
            Gantt.PropertyMapper.SetStart( EditItem, start );

        if ( EndAvailable && ( EndEditable || DurationEditable || StartEditable ) )
            Gantt.PropertyMapper.SetEnd( EditItem, end );

        if ( DurationAvailable )
        {
            if ( DurationEditable )
                Gantt.PropertyMapper.SetDuration( EditItem, duration );
            else if ( StartAvailable && EndAvailable && ( StartEditable || EndEditable ) )
                Gantt.PropertyMapper.SetDuration( EditItem, CalculateDurationInDays( start, end ) );
        }

        if ( ProgressAvailable && ProgressEditable )
            Gantt.PropertyMapper.SetProgressPercentage( EditItem, ProgressPercentage, ProgressUsesFractionScale );

        var result = await SaveRequested.Invoke( EditItem );

        if ( result )
            await modalRef.Hide();
    }

    private async Task Delete()
    {
        if ( await MessageService.Confirm( Localizer.Localize( Gantt.Localizers?.DeleteTaskConfirmationLocalizer, LocalizationConstants.DeleteTaskConfirmation ),
             Localizer.Localize( Gantt.Localizers?.DeleteLocalizer, LocalizationConstants.Delete ), options =>
             {
                 options.ShowCloseButton = false;
                 options.ShowMessageIcon = false;
                 options.CancelButtonText = Localizer.Localize( Gantt.Localizers?.CancelLocalizer, LocalizationConstants.Cancel );
                 options.ConfirmButtonText = Localizer.Localize( Gantt.Localizers?.DeleteLocalizer, LocalizationConstants.Delete );
                 options.ConfirmButtonColor = Color.Danger;
             } ) == false )
            return;

        var result = await DeleteRequested.Invoke( EditItem );

        if ( result )
            await modalRef.Hide();
    }

    private DateTime GetStartValue()
        => new( StartDate.Year, StartDate.Month, StartDate.Day, StartTime.Hour, StartTime.Minute, 0 );

    private DateTime GetEndValue()
        => new( EndDate.Year, EndDate.Month, EndDate.Day, EndTime.Hour, EndTime.Minute, 0 );

    private void SetEndValue( DateTime value )
    {
        EndDate = DateOnly.FromDateTime( value );
        EndTime = TimeOnly.FromDateTime( value );
    }

    private void ShiftEndByStartDelta( DateTime previousStart )
    {
        var currentStart = GetStartValue();
        var previousEnd = GetEndValue();
        var shiftedEnd = previousEnd.Add( currentStart - previousStart );
        SetEndValue( shiftedEnd );
    }

    private void SyncDurationFromEnd()
    {
        var start = GetStartValue();
        var end = GetEndValue();
        DurationDays = NormalizeDurationDays( CalculateDurationInDays( start, end ) );
    }

    private void SyncEndFromDuration()
    {
        var start = GetStartValue();
        var end = start.AddDays( NormalizeDurationDays( DurationDays ) );
        SetEndValue( end );
    }

    private static int CalculateDurationInDays( DateTime start, DateTime end )
    {
        var totalDays = ( end - start ).TotalDays;

        if ( totalDays <= 0d )
            return 1;

        return Math.Max( 1, (int)Math.Ceiling( totalDays ) );
    }

    private static int NormalizeDurationDays( int value )
        => Math.Max( 1, value );

    private static int NormalizeProgressPercentage( int value )
        => Math.Max( 0, Math.Min( 100, value ) );

    private static bool TryGetDateOnlyValue( object value, out DateOnly date )
    {
        if ( value is DateOnly dateOnlyValue )
        {
            date = dateOnlyValue;
            return true;
        }

        if ( value is DateTime dateTimeValue )
        {
            date = DateOnly.FromDateTime( dateTimeValue );
            return true;
        }

        date = default;
        return false;
    }

    private static bool IsUnassignedDate( DateOnly value )
        => value == DateOnly.MinValue || value == DateOnly.MaxValue;

    private static bool IsUnassignedDate( DateTime value )
        => value == DateTime.MinValue || value == DateTime.MaxValue;

    private bool ResolveProgressUsesFractionScale()
    {
        if ( !ProgressAvailable )
            return false;

        var hasFractionScaleValue = false;
        var hasPercentageScaleValue = false;

        if ( TryGetRawProgressValue( EditItem, out var editItemProgress ) )
        {
            if ( IsProgressPercentageScale( editItemProgress ) )
                return false;

            if ( IsProgressFractionScale( editItemProgress ) )
                return true;
        }

        foreach ( var dataItem in Gantt.Data ?? Array.Empty<TItem>() )
        {
            if ( dataItem is null )
                continue;

            if ( !TryGetRawProgressValue( dataItem, out var progressValue ) )
                continue;

            if ( IsProgressPercentageScale( progressValue ) )
                hasPercentageScaleValue = true;
            else if ( IsProgressFractionScale( progressValue ) )
                hasFractionScaleValue = true;

            if ( hasFractionScaleValue && hasPercentageScaleValue )
                break;
        }

        return hasFractionScaleValue && !hasPercentageScaleValue;
    }

    private bool TryGetRawProgressValue( TItem item, out double progressValue )
    {
        progressValue = 0d;

        if ( item is null || !ProgressAvailable )
            return false;

        return ValueUtils.TryConvertToDouble( Gantt.PropertyMapper.GetProgress( item ), out progressValue );
    }

    private static bool IsProgressFractionScale( double progressValue )
        => progressValue > 0d && progressValue <= 1d;

    private static bool IsProgressPercentageScale( double progressValue )
        => progressValue > 1d;

    private string GetParentTitleText()
    {
        if ( ParentItem is null || !TitleAvailable )
            return "-";

        var title = Gantt.PropertyMapper.GetTitle( ParentItem );

        if ( string.IsNullOrWhiteSpace( title ) )
            return "-";

        return title;
    }

    private DateTime? GetParentStart()
    {
        if ( ParentItem is null || !StartAvailable )
            return null;

        var start = Gantt.PropertyMapper.GetStart( ParentItem );

        return IsUnassignedDate( start )
            ? null
            : start;
    }

    private DateTime? GetParentEnd()
    {
        if ( ParentItem is null || !EndAvailable )
            return null;

        var end = Gantt.PropertyMapper.GetEnd( ParentItem );

        return IsUnassignedDate( end )
            ? null
            : end;
    }

    private int? GetParentDurationDays()
    {
        if ( ParentItem is null )
            return null;

        if ( DurationAvailable )
        {
            var mappedDuration = Gantt.PropertyMapper.GetDuration( ParentItem );

            if ( mappedDuration > 0 )
                return mappedDuration;
        }

        var parentStart = GetParentStart();
        var parentEnd = GetParentEnd();

        if ( parentStart is null || parentEnd is null )
            return null;

        return NormalizeDurationDays( CalculateDurationInDays( parentStart.Value, parentEnd.Value ) );
    }

    private static string FormatDateTime( DateTime? value )
    {
        if ( value is null )
            return null;

        return value.Value.ToString( "g" );
    }

    #endregion

    #region Properties

    private string ModalTitle
        => $"{Localizer.Localize( EditState == GanttEditState.New ? Gantt.Localizers?.NewLocalizer : Gantt.Localizers?.EditLocalizer, EditState == GanttEditState.New ? LocalizationConstants.New : LocalizationConstants.Edit )} {Localizer.Localize( Gantt.Localizers?.TaskLocalizer, LocalizationConstants.Task )}";

    private bool IdAvailable => Gantt.PropertyMapper.HasId;

    private bool ParentIdAvailable => Gantt.PropertyMapper.HasParentId;

    private bool TitleAvailable => Gantt.PropertyMapper.HasTitle;

    private bool TitleEditable => TitleAvailable && IsFieldEditable( Gantt.TitleField, EditState );

    private bool DescriptionAvailable => Gantt.PropertyMapper.HasDescription;

    private bool DescriptionEditable => DescriptionAvailable && IsFieldEditable( Gantt.DescriptionField, EditState );

    private bool StartAvailable => Gantt.PropertyMapper.HasStart;

    private bool StartEditable => StartAvailable && IsFieldEditable( Gantt.StartField, EditState );

    private bool EndAvailable => Gantt.PropertyMapper.HasEnd;

    private bool EndEditable => EndAvailable && IsFieldEditable( Gantt.EndField, EditState );

    private bool DurationAvailable => Gantt.PropertyMapper.HasDuration;

    private bool DurationEditable => DurationAvailable && IsFieldEditable( Gantt.DurationField, EditState );

    private bool ProgressAvailable => Gantt.PropertyMapper.HasProgress;

    private bool ProgressEditable => ProgressAvailable && IsFieldEditable( Gantt.ProgressField, EditState );

    private bool DeleteCommandVisible
        => EditItem is not null
            && Gantt?.IsCommandAllowed( GanttCommandType.Delete, EditItem ) == true;

    private bool ShowParentDetails
        => EditState == GanttEditState.New && ParentItem is not null;

    private string ParentTitleText
        => GetParentTitleText();

    private string ParentStartText
        => FormatDateTime( GetParentStart() );

    private string ParentEndText
        => FormatDateTime( GetParentEnd() );

    private int? ParentDurationDays
        => GetParentDurationDays();

    private string Title { get; set; }

    private string Description { get; set; }

    private DateOnly StartDate { get; set; }

    private TimeOnly StartTime { get; set; }

    private DateOnly EndDate { get; set; }

    private TimeOnly EndTime { get; set; }

    private int DurationDays { get; set; } = 1;

    private int ProgressPercentage { get; set; }

    private bool ProgressUsesFractionScale { get; set; }

    private TItem EditItem { get; set; }

    private TItem ParentItem { get; set; }

    private GanttEditState EditState { get; set; }

    [Inject] private IMessageService MessageService { get; set; }

    /// <summary>
    /// Gets localized texts used by the Gantt item modal UI.
    /// </summary>
    [Inject] protected ITextLocalizer<Gantt<TItem>> Localizer { get; set; }

    /// <summary>
    /// Gets localization service used to react to culture changes.
    /// </summary>
    [Inject] protected ITextLocalizerService LocalizerService { get; set; }

    /// <summary>
    /// Gets parent <see cref="Gantt{TItem}"/> instance.
    /// </summary>
    [CascadingParameter] public Gantt<TItem> Gantt { get; set; }

    /// <summary>
    /// Gets callback invoked when modal requests save.
    /// </summary>
    [Parameter] public Func<TItem, Task<bool>> SaveRequested { get; set; }

    /// <summary>
    /// Gets callback invoked when modal requests delete.
    /// </summary>
    [Parameter] public Func<TItem, Task<bool>> DeleteRequested { get; set; }

    /// <summary>
    /// Gets callback invoked when modal is closed.
    /// </summary>
    [Parameter] public EventCallback Closed { get; set; }

    /// <summary>
    /// Specifies the first day of the week used for date calculations.
    /// </summary>
    [Parameter] public DayOfWeek FirstDayOfWeek { get; set; }

    #endregion

    #region Helpers

    private bool IsFieldEditable( string field, GanttEditState editState )
        => Gantt?.IsFieldEditable( field, editState ) ?? true;

    #endregion
}