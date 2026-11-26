#region Using directives
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Dynamic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Blazorise.DataGrid.Internal;
using Blazorise.DataGrid.Utils;
using Blazorise.Extensions;
using Blazorise.Licensing;
using Blazorise.Modules;
using Blazorise.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.Web.Virtualization;
#endregion

namespace Blazorise.DataGrid;

/// <summary>
/// The DataGrid component allows you to display and manage data in a tabular (rows/columns) format.
/// </summary>
/// <typeparam name="TItem">Type parameter for the model displayed in the <see cref="DataGrid{TItem}"/>.</typeparam>
/// <remarks>
/// In trimmed apps, preserve members used by field paths or validation on nested and derived model types.
/// For editing, supply <see cref="CloneItemCreator"/> or preserve all instance fields in the cloned graph.
/// Supply <see cref="ValidationItemCreator"/> or preserve public properties and constructors on each model type created for validation.
/// When editing custom struct columns, preserve any explicit public parameterless constructor.
/// For generated select columns, preserve the option properties named by <see cref="SelectAttribute"/> for text and value.
/// </remarks>
[CascadingTypeParameter( nameof( TItem ) )]
public partial class DataGrid<
    [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicProperties
        | DynamicallyAccessedMemberTypes.PublicFields
        | DynamicallyAccessedMemberTypes.PublicMethods
        | DynamicallyAccessedMemberTypes.PublicParameterlessConstructor
        | DynamicallyAccessedMemberTypes.NonPublicConstructors )] TItem> : BaseDataGridComponent
{
    #region Members

    /// <summary>
    /// Keeps track of Virtualize State.
    /// </summary>
    private VirtualizeState virtualizeState;

    /// <summary>
    /// Element reference to the DataGrid's inner virtualize.
    /// </summary>
    private Virtualize<TItem> virtualizeRef;

    /// <summary>
    /// Element reference to the DataGrid's inner table.
    /// </summary>
    private Table tableRef;

    /// <summary>
    /// Holds the filtered data based on the filter.
    /// </summary>
    private List<TItem> filteredData = new();

    /// <summary>
    /// Represents the last known count of data items processed or retrieved.
    /// </summary>
    private int lastKnownDataCount;

    /// <summary>
    /// Holds the filtered data to display based on the current page.
    /// </summary>
    private IEnumerable<TItem> viewData;

    /// <summary>
    /// Holds the grouped data to display based on the current page.
    /// </summary>
    private List<GroupContext<TItem>> groupedData;

    /// <summary>
    /// Marks the grid to reload entire data source based on the current filter settings.
    /// </summary>
    private bool dirtyFilter;

    /// <summary>
    /// Marks the grid to refresh currently visible page.
    /// </summary>
    private bool dirtyView = true;

    /// <summary>
    /// Keeps track whether the user has changed the filter for Virtualize purposes.
    /// </summary>
    private bool virtualizeFilterChanged;

    /// <summary>
    /// The CancellationTokenSource for the Filtering Change Event.
    /// </summary>
    private CancellationTokenSource filterCancellationTokenSource;

    /// <summary>
    /// Holds the state of sorted columns grouped by the sort-mode.
    /// </summary>
    protected Dictionary<DataGridSortMode, List<DataGridColumn<TItem>>> sortByColumnsDictionary = new()
        {
            { DataGridSortMode.Single, new() },
            { DataGridSortMode.Multiple, new() },
        };

    private readonly Lazy<Func<TItem>> newItemCreator;

    /// <summary>
    /// Currently editing item.
    /// </summary>
    internal protected TItem editItem;

    /// <summary>
    /// Copy of the <see cref="editItem"/> that is used only as temporary object for data-annotation validation.
    /// </summary>
    protected internal TItem validationItem;

    /// <summary>
    /// State of the currently editing item.
    /// </summary>
    protected DataGridEditState editState = DataGridEditState.None;

    /// <summary>
    /// Holds the values for the editing fields.
    /// </summary>
    protected internal Dictionary<string, CellEditContext<TItem>> editItemCellValues;

    /// <summary>
    /// Holds the values for the filter fields.
    /// </summary>
    protected Dictionary<string, CellEditContext<TItem>> filterCellValues;

    /// <summary>
    /// Holds the currently edited cell width so entering edit mode does not resize the column.
    /// </summary>
    protected internal string activeCellEditWidth;

    /// <summary>
    /// Requests a one-time refocus of the active cell editor after validation keeps cell edit mode open.
    /// </summary>
    private bool pendingCellEditFocusRestore;

    /// <summary>
    /// Holds the pagination templates
    /// </summary>
    protected PaginationTemplates<TItem> paginationTemplates;

    /// <summary>
    /// Holds the pagination context
    /// </summary>
    protected PaginationContext<TItem> paginationContext;

    /// <summary>
    /// Holds the last known selected row index.
    /// </summary>
    protected internal int lastSelectedRowIndex;

    /// <summary>
    /// Gets the DataGrid columns that are currently marked for Grouping.
    /// </summary>
    /// <returns></returns>
    protected List<DataGridColumn<TItem>> groupableColumns;

    /// <summary>
    /// Represents the column in a data grid where a drag operation has started.
    /// </summary>
    internal DataGridColumn<TItem> columnDragStarted;

    /// <summary>
    /// Represents the column in a data grid that the drag operation has entered.
    /// </summary>
    internal DataGridColumn<TItem> columnDragEntered;

    /// <summary>
    /// Tracks the current DataGridRowEdit reference.
    /// </summary>
    protected _DataGridRowEdit<TItem> dataGridRowEditRef;

    /// <summary>
    /// Tracks the current Edit DataGridModal reference.
    /// </summary>
    protected _DataGridModal<TItem> dataGridModalRef;

    /// <summary>
    /// Tracks the current batch edit changes if <see cref="BatchEdit"/> is active.
    /// </summary>
    private List<DataGridBatchEditItem<TItem>> batchChanges;

    /// <summary>
    /// Indicates whether the DataGrid is currently applying a saved state.
    /// </summary>
    private bool applyingState;

    /// <summary>
    /// Indicates whether grouping changed notifications should be suppressed.
    /// </summary>
    private bool suppressGroupingChangedNotifications;

    /// <summary>
    /// Tracks forced detail-row toggles to prevent immediate bubbled RowClick re-toggle.
    /// </summary>
    private readonly PendingStateTracker<TItem> pendingForcedDetailRowToggleTracker = new( TimeSpan.FromMilliseconds( 300 ) );

    /// <summary>
    /// Tracks self-reference node states keyed by row item equality.
    /// </summary>
    private readonly List<DataGridExpandNodeState<TItem>> selfReferenceNodeStates = new();

    /// <summary>
    /// Cached self-reference view metadata for currently rendered rows.
    /// </summary>
    private readonly List<DataGridExpandItemInfo<TItem>> selfReferenceViewInfos = new();

    /// <summary>
    /// Builds and caches the grid's CSS classes.
    /// </summary>
    private ClassBuilder classBuilder;

    /// <summary>
    /// Builds and caches the grid's inline styles.
    /// </summary>
    private StyleBuilder styleBuilder;

    /// <summary>
    /// Backing field for the <see cref="Class"/> parameter.
    /// </summary>
    private string classValue;

    /// <summary>
    /// Backing field for the <see cref="Style"/> parameter.
    /// </summary>
    private string styleValue;

    /// <summary>
    /// Backing field for the <see cref="Classes"/> parameter.
    /// </summary>
    private DataGridClasses classesValue;

    /// <summary>
    /// Backing field for the <see cref="Styles"/> parameter.
    /// </summary>
    private DataGridStyles stylesValue;

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a data grid instance.
    /// </summary>
    public DataGrid()
    {
        newItemCreator = new( () => FunctionCompiler.CreateNewItem<TItem>() );

        paginationTemplates = new();
        paginationContext = new( this );

        classBuilder = new( BuildClasses );
        styleBuilder = new( BuildStyles );
    }

    #endregion

    #region Methods

    #region Setup

    /// <summary>
    /// Loads the state of the DataGrid.
    /// </summary>
    /// <param name="dataGridState">The state to be loaded, If null no action is taken.</param>
    /// <returns></returns>
    public async Task LoadState( DataGridState<TItem> dataGridState )
    {
        if ( dataGridState is null )
        {
            return;
        }

        // Prevent re-entrancy and suppress event storms during state application
        if ( applyingState )
        {
            return;
        }

        applyingState = true;

        try
        {
            // Keep the overlay on while we batch changes
            SetLoading( true );

            PageSize = dataGridState.PageSize;
            Page = dataGridState.Page;

            // Column displaying + order
            if ( !dataGridState.ColumnDisplayingStates.IsNullOrEmpty() )
            {
                foreach ( var displayingState in dataGridState.ColumnDisplayingStates )
                {
                    var column = Columns?.Find( x => x.Field == displayingState.FieldName );

                    if ( column is not null )
                    {
                        await column.SetDisplaying( displayingState.Displaying );
                        await column.SetDisplayOrder( displayingState.DisplayOrder );
                    }
                }
            }
            else
            {
                await ResetDisplaying();
                await ResetDisplayOrder();
            }

            // Sorting
            if ( dataGridState.ColumnSortStates.IsNullOrEmpty() )
            {
                await ResetSorting();
            }
            else
            {
                // Keep existing behavior; apply sequentially
                await ResetSorting();

                foreach ( var sortState in dataGridState.ColumnSortStates )
                {
                    await Sort( sortState.FieldName, sortState.SortDirection );
                }
            }

            // Filtering
            if ( dataGridState.ColumnFilterStates.IsNullOrEmpty() )
            {
                ResetFiltering();
                CommitFilters();
            }
            else
            {
                foreach ( var filterState in dataGridState.ColumnFilterStates )
                {
                    var column = Columns?.Find( x => x.Field == filterState.FieldName );
                    if ( column is not null )
                    {
                        if ( filterState.HasFilterMethod )
                        {
                            column.SetFilterMethod( filterState.FilterMethod );
                        }

                        column.Filter.SearchValue = DataGridFilterUtils.CoerceSearchValue( column, filterState.SearchValue );
                    }
                }

                CommitFilters();
                FilterData();
            }

            // Grouping
            var previousSuppressGroupingChangedNotifications = suppressGroupingChangedNotifications;
            suppressGroupingChangedNotifications = true;

            try
            {
                if ( GroupBy is null )
                {
                    ResetGrouping();

                    if ( !dataGridState.ColumnGroupingStates.IsNullOrEmpty() )
                    {
                        foreach ( var groupingState in dataGridState.ColumnGroupingStates )
                        {
                            var column = Columns?.Find( x => x.Field == groupingState.FieldName );

                            if ( column is not null )
                            {
                                AddGroupColumn( column, true );
                            }
                        }
                    }
                }
            }
            finally
            {
                suppressGroupingChangedNotifications = previousSuppressGroupingChangedNotifications;
            }

            // Selection (defer event callbacks until after ReloadInternal)
            SelectedRow = dataGridState.SelectedRow;
            SelectedRows = dataGridState.SelectedRows;

            if ( dataGridState.EditState == DataGridEditState.None )
            {
                await Cancel();
            }
            else if ( dataGridState.EditState == DataGridEditState.New )
            {
                await New();
            }
            else if ( dataGridState.EditState == DataGridEditState.Edit && dataGridState.EditItem is not null )
            {
                await Edit( dataGridState.EditItem );
            }

            await ReloadInternal();

            await SelectedRowChanged.InvokeAsync( dataGridState.SelectedRow );
            await SelectedRowsChanged.InvokeAsync( dataGridState.SelectedRows );
        }
        finally
        {
            SetLoading( false );
            applyingState = false;
            await InvokeAsync( StateHasChanged );
        }
    }

    /// <summary>
    /// Gets the current state of the DataGrid.
    /// </summary>
    /// <returns></returns>
    public Task<DataGridState<TItem>> GetState()
    {
        var dataGridState = new DataGridState<TItem>()
        {
            Page = Page,
            PageSize = PageSize,
            EditState = EditState,
            EditItem = editState == DataGridEditState.None ? default : editItem,
            SelectedRow = SelectedRow,
            SelectedRows = SelectedRows
        };

        if ( !SortByColumns.IsNullOrEmpty() )
        {
            dataGridState.ColumnSortStates = SortByColumns.Select( x => new DataGridColumnSortState<TItem>( x.Field, x.CurrentSortDirection ) ).ToList();
        }

        if ( Columns.Exists( x => x.Filter?.SearchValue != null ) )
        {
            dataGridState.ColumnFilterStates = Columns.Where( x => x.Filter?.SearchValue is not null ).Select( x => new DataGridColumnFilterState<TItem>( x.Field, x.Filter.SearchValue )
            {
                FilterMethod = x.GetFilterMethod() ?? x.GetDataGridFilterMethodAsColumn(),
            } ).ToList();
        }

        dataGridState.ColumnDisplayingStates = Columns.Where( x => x.IsRegularColumn ).Select( x => new DataGridColumnDisplayingState<TItem>( x.Field, x.Displaying, x.GetDisplayOrder() ) ).ToList();

        if ( GroupBy is null && !groupableColumns.IsNullOrEmpty() )
        {
            dataGridState.ColumnGroupingStates = groupableColumns.Select( x => new DataGridColumnGroupingState<TItem>( x.Field ) ).ToList();
        }

        return Task.FromResult( dataGridState );
    }

    /// <summary>
    /// Inspects User Agent for a client using a Macintosh Operating System.
    /// </summary>
    /// <returns></returns>
    private async Task<bool> IsUserAgentMacintoshOS()
        => ( await JSUtilitiesModule.GetUserAgent() )?.Contains( "Mac", StringComparison.InvariantCultureIgnoreCase ) ?? false;

    /// <summary>
    /// Sets the height for the FixedHeader table feature.
    /// </summary>
    /// <returns></returns>
    private string GetFixedTableHeaderHeight()
    {
        if ( Virtualize )
            return VirtualizeOptions?.DataGridHeight ?? "500px";
        else
            return FixedHeaderDataGridHeight;
    }

    /// <summary>
    /// Sets the max height for the FixedHeader table feature.
    /// </summary>
    /// <returns></returns>
    private string GetFixedTableHeaderMaxHeight()
    {
        if ( Virtualize )
            return VirtualizeOptions?.DataGridMaxHeight ?? "500px";
        else
            return FixedHeaderDataGridMaxHeight;
    }

    /// <summary>
    /// Returns a list of all the columns that are currently associated with this datagrid.
    /// </summary>
    /// <returns>A read-only list of all columns</returns>
    public IReadOnlyList<DataGridColumn<TItem>> GetColumns() => Columns.AsReadOnly();

    /// <summary>
    /// Returns a list of all columns currently used to sort this datagrid's data.
    /// </summary>
    /// <returns>A read-only list of all sort columns, or an empty list.</returns>
    public IReadOnlyList<DataGridColumn<TItem>> GetSortByColumns() => SortByColumns.AsReadOnly();

    /// <summary>
    /// Links the child column with this datagrid.
    /// </summary>
    /// <param name="column">Column to link with this datagrid.</param>
    public void AddColumn( DataGridColumn<TItem> column ) =>
        AddColumn( column, false );

    /// <summary>
    /// Links the child column with this datagrid.
    /// </summary>
    /// <param name="column">Column to link with this datagrid.</param>
    /// <param name="suppressSortChangedEvent">If <c>true</c> method will suppress the <see cref="SortChanged"/> event.</param>
    internal void AddColumn( DataGridColumn<TItem> column, bool suppressSortChangedEvent )
    {
        if ( column.ParentDataGrid is null )
        {
            column.InitializeGeneratedColumn( this, ServiceProvider );
        }

        Columns.Add( column );

        if ( FilterApplyMode == DataGridFilterApplyMode.Deferred )
        {
            column.ApplyFilter();
        }

        if ( column.Grouping )
            AddGroupColumn( column, true );

        if ( column.CurrentSortDirection != SortDirection.Default )
            HandleSortColumn( column, false, null, suppressSortChangedEvent );

        // save command column reference for later
        if ( CommandColumn is null && column is DataGridCommandColumn<TItem> commandColumn )
        {
            CommandColumn = commandColumn;
        }
        else if ( MultiSelectColumn is null && column is DataGridMultiSelectColumn<TItem> multiSelectColumn )
        {
            MultiSelectColumn = multiSelectColumn;
        }
    }

    /// <summary>
    /// Links the child row with this datagrid.
    /// </summary>
    /// <param name="row">Row to add.</param>
    internal void AddRow( DataGridRowInfo<TItem> row )
    {
        Rows.Add( row );
    }

    /// <summary>
    /// Removes an existing link of a child column with this datagrid.
    /// <para>
    /// Returns: true if item is successfully removed; otherwise, false.
    /// </para>
    /// </summary>
    /// <param name="column">Column to link with this datagrid.</param>
    public bool RemoveColumn( DataGridColumn<TItem> column )
    {
        var removed = Columns.Remove( column );

        if ( column.SortDirection != SortDirection.Default )
        {
            SortByColumns.Remove( column );

            _ = InvokeAsync( async () => await SortChanged.InvokeAsync( new DataGridSortChangedEventArgs( column.GetFieldToSort(), column.Field, SortDirection.Default ) ) );
        }

        if ( column is DataGridCommandColumn<TItem> )
        {
            CommandColumn = null;
        }
        else if ( column is DataGridMultiSelectColumn<TItem> )
        {
            MultiSelectColumn = null;
        }

        return removed;
    }

    /// <summary>
    /// Links the child row with this datagrid.
    /// </summary>
    /// <param name="row">Row to remove.</param>
    public bool RemoveRow( DataGridRowInfo<TItem> row )
        => Rows.Remove( row );

    /// <summary>
    /// Links the child column with this datagrid.
    /// </summary>
    /// <param name="aggregate">Aggregate column to link with this datagrid.</param>
    public void AddAggregate( DataGridAggregate<TItem> aggregate )
    {
        Aggregates.Add( aggregate );

        InvokeAsync( StateHasChanged );
    }

    /// <summary>
    /// Unlinks an aggregate from this datagrid.
    /// </summary>
    /// <param name="aggregate">Aggregate to remove.</param>
    internal void RemoveAggregate( DataGridAggregate<TItem> aggregate )
    {
        if ( Aggregates.Remove( aggregate ) && !Disposed && !AsyncDisposed )
        {
            InvokeAsync( StateHasChanged );
        }
    }

    /// <summary>
    /// Adds a new column to grouping.
    /// </summary>
    /// <param name="column">Column to be grouped by.</param>
    public void AddGroupColumn( DataGridColumn<TItem> column )
        => AddGroupColumn( column, false );

    /// <summary>
    /// Adds a new column to grouping.
    /// </summary>
    /// <param name="column">Column to be grouped by.</param>
    /// <param name="suppressGroupingChangedEvent">If <c>true</c> method will suppress the <see cref="GroupingChanged"/> event.</param>
    internal void AddGroupColumn( DataGridColumn<TItem> column, bool suppressGroupingChangedEvent )
    {
        if ( column.Groupable )
        {
            groupableColumns ??= new();

            if ( !groupableColumns.Contains( column ) )
            {
                var previousGroupedColumns = groupableColumns.ToList();
                groupableColumns.Add( column );

                SetDirty();
                NotifyGroupingChanged( previousGroupedColumns, DataGridGroupingChangeType.Added, addedColumn: column, suppressGroupingChangedEvent: suppressGroupingChangedEvent );
            }
        }
    }

    /// <summary>
    /// Removes a column from grouping.
    /// </summary>
    /// <param name="column">Column that is used for grouping.</param>
    public void RemoveGroupColumn( DataGridColumn<TItem> column )
        => RemoveGroupColumn( column, false );

    /// <summary>
    /// Removes a column from grouping.
    /// </summary>
    /// <param name="column">Column that is used for grouping.</param>
    /// <param name="suppressGroupingChangedEvent">If <c>true</c> method will suppress the <see cref="GroupingChanged"/> event.</param>
    internal void RemoveGroupColumn( DataGridColumn<TItem> column, bool suppressGroupingChangedEvent )
    {
        if ( column.Groupable )
        {
            if ( groupableColumns is not null && groupableColumns.Contains( column ) )
            {
                var previousGroupedColumns = groupableColumns.ToList();

                if ( groupableColumns.Remove( column ) )
                {
                    SetDirty();
                    NotifyGroupingChanged( previousGroupedColumns, DataGridGroupingChangeType.Removed, removedColumn: column, suppressGroupingChangedEvent: suppressGroupingChangedEvent );
                }
            }
        }
    }

    /// <summary>
    /// Raises the <see cref="GroupingChanged"/> event.
    /// </summary>
    /// <param name="previousGroupedColumns">List of columns grouped before the change.</param>
    /// <param name="changeType">Type of grouping change.</param>
    /// <param name="addedColumn">Added grouped column, if any.</param>
    /// <param name="removedColumn">Removed grouped column, if any.</param>
    /// <param name="suppressGroupingChangedEvent">Whether the grouping changed event should be suppressed.</param>
    private void NotifyGroupingChanged( IReadOnlyList<DataGridColumn<TItem>> previousGroupedColumns, DataGridGroupingChangeType changeType, DataGridColumn<TItem> addedColumn = null, DataGridColumn<TItem> removedColumn = null, bool suppressGroupingChangedEvent = false )
    {
        if ( suppressGroupingChangedEvent || suppressGroupingChangedNotifications || !GroupingChanged.HasDelegate )
        {
            return;
        }

        var groupedColumns = ( groupableColumns ?? new() ).ToList();

        _ = InvokeAsync( async () =>
            await GroupingChanged.InvokeAsync( new DataGridGroupingChangedEventArgs<TItem>(
                groupedColumns,
                previousGroupedColumns ?? Array.Empty<DataGridColumn<TItem>>(),
                changeType,
                addedColumn,
                removedColumn ) ) );
    }

    /// <inheritdoc />
    public override async Task SetParametersAsync( ParameterView parameters )
    {
        await CheckMultipleSelectionSetEmpty( parameters );

        var dataChanged = false;
        var totalItemsChanged = parameters.TryGetValue<int?>( nameof( TotalItems ), out var paramTotalItems ) && paramTotalItems != TotalItems;
        var expandedRowsChanged = parameters.TryGetValue<IList<TItem>>( nameof( ExpandedRows ), out var changedExpandedRows );

        var filterApplyModeChanged = parameters.TryGetValue<DataGridFilterApplyMode>( nameof( FilterApplyMode ), out var paramFilterApplyMode ) && paramFilterApplyMode != FilterApplyMode;

        if ( filterApplyModeChanged )
        {
            CommitFilters();
            SetDirty();
        }

        if ( parameters.TryGetValue<IEnumerable<TItem>>( nameof( Data ), out var paramData ) )
        {
            var newCount = paramData?.Count() ?? 0;

            if ( lastKnownDataCount != newCount || !Data.AreEqual( paramData ) )
            {
                dataChanged = true;
                SetDirty();
            }

            lastKnownDataCount = newCount;
        }

        if ( parameters.TryGetValue<DataGridSelectionMode>( nameof( SelectionMode ), out var paramSelectionMode ) && SelectionMode != paramSelectionMode )
            ExecuteAfterRender( HandleSelectionModeChanged );

        if ( Data is INotifyCollectionChanged observableCollectionBeforeParamSet )
            observableCollectionBeforeParamSet.CollectionChanged -= OnCollectionChanged;

        await base.SetParametersAsync( parameters );

        if ( Data is INotifyCollectionChanged observableCollectionAfterParamSet )
            observableCollectionAfterParamSet.CollectionChanged += OnCollectionChanged;

        if ( dataChanged )
        {
            ResetSelfReferenceState();

            await SyncSelectedItemsWithData();
        }

        if ( expandedRowsChanged && ApplyExpandedRows( changedExpandedRows ) )
        {
            SetDirty();
        }

        if ( Rendered && ManualReadMode && totalItemsChanged && TotalItems.HasValue )
        {
            var lastPage = Math.Max( (int)Math.Ceiling( TotalItems.Value / (double)PageSize ), 1 );

            if ( Page > lastPage )
            {
                // Changing the page reloads data even when an empty template hides the pager.
                Page = lastPage;
            }
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync( bool firstRender )
    {
        if ( firstRender )
        {
            if ( AutoGenerateColumns && ( Columns.IsNullOrEmpty() || !Columns.Exists( x => !( x.IsCommandColumn || x.IsMultiSelectColumn ) ) ) )
            {
                AutomaticallyGenerateColumns();
            }

            IsClientMacintoshOS = await IsUserAgentMacintoshOS();
            await JSModule.Initialize( tableRef.ElementRef, ElementId );
            if ( IsCellNavigable )
            {
                await JSModule.InitializeTableCellNavigation( tableRef.ElementRef, ElementId );
            }

            paginationContext.SubscribeOnPageSizeChanged( OnPageSizeChanged );
            paginationContext.SubscribeOnPageChanged( OnPageChanged );

            if ( Theme is not null )
            {
                Theme.Changed += OnThemeChanged;
            }

            if ( ManualReadMode || VirtualizeManualReadMode )
                await Reload();

            return;
        }

        await HandleVirtualize();

        await base.OnAfterRenderAsync( firstRender );
    }

    /// <summary>
    /// Auto generates columns based on the <typeparamref name="TItem"/> properties.
    /// </summary>
    [UnconditionalSuppressMessage( "Trimming", "IL2062", Justification = "Generated select columns access the named text and value properties of the option type supplied by the application, as documented on DataGrid." )]
    private void AutomaticallyGenerateColumns()
    {
        if ( IsDynamicItem )
        {
            var item = NewItemCreator is not null
                       ? NewItemCreator.Invoke()
                       : Data.IsNullOrEmpty()
                           ? default
                           : Data.FirstOrDefault();

            if ( item is ExpandoObject expando )
            {
                foreach ( var expandoKeyValue in ( expando as IDictionary<string, object> ) )
                {
                    var type = expandoKeyValue.Value?.GetType();
                    if ( !IsValidColumnType( type ) )
                    {
                        continue;
                    }

                    DataGridColumn<TItem> column;

                    if ( type.IsEnum )
                    {
                        var enumValues = Enum.GetValues( type ).Cast<object>();

                        column = new DataGridSelectColumn<TItem>()
                        {
                            Data = enumValues,
                            TextField = x => x?.ToString(),
                            ValueField = x => x,
                        };
                    }
                    else
                    {
                        column = new DataGridColumn<TItem>();
                    }

                    column.Editable = true;
                    column.Caption = Formaters.PascalCaseToFriendlyName( expandoKeyValue.Key );
                    column.Field = expandoKeyValue.Key;
                    AddColumn( column );
                }
            }

            InvokeAsync( StateHasChanged );
            return;
        }

        foreach ( var property in ReflectionHelper.GetPublicProperties<TItem>() )
        {
            if ( !IsValidColumnType( property.PropertyType ) )
            {
                continue;
            }

            if ( ReflectionHelper.ResolveIsIgnore( property ) )
            {
                continue;
            }

            DataGridColumn<TItem> column;

            if ( property.PropertyType.IsEnum )
            {
                var enumValues = Enum.GetValues( property.PropertyType ).Cast<object>();

                column = new DataGridSelectColumn<TItem>()
                {
                    Data = enumValues,
                    TextField = x => x?.ToString(),
                    ValueField = x => x,
                };
            }
            else if ( ReflectionHelper.ResolveNumericAttribute( property ) is NumericAttribute numeric )
            {
                var numericColumn = new DataGridNumericColumn<TItem>();
                numericColumn.Step = numeric.Step;
                numericColumn.Decimals = numeric.Decimals;
                numericColumn.DecimalSeparator = numeric.DecimalSeparator;
                numericColumn.GroupSeparator = numeric.GroupSeparator;
                numericColumn.Culture = numeric.Culture;
                numericColumn.ShowStepButtons = numeric.ShowStepButtons;
                numericColumn.EnableStep = numeric.EnableStep;
                column = numericColumn;
            }
            else if ( ReflectionHelper.ResolveSelectAttribute( property ) is SelectAttribute select )
            {
                var selectColumn = new DataGridSelectColumn<TItem>();
                var selectGetDataStatic = ReflectionHelper.GetStaticMethod<TItem>( select.GetDataFunction );
                var selectGetData = selectGetDataStatic is null ? ReflectionHelper.GetMethod<TItem>( select.GetDataFunction ) : null;
                var data = selectGetDataStatic?.Invoke( null, null ) ?? selectGetData?.Invoke( CreateNewItem(), null );
                selectColumn.Data = (IEnumerable<object>)data;

                var genericType = data?.GetType()?.GenericTypeArguments.Length > 0
                    ? data.GetType().GenericTypeArguments[0]
                    : null;

                if ( genericType is not null )
                {
                    selectColumn.TextField = ExpressionCompiler.CreatePropertyGetter<string>( genericType, select.TextField );
                    selectColumn.ValueField = ExpressionCompiler.CreatePropertyGetter<string>( genericType, select.ValueField );
                }
                selectColumn.MaxVisibleItems = select.MaxVisibleItems == 0 ? null : select.MaxVisibleItems;
                column = selectColumn;
            }
            else if ( ReflectionHelper.ResolveDateAttribute( property ) is DateAttribute date )
            {
                var dateColumn = new DataGridDateColumn<TItem>();
                dateColumn.InputMode = date.InputMode;
                column = dateColumn;
            }
            else
            {
                column = new DataGridColumn<TItem>();
            }

            column.DisplayOrder = ReflectionHelper.ResolveDisplayOrder( property );
            column.EditOrder = ReflectionHelper.ResolveEditOrder( property );
            column.Editable = property.SetMethod is not null;
            column.Caption = ReflectionHelper.ResolveCaption( property );
            column.Field = property.Name;
            AddColumn( column );
        }

        static bool IsValidColumnType( Type type )
        {
            return type is not null && ( type.IsValueType || type == typeof( string ) );
        }

        InvokeAsync( StateHasChanged );
    }

    /// <inheritdoc/>
    protected override async ValueTask DisposeAsync( bool disposing )
    {
        if ( disposing )
        {
            if ( Data is INotifyCollectionChanged observableCollection )
            {
                observableCollection.CollectionChanged -= OnCollectionChanged;
            }

            if ( paginationContext is not null )
            {
                paginationContext.UnsubscribeOnPageSizeChanged( OnPageSizeChanged );
                paginationContext.UnsubscribeOnPageChanged( OnPageChanged );
                paginationContext.CancellationTokenSource?.Dispose();
                paginationContext.CancellationTokenSource = null;
            }

            if ( Theme is not null )
            {
                Theme.Changed -= OnThemeChanged;
            }

            filterCancellationTokenSource?.Dispose();
            filterCancellationTokenSource = null;

            if ( tableRef is not null )
            {
                await JSModule.Destroy( tableRef.ElementRef, ElementId );
            }
        }

        await base.DisposeAsync( disposing );
    }

    /// <summary>
    /// Tracks whether the user explicitly set SelectedRows to null or empty and makes sure SelectedRow is synced.
    /// </summary>
    /// <param name="parameters"></param>
    /// <returns></returns>
    private async Task CheckMultipleSelectionSetEmpty( ParameterView parameters )
    {
        if ( SelectionMode == DataGridSelectionMode.Multiple )
        {
            if ( parameters.TryGetValue<List<TItem>>( nameof( SelectedRows ), out var changedSelectedRows ) )
            {
                //If we note SelectedRows is empty. Let's make sure SelectedRow is syncronized.
                if ( changedSelectedRows.IsNullOrEmpty() && !( SelectedRow?.Equals( default ) ?? true ) )
                {
                    SelectedRow = default;
                    await SelectedRowChanged.InvokeAsync( default );
                }
            }
        }
    }

    private async Task HandleSelectionModeChanged()
    {
        if ( SelectionMode == DataGridSelectionMode.Multiple && SelectedRow != null )
        {
            SelectedRows ??= new();

            if ( !SelectedRows.Contains( SelectedRow ) && Data.Contains( SelectedRow ) )
            {
                SelectedRows.Add( SelectedRow );

                await SelectedRowsChanged.InvokeAsync( SelectedRows );
            }
        }
        else if ( SelectionMode == DataGridSelectionMode.Single && SelectedRows != null )
        {
            SelectedRows = null;

            await SelectedRowsChanged.InvokeAsync( SelectedRows );
        }

        await InvokeAsync( StateHasChanged );
    }

    /// <summary>
    /// Handles Datagrid's <see cref="Virtualize"/>.
    /// </summary>
    /// <returns></returns>
    private async ValueTask HandleVirtualize()
    {
        if ( Virtualize )
        {
            VirtualizeOptions ??= new();

            if ( editState == DataGridEditState.Edit && EditMode != DataGridEditMode.Popup && VirtualizeOptions.ScrollRowOnEdit )
                virtualizeState.EditLastKnownScroll = await JSModule.ScrollTo( tableRef.ElementRef, ClassProvider.TableRowHoverCursor( Cursor.Pointer ) );
        }
        else
        {
            if ( virtualizeState.WasActive )
            {
                virtualizeState.WasActive = false;
                await Reload();
            }
        }

        virtualizeState.WasActive = Virtualize;
    }

    private ValueTask VirtualizeScrollToTop()
        => tableRef.ScrollToPixels( 0 );

    private async ValueTask VirtualizeOnEditCompleteScroll()
    {
        if ( virtualizeState.EditLastKnownScroll.HasValue )
        {
            await tableRef.ScrollToPixels( virtualizeState.EditLastKnownScroll.Value );
            virtualizeState.EditLastKnownScroll = null;
        }
    }

    /// <summary>
    /// Column Drag Started
    /// </summary>
    /// <param name="col"></param>
    /// <returns></returns>
    private Task OnColumnDragStarted( DataGridColumn<TItem> col )
    {
        columnDragStarted = col;

        return Task.CompletedTask;
    }

    private Task OnColumnDragEnter( DataGridColumn<TItem> col )
    {
        columnDragEntered = col;

        return Task.CompletedTask;
    }

    /// <summary>
    /// Column Drag Ended
    /// </summary>
    /// <param name="e"></param>
    /// <returns></returns>
    private Task OnColumnDragEnded( DragEventArgs e )
    {
        columnDragStarted = null;
        columnDragEntered = null;

        return Task.CompletedTask;
    }

    private async Task OnColumnDropped( DataGridColumn<TItem> columnDropped )
    {
        if ( columnDragStarted is null || columnDropped is null )
            return;

        // Normalize DisplayOrder if needed
        var orderedColumns = Columns.OrderBy( c => c.GetDisplayOrder() ).ToList();

        if ( orderedColumns.Any( c => c.GetDisplayOrder() == 0 ) )
        {
            for ( int i = 0; i < orderedColumns.Count; i++ )
                await orderedColumns[i].SetDisplayOrder( i + 1 );
        }

        // Refresh ordered list in case we updated DisplayOrder
        orderedColumns = Columns.OrderBy( c => c.GetDisplayOrder() ).ToList();

        var draggedOrder = columnDragStarted.GetDisplayOrder();
        var droppedOrder = columnDropped.GetDisplayOrder();

        if ( draggedOrder == droppedOrder )
            return;

        if ( draggedOrder < droppedOrder )
        {
            // Dragged column is moving forward → shift columns between up by 1
            foreach ( var column in Columns )
            {
                if ( column.InternalDisplayOrder > draggedOrder && column.InternalDisplayOrder <= droppedOrder )
                    await column.SetDisplayOrder( column.InternalDisplayOrder.Value - 1 );
            }
        }
        else
        {
            // Dragged column is moving backward → shift columns between down by 1
            foreach ( var column in Columns )
            {
                if ( column.InternalDisplayOrder >= droppedOrder && column.InternalDisplayOrder < draggedOrder )
                    await column.SetDisplayOrder( column.InternalDisplayOrder.Value + 1 );
            }
        }

        await columnDragStarted.SetDisplayOrder( droppedOrder );

        await Refresh();
    }

    /// <summary>
    /// If IsGroupable feature is active. Groups the data for Display.
    /// </summary>
    private void GroupDisplayData()
    {
        if ( !IsGroupEnabled )
        {
            groupedData = null;
            return;
        }

        if ( GroupBy is null )
        {
            var firstGroupableColumn = groupableColumns[0];

            var query = DisplayData
                .GroupBy( x => firstGroupableColumn.GetGroupByFunc().Invoke( x ) )
                .Select( x => new GroupContext<TItem>( x, firstGroupableColumn.GroupTemplate ) );

            var newGroupedData = ( firstGroupableColumn.CurrentSortDirection switch
            {
                SortDirection.Ascending => query.OrderBy( context => context.Key ),
                SortDirection.Descending => query.OrderByDescending( context => context.Key ),
                _ => query
            } )
            .ToList();

            RecursiveGroup( 1, groupedData, newGroupedData );
            groupedData = newGroupedData;
        }
        else
        {
            var newGroupedData = DisplayData
                .GroupBy( x => GroupBy.Invoke( x ) )
                .Select( x => new GroupContext<TItem>( x ) )
                .OrderBy( x => x.Key )
                .ToList();

            GroupSyncState( groupedData, newGroupedData );
            groupedData = newGroupedData;
        }
    }

    /// <summary>
    /// Syncs a new group state with the previous group state if the group key matches.
    /// </summary>
    /// <param name="oldGroupedData"></param>
    /// <param name="newGroupedData"></param>
    private void GroupSyncState( List<GroupContext<TItem>> oldGroupedData, List<GroupContext<TItem>> newGroupedData )
        => newGroupedData.ForEach( x => GroupSyncState( oldGroupedData, x ) );

    /// <summary>
    /// Syncs a new group state with the previous group state if the group key matches.
    /// </summary>
    /// <param name="oldGroupedData"></param>
    /// <param name="newGroup"></param>
    /// <returns></returns>
    private GroupContext<TItem> GroupSyncState( List<GroupContext<TItem>> oldGroupedData, GroupContext<TItem> newGroup )
    {
        var oldGroup = oldGroupedData?.Find( x => x.Key == newGroup.Key );
        if ( oldGroup is not null )
            newGroup.SetExpanded( oldGroup.Expanded );
        return oldGroup;
    }

    /// <summary>
    /// Recursively nests groups of data according to the configured group columns.
    /// </summary>
    /// <param name="iteration"></param>
    /// <param name="oldGroupedData"></param>
    /// <param name="newGroupedData"></param>
    private void RecursiveGroup( int iteration, List<GroupContext<TItem>> oldGroupedData, List<GroupContext<TItem>> newGroupedData )
    {
        if ( newGroupedData.IsNullOrEmpty() )
            return;

        foreach ( var group in newGroupedData )
        {
            var oldGroup = GroupSyncState( oldGroupedData, group );

            var nextGroupableColumn = groupableColumns?.ElementAtOrDefault( iteration );
            if ( nextGroupableColumn is not null )
            {
                var nestedGroup = group.Items.GroupBy( x => nextGroupableColumn.GetGroupByFunc().Invoke( x ) )
                                                                          .Select( x => new GroupContext<TItem>( x, nextGroupableColumn.GroupTemplate ) )
                                                                          .OrderBy( x => x.Key )
                                                                          .ToList();

                group.SetNestedGroup( nestedGroup );

                RecursiveGroup( iteration + 1, (List<GroupContext<TItem>>)oldGroup?.NestedGroup, nestedGroup );
            }
        }
    }

    /// <summary>
    /// Recursively sets the grouped data and any nested grouped data Expanded property.
    /// </summary>
    /// <param name="groupedData"></param>
    /// <param name="expanded"></param>
    private void SetGroupExpanded( List<GroupContext<TItem>> groupedData, bool expanded )
    {
        foreach ( var group in groupedData )
        {
            group.SetExpanded( expanded );
            if ( group.NestedGroup is not null )
                SetGroupExpanded( (List<GroupContext<TItem>>)group.NestedGroup, expanded );
        }
    }

    /// <summary>
    /// Recursively sets the groups and any nested groups Expanded property that match the keys.
    /// </summary>
    /// <param name="groupedData"></param>
    /// <param name="groupKeys"></param>
    /// <param name="expanded"></param>
    private void SetGroupByKeysExpanded( List<GroupContext<TItem>> groupedData, string[] groupKeys, bool expanded )
    {
        if ( groupKeys.IsNullOrEmpty() )
            return;

        foreach ( var group in groupedData )
        {
            if ( groupKeys.Contains( group.Key ) )
            {
                group.SetExpanded( expanded );
            }

            if ( group.NestedGroup is not null )
                SetGroupByKeysExpanded( (List<GroupContext<TItem>>)group.NestedGroup, groupKeys, expanded );
        }
    }

    /// <summary>
    /// Recursively toggles the groups and any nested groups that match the keys.
    /// </summary>
    /// <param name="groupedData"></param>
    /// <param name="groupKeys"></param>
    private void ToggleGroupByKeys( List<GroupContext<TItem>> groupedData, string[] groupKeys )
    {
        if ( groupKeys.IsNullOrEmpty() )
            return;

        foreach ( var group in groupedData )
        {
            if ( groupKeys.Contains( group.Key ) )
            {
                group.SetExpanded( !group.Expanded );
            }

            if ( group.NestedGroup is not null )
                ToggleGroupByKeys( (List<GroupContext<TItem>>)group.NestedGroup, groupKeys );
        }
    }

    /// <summary>
    /// Toggles the specified groups.
    /// <para>For regular single column groups, the group key should be easy to determine, i.e: for a column grouped by Gender the key could be something like : "Male"</para>
    /// <para>For complex GroupBy operations, you will need to specify the full group key, i.e: for a group composed of Childrens and Gender, the group key would be something like: "{ Childrens = 1, Gender = M }"</para>
    /// <para>GroupedData : <see cref="DataGrid{TItem}.DisplayGroupedData"/> | GroupKey: <see cref="GroupContext{TItem}.Key"/></para>
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public Task ToggleGroups( params string[] groupKeys )
    {
        ToggleGroupByKeys( groupedData, groupKeys );

        return Task.CompletedTask;
    }

    /// <summary>
    /// Expands the specified groups.
    /// <para>For regular single column groups, the group key should be easy to determine, i.e: for a column grouped by Gender the key could be something like : "Male"</para>
    /// <para>For complex GroupBy operations, you will need to specify the full group key, i.e: for a group composed of Childrens and Gender, the group key would be something like: "{ Childrens = 1, Gender = M }"</para>
    /// <para>GroupedData : <see cref="DataGrid{TItem}.DisplayGroupedData"/> | GroupKey: <see cref="GroupContext{TItem}.Key"/></para>
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public Task ExpandGroups( params string[] groupKeys )
    {
        SetGroupByKeysExpanded( groupedData, groupKeys, true );

        return Task.CompletedTask;
    }

    /// <summary>
    /// Collapses the specified groups.
    /// <para>For regular single column groups, the group key should be easy to determine, i.e: for a column grouped by Gender the key could be something like : "Male"</para>
    /// <para>For complex GroupBy operations, you will need to specify the full group key, i.e: for a group composed of Childrens and Gender, the group key would be something like: "{ Childrens = 1, Gender = M }"</para>
    /// <para>GroupedData : <see cref="DataGrid{TItem}.DisplayGroupedData"/> | GroupKey: <see cref="GroupContext{TItem}.Key"/></para>
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public Task CollapseGroups( params string[] groupKeys )
    {
        SetGroupByKeysExpanded( groupedData, groupKeys, false );

        return Task.CompletedTask;
    }

    /// <summary>
    /// Expands all groups.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public Task ExpandAllGroups()
    {
        SetGroupExpanded( groupedData, true );

        return Task.CompletedTask;
    }

    /// <summary>
    /// Collapses all groups.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public Task CollapseAllGroups()
    {
        SetGroupExpanded( groupedData, expanded: false );

        return Task.CompletedTask;
    }

    private async Task SyncSelectedItemsWithData()
    {
        var dataList = Data?.ToList();
        var selectedRowChanged = false;
        var selectedRowsChanged = false;

        if ( !( SelectedRow?.Equals( default ) ?? true )
            && ( dataList.IsNullOrEmpty() || !dataList.Any( dataItem => dataItem.IsEqual( SelectedRow ) ) ) )
        {
            SelectedRow = default;
            selectedRowChanged = true;
        }

        if ( SelectedRows is not null )
        {
            if ( dataList.IsNullOrEmpty() )
            {
                if ( SelectedRows.Any() )
                {
                    SelectedRows.Clear();
                    selectedRowsChanged = true;
                }
            }
            else
            {
                selectedRowsChanged = SelectedRows.RemoveAll( selected => !dataList.Any( dataItem => dataItem.IsEqual( selected ) ) ) > 0;
            }
        }

        if ( selectedRowChanged )
            await SelectedRowChanged.InvokeAsync( SelectedRow );

        if ( selectedRowsChanged )
            await SelectedRowsChanged.InvokeAsync( SelectedRows );
    }

    /// <summary>
    /// Marks computed CSS classes for regeneration.
    /// </summary>
    protected void DirtyClasses()
    {
        classBuilder?.Dirty();
    }

    /// <summary>
    /// Marks computed CSS styles for regeneration.
    /// </summary>
    protected void DirtyStyles()
    {
        styleBuilder?.Dirty();
    }

    private void BuildClasses( ClassBuilder builder )
    {
        builder.Append( "b-datagrid" );

        if ( !string.IsNullOrWhiteSpace( Class ) )
        {
            builder.Append( Class );
        }

        if ( !string.IsNullOrWhiteSpace( Classes?.Self ) )
        {
            builder.Append( Classes.Self );
        }
    }

    private void BuildStyles( StyleBuilder builder )
    {
        if ( !string.IsNullOrWhiteSpace( Styles?.Self ) )
        {
            builder.Append( Styles.Self.Trim().TrimEnd( ';' ) );
        }

        if ( !string.IsNullOrWhiteSpace( Style ) )
        {
            builder.Append( Style.Trim().TrimEnd( ';' ) );
        }
    }

    #endregion

    #region Events

    private async void OnCollectionChanged( object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e )
    {
        if ( e.Action == NotifyCollectionChangedAction.Add || e.Action == NotifyCollectionChangedAction.Remove || e.Action == NotifyCollectionChangedAction.Reset || e.Action == NotifyCollectionChangedAction.Move || e.Action == NotifyCollectionChangedAction.Replace )
        {
            await InvokeAsync( async () =>
            {
                await SyncSelectedItemsWithData();
                lastKnownDataCount = Data?.Count() ?? 0;
                await Reload();
            } );
        }
    }

    /// <summary>
    /// An event raised when theme settings changes.
    /// </summary>
    /// <param name="sender">An object that raised the event.</param>
    /// <param name="eventArgs"></param>
    private void OnThemeChanged( object sender, EventArgs eventArgs )
    {
        InvokeAsync( StateHasChanged );
    }

    private void ResetPaginationCts()
    {
        var oldCts = paginationContext.CancellationTokenSource;
        oldCts?.Cancel();
        paginationContext.CancellationTokenSource = new();
        oldCts?.Dispose();
    }

    private async void OnPageSizeChanged( int pageSize )
    {
        ResetPaginationCts();

        await InvokeAsync( () => PageSizeChanged.InvokeAsync( pageSize ) );

        await ReloadInternal( paginationContext.CancellationTokenSource.Token );
    }

    private async void OnPageChanged( int currentPage )
    {
        ResetPaginationCts();

        await InvokeAsync( () => PageChanged.InvokeAsync( currentPage ) );

        await ReloadInternal( paginationContext.CancellationTokenSource.Token );
    }

    #endregion

    #region Commands

    /// <summary>
    /// Sets the DataGrid into the loading state.
    /// <para>Makes sure to invoke the StateHasChanged method.</para>
    /// </summary>
    /// <param name="isLoading">Whether the grid is loading or not</param>
    public void SetLoading( bool isLoading )
    {
        IsLoading = isLoading;
        InvokeAsync( StateHasChanged );
    }

    /// <summary>
    /// Sets the DataGrid into the New state mode.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public Task New()
    {
        return New( CreateNewItem() );
    }

    /// <summary>
    /// Adds a new item to the DataGrid, either by opening it in edit mode or by adding the batch edit collection,
    /// depending on whether batch editing is enabled.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task New( TItem newItem )
    {
        if ( BatchEdit )
        {
            batchChanges ??= new();

            var batchItem = new DataGridBatchEditItem<TItem>( editItem, newItem, DataGridBatchEditItemState.New, new Dictionary<string, CellEditContext> { } );
            batchChanges.Add( batchItem );

            SetDirty();

            await BatchChange.InvokeAsync( new( batchItem ) );

            return;
        }

        if ( Virtualize && EditMode != DataGridEditMode.Popup )
        {
            await VirtualizeScrollToTop();
        }

        NewItemDefaultSetter?.Invoke( newItem );

        InitEditItem( newItem );

        editState = DataGridEditState.New;

        await InvokeAsync( StateHasChanged );
    }

    /// <summary>
    /// Sets the DataGrid into the Edit state mode for the specified item.
    /// </summary>
    /// <param name="item">Item for which to set the edit mode.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public Task Edit( TItem item )
    {
        TItem editingItem = EditItemCreator != null ? EditItemCreator.Invoke( item ) : item;

        InitEditItem( editingItem );

        editState = DataGridEditState.Edit;

        return InvokeAsync( StateHasChanged );
    }

    /// <summary>
    /// Deletes the specified item from the <see cref="Data"/> source.
    /// </summary>
    /// <param name="item">Item to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task Delete( TItem item )
    {
        if ( BatchEdit )
        {
            batchChanges ??= new();
            var existingBatchItem = GetBatchEditItem( item );
            if ( existingBatchItem is null )
            {
                existingBatchItem = new DataGridBatchEditItem<TItem>( item, item, DataGridBatchEditItemState.Delete );
                batchChanges.Add( existingBatchItem );
            }
            else
            {
                existingBatchItem.DeleteEditItem();
            }
            await BatchChange.InvokeAsync( new( existingBatchItem ) );
            await InvokeAsync( StateHasChanged );
            return;
        }

        if ( Data is ICollection<TItem> data && await IsSafeToProceed( RowRemoving, item, item ) )
        {
            var itemIsSelected = SelectedRow.IsEqual( item );
            var itemRemoved = false;

            if ( UseInternalEditing )
            {
                if ( data.Contains( item ) )
                {
                    data.Remove( item );
                    itemRemoved = true;

                    lastKnownDataCount = Data?.Count() ?? 0;
                }

                if ( itemRemoved )
                {
                    await SyncSelectedItemsWithData();
                }
            }

            if ( editState == DataGridEditState.Edit && itemIsSelected )
                editState = DataGridEditState.None;

            await RowRemoved.InvokeAsync( item );

            SetDirty();
        }

        // When deleting and the page becomes empty and we aren't the first page:
        // go to the previous page
        if ( ManualReadMode && ShowPager && Page > paginationContext.FirstVisiblePage && !Data.Any() )
        {
            await Paginate( ( Page - 1 ).ToString() );
        }

        await InvokeAsync( StateHasChanged );
    }

    /// <summary>
    /// Gets the corresponding batch edit item by the original if it exists.
    /// </summary>
    public DataGridBatchEditItem<TItem> GetBatchEditItemByOriginal( TItem item )
        => batchChanges?.Find( x => x.OldItem.IsEqual( item ) );

    /// <summary>
    /// Gets the corresponding batch edit item by the last edited item if it exists.
    /// </summary>
    public DataGridBatchEditItem<TItem> GetBatchEditItemByLastEditItem( TItem item )
        => batchChanges?.Find( x => x.NewItem.IsEqual( item ) );

    /// <summary>
    /// Gets the corresponding batch edit item by either the last edited item or the original item if it exists.
    /// </summary>
    public DataGridBatchEditItem<TItem> GetBatchEditItem( TItem item )
        => GetBatchEditItemByLastEditItem( item ) ?? GetBatchEditItemByOriginal( item );

    /// <summary>
    /// Save the internal state of the editing items.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task Save()
    {
        if ( Data == null || editState == DataGridEditState.None )
            return;

        if ( !await ValidateAll() )
        {
            return;
        }

        if ( BatchEdit )
        {
            await SaveBatch();
        }
        else
        {
            await SaveItem();
        }

        await InvokeAsync( StateHasChanged );
    }

    /// <summary>
    /// Validates the current edit operation.
    /// </summary>
    /// <returns></returns>
    public async Task<bool> ValidateAll()
    {
        if ( UseValidation )
        {
            var result = PopupVisible
                ? await dataGridModalRef.ValidateAll()
                : await dataGridRowEditRef.ValidateAll();

            return result;
        }
        return true;
    }

    /// <summary>
    /// Saves all the tracked batch edit changes.
    /// </summary>
    protected internal async Task SaveBatch()
    {
        if ( editState != DataGridEditState.None )
        {
            await SaveInternal();

            if ( editState != DataGridEditState.None )
                return;
        }

        if ( batchChanges.IsNullOrEmpty() )
            return;

        if ( await IsSafeToProceed( BatchSaving, batchChanges ) )
        {
            if ( UseInternalEditing )
            {
                foreach ( var batchChange in batchChanges )
                {
                    switch ( batchChange.State )
                    {
                        case DataGridBatchEditItemState.New:
                            if ( CanInsertNewItem && Data is ICollection<TItem> data )
                                data.Add( batchChange.NewItem );
                            break;
                        case DataGridBatchEditItemState.Edit:
                            SetItemEditedValues( batchChange.OldItem, batchChange.Values );
                            break;
                        case DataGridBatchEditItemState.Delete:
                            if ( Data is ICollection<TItem> data2 )
                                data2.Remove( batchChange.OldItem );
                            break;
                    }
                }

                lastKnownDataCount = Data?.Count() ?? 0;
            }

            await BatchSaved.InvokeAsync( new DataGridBatchSavedEventArgs<TItem>( batchChanges ) );

            var newItem = batchChanges.Exists( x => x.State == DataGridBatchEditItemState.New );
            var deletedItem = batchChanges.Exists( x => x.State == DataGridBatchEditItemState.Delete );

            if ( newItem || deletedItem )
            {
                SetDirty();
            }

            if ( ManualReadMode )
            {
                // When deleting and the page becomes empty and we aren't the first page:
                // go to the previous page
                if ( deletedItem && ShowPager && Page > paginationContext.FirstVisiblePage && !Data.Any() )
                {
                    await Paginate( ( Page - 1 ).ToString() );
                }
                else if ( newItem )
                {
                    // If a new item is added, the data should be refreshed
                    // to account for paging, sorting, and filtering

                    await HandleReadData( CancellationToken.None );
                }
            }

            batchChanges.Clear();
        }
    }

    /// <summary>
    /// Saves an ongoing edit operation.
    /// </summary>
    /// <returns></returns>
    protected internal async Task SaveInternal()
    {
        if ( Data == null || editState == DataGridEditState.None )
            return;

        await BlurActiveCellEditorAsync();

        if ( !await ValidateAll() )
        {
            pendingCellEditFocusRestore = IsCellEdit;
            await InvokeAsync( StateHasChanged );
            return;
        }

        pendingCellEditFocusRestore = false;

        if ( BatchEdit )
        {
            await SaveBatchItem();
        }
        else
        {
            await SaveItem();
        }

        activeCellEditWidth = null;
        await InvokeAsync( StateHasChanged );
    }

    private TItem CloneEditItem() => ItemCloner.Clone( editItem, CloneItemCreator );

    /// <summary>
    /// Saves the internal state of the editing items to the batch edit changes.
    /// </summary>
    /// <returns></returns>
    protected internal async Task SaveBatchItem()
    {
        if ( Data == null || editState == DataGridEditState.None )
            return;

        var editedCellContextValues = EditableColumns
        .Where( x => !string.IsNullOrEmpty( x.Field ) )
        .Select( c => new { c.Field, Context = editItemCellValues[c.ElementId] as CellEditContext } ).ToDictionary( x => x.Field, x => x.Context );

        var hasEditModifications = editState == DataGridEditState.New || ( editedCellContextValues.Any( x => x.Value.Modified ) && editState == DataGridEditState.Edit );
        if ( !hasEditModifications )
        {
            editState = DataGridEditState.None;
            return;
        }

        var editItemClone = CloneEditItem();
        SetItemEditedValues( editItemClone );

        batchChanges ??= new();
        var batchItem = GetBatchEditItem( editItem );

        if ( batchItem is null )
        {
            batchItem = new DataGridBatchEditItem<TItem>( editItem, editItemClone, editState == DataGridEditState.New ? DataGridBatchEditItemState.New : DataGridBatchEditItemState.Edit, editedCellContextValues );
            batchChanges.Add( batchItem );
        }
        else
        {
            batchItem.UpdateEditItem( editItemClone, editedCellContextValues );
        }

        if ( batchItem.State == DataGridBatchEditItemState.New )
            SetDirty();

        editState = DataGridEditState.None;
        await BatchChange.InvokeAsync( new( batchItem ) );
    }

    /// <summary>
    /// Save the internal state of the editing items.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    protected internal async Task SaveItem()
    {
        if ( Data == null || editState == DataGridEditState.None )
            return;

        var rowSavingHandler = editState == DataGridEditState.New ? RowInserting : RowUpdating;

        var editedCellValues = EditableColumns
            .Where( x => !string.IsNullOrEmpty( x.Field ) )
            .Select( c => new { c.Field, editItemCellValues[c.ElementId].CellValue } ).ToDictionary( x => x.Field, x => x.CellValue );

        var oldItem = CloneEditItem();
        var editItemClone = CloneEditItem();
        SetItemEditedValues( editItemClone );

        if ( await IsSafeToProceed( rowSavingHandler, editItem, editItemClone, editedCellValues ) )
        {
            if ( UseInternalEditing && editState == DataGridEditState.New && CanInsertNewItem && Data is ICollection<TItem> data )
            {
                data.Add( editItem );

                lastKnownDataCount = Data?.Count() ?? 0;
            }

            if ( UseInternalEditing || editState == DataGridEditState.New )
            {
                // apply edited cell values to the item
                // for new items it must be always be set, while for editing items it can be set only if it's enabled
                SetItemEditedValues( editItem );
            }

            if ( editState == DataGridEditState.New )
            {
                await RowInserted.InvokeAsync( new( editItem, editItemClone, editedCellValues ) );
                SetDirty();

                // If a new item is added, the data should be refreshed
                // to account for paging, sorting, and filtering
                if ( ManualReadMode )
                    await HandleReadData( CancellationToken.None );
            }
            else
            {
                // If editing is managed internally by the DataGrid, use the old item (the clone instance) because its values have already been updated internally.
                // If editing is managed externally (outside of DataGrid), use the edited item to allow for custom update scenarios.
                await RowUpdated.InvokeAsync( new( UseInternalEditing ? oldItem : editItem, editItemClone, editedCellValues ) );
            }

            editState = DataGridEditState.None;
            await VirtualizeOnEditCompleteScroll().AsTask();
        }
    }

    private void SetItemEditedValues( TItem item, Dictionary<string, CellEditContext> values )
    {
        foreach ( var column in EditableColumns )
        {
            if ( values.TryGetValue( column.Field, out var value ) && value.Modified )
                column.SetValue( item, value.CellValue );
        }
    }

    private void SetItemEditedValues( TItem item )
    {
        foreach ( var column in EditableColumns )
        {
            column.SetValue( item, editItemCellValues[column.ElementId].CellValue );
        }
    }

    /// <summary>
    /// Cancels any edit operation in progress.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task Cancel()
    {
        if ( BatchEdit )
        {
            if ( filteredData is ICollection<TItem> data2 )
            {
                if ( batchChanges is not null )
                {
                    foreach ( var newItem in batchChanges.Where( x => x.State == DataGridBatchEditItemState.New ) )
                        data2.Remove( newItem.NewItem );
                }

                lastKnownDataCount = Data?.Count() ?? 0;
            }

            batchChanges?.Clear();
        }

        await CancelInternal();
    }

    /// <summary>
    /// Cancels the editing of DataGrid item.
    /// </summary>
    /// <returns></returns>
    protected internal async Task CancelInternal()
    {
        editState = DataGridEditState.None;
        activeCellEditWidth = null;
        pendingCellEditFocusRestore = false;

        await VirtualizeOnEditCompleteScroll().AsTask();

        await InvokeAsync( StateHasChanged );
    }

    internal bool ConsumePendingCellEditFocusRestore()
    {
        if ( !pendingCellEditFocusRestore )
            return false;

        pendingCellEditFocusRestore = false;

        return true;
    }

    /// <summary>
    /// Selects the specified item.
    /// </summary>
    /// <param name="item">Item to select.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task Select( TItem item )
    {
        await SelectRow( item );

        if ( Virtualize )
        {
            var displayData = DisplayData;
            var index = displayData?.Index( x => x.IsEqual( item ) ) ?? -1;

            if ( index >= 0 )
            {
                ExecuteAfterRender( async () =>
                {
                    if ( tableRef is null )
                        return;

                    await JSModule.ScrollVirtualizedRowIntoView( tableRef.ElementRef, ElementId, index );
                } );
            }
        }

        await Refresh();
    }

    /// <summary>
    /// Sorts the Data for the specified column.
    /// Note that <see cref="DataGridColumn{TItem}.Sortable"/> must be enabled to be able to sort!
    /// </summary>
    /// <param name="fieldName">Field name of the column to sort.</param>
    /// <param name="sortDirection">Sort direction of the specified column, or if null it will be handled automatically.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public Task Sort( string fieldName, SortDirection? sortDirection = null )
    {
        var column = Columns.Find( x => x.Field == fieldName );

        if ( column != null )
        {
            return Sort( column, sortDirection );
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Sorts the Data for the specified column.
    /// Note that <see cref="DataGridColumn{TItem}.Sortable"/> must be enabled to be able to sort!
    /// </summary>
    /// <param name="column">Column to sort.</param>
    /// <param name="sortDirection">Sort direction of the specified column, or if null it will be handled automatically.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public Task Sort( DataGridColumn<TItem> column, SortDirection? sortDirection = null )
    {
        if ( Sortable && column.Sortable )
        {
            HandleSortColumn( column, true, sortDirection );

            return Reload();
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Applies a new sort to the datagrid using the provided columns, sort order, and sort direction. Replaces the current sorting.
    /// </summary>
    /// <param name="columns">Columns used for sorting</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <remarks>
    /// Note that <see cref="DataGridColumn{TItem}.Sortable"/> and <see cref="Sortable"/> must be enabled to be able to sort!
    /// If more than one column is specified, <see cref="SortMode"/> must be <see cref="DataGridSortMode.Multiple"/>
    /// </remarks>
    public async Task ApplySorting( params DataGridSortColumnInfo[] columns )
    {
        if ( !Sortable )
            return;

        if ( SortMode == DataGridSortMode.Single )
        {
            if ( !columns.IsNullOrEmpty() )
            {
                // Sort the DataGrid based on the first column passed
                await Sort( columns[0].Field, columns[0].SortDirection );
            }
            else if ( SortByColumns.Count == 1 )
            {
                // If the user has not passed any columns and the DataGrid is currently sorted
                // by a column, use the data-source's default sort order.
                await Sort( SortByColumns[0].Field, SortDirection.Default );
            }

            return;
        }

        await ResetSorting();

        if ( !columns.IsNullOrEmpty() )
        {
            var columnTuples = columns
                .Select( ( x, idx ) => (
                    Column: Columns.Find( c => c.Field == x.Field ),
                    Direction: x.SortDirection,
                    SortOrder: idx) )
                .Where( x => x.Column is { Sortable: true } &&
                             x.Direction != SortDirection.Default )
                .DistinctBy( x => x.Column.GetFieldToSort() );

            foreach ( var (column, direction, sortOrder) in columnTuples )
            {
                column.CurrentSortDirection = direction;
                await column.SetSortOrder( sortOrder );
                SortByColumns.Add( column );

                await SortChanged.InvokeAsync( new DataGridSortChangedEventArgs( column.GetFieldToSort(), column.Field, column.CurrentSortDirection ) );
            }
        }

        await Reload();
    }

    private async Task ResetDisplaying()
    {
        if ( Columns.IsNullOrEmpty() )
            return;

        foreach ( var column in Columns )
        {
            await column.SetDisplaying( column.GetDefaultDisplaying() );
        }
    }

    /// <summary>
    /// Resets the display order of all columns to their default state.
    /// </summary>
    /// <remarks>This method sets the internal display order of each column to <see langword="null"/>,
    /// effectively clearing any custom display order. If the <see cref="Columns"/> collection is empty or <see
    /// langword="null"/>, the method performs no action.</remarks>
    public async Task ResetDisplayOrder()
    {
        if ( Columns.IsNullOrEmpty() )
            return;

        foreach ( var column in Columns )
        {
            await column.SetDisplayOrder( column.DisplayOrder );
        }
    }

    private async Task ResetSorting()
    {
        foreach ( var column in SortByColumns )
        {
            column.CurrentSortDirection = SortDirection.Default;
            await column.ResetSortOrder();
        }

        SortByColumns.Clear();
    }

    private void ResetGrouping()
    {
        groupableColumns?.Clear();
    }

    private void ResetFiltering()
    {
        if ( Columns.IsNullOrEmpty() )
            return;

        foreach ( var column in Columns )
        {
            column.Filter.SearchValue = null;
        }
    }

    /// <summary>
    /// Triggers the DataGrid to change data source page.
    /// </summary>
    /// <remarks>
    /// Valid <paramref name="paginationCommandOrNumber"/> values are:
    /// 1-n:    Number of the page.
    /// prev:   Go to first page.
    /// next:   Go to next page.
    /// first:  Go to first page.
    /// last:   Go to last page.
    /// </remarks>
    /// <param name="paginationCommandOrNumber">Pagination command name or number(1 indexed) of the page.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public Task Paginate( string paginationCommandOrNumber )
    {
        if ( int.TryParse( paginationCommandOrNumber, out var pageNumber ) )
        {
            Page = pageNumber;
        }
        else
        {
            if ( paginationCommandOrNumber == "prev" )
            {
                Page--;

                if ( Page < 1 )
                    Page = 1;
            }
            else if ( paginationCommandOrNumber == "next" )
            {
                Page++;

                if ( Page > paginationContext.LastPage )
                    Page = paginationContext.LastPage;
            }
            else if ( paginationCommandOrNumber == "first" )
            {
                Page = 1;
            }
            else if ( paginationCommandOrNumber == "last" )
            {
                Page = paginationContext.LastPage;
            }
        }

        return InvokeAsync( StateHasChanged );
    }

    /// <summary>
    /// Clears all filters from the grid.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public Task ClearFilter()
    {
        foreach ( var column in Columns )
        {
            column.Filter.SearchValue = null;
        }

        return FilterApplyMode == DataGridFilterApplyMode.Deferred ? InvokeAsync( StateHasChanged ) : Reload();
    }

    /// <summary>
    /// Clears the corresponding column filters.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public Task ClearFilter( params string[] fieldNames )
    {
        if ( fieldNames.IsNullOrEmpty() )
            return Task.CompletedTask;

        foreach ( var column in Columns )
        {
            if ( fieldNames.Contains( column.Field ) )
            {
                column.Filter.SearchValue = null;
            }
        }

        return FilterApplyMode == DataGridFilterApplyMode.Deferred ? InvokeAsync( StateHasChanged ) : Reload();
    }

    /// <summary>
    /// Applies all pending column filters and reloads the grid from the first page.
    /// </summary>
    /// <remarks>
    /// Like <see cref="Reload"/>, this method does nothing while the grid is loading.
    /// </remarks>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task ApplyFilters()
    {
        if ( IsLoading )
        {
            return;
        }

        ResetFilterCts();
        CommitFilters();

        var pageChanged = Page != 1;
        paginationContext.ResetPage();
        virtualizeFilterChanged = true;

        if ( pageChanged )
        {
            await PageChanged.InvokeAsync( Page );
        }

        if ( Virtualize && !VirtualizeManualReadMode )
        {
            await VirtualizeScrollToTop();
        }

        await Reload( filterCancellationTokenSource.Token );
    }

    private void CommitFilters()
    {
        foreach ( var column in Columns )
        {
            column.ApplyFilter();
        }
    }

    /// <summary>
    /// Forces the internal DataGrid data to be filtered.
    /// </summary>
    /// <remarks>
    /// Keep in mind that this command will always trigger <see cref="FilteredDataChanged"/> even
    /// though not any data is actually changed.
    /// </remarks>
    [UnconditionalSuppressMessage( "Trimming", "IL2026", Justification = "FilterData uses standard Queryable operators, which preserve their Enumerable counterparts for in-memory queries." )]
    public async void FilterData()
    {
        var wasDirty = dirtyFilter;
        FilterData( Data?.AsQueryable() );

        if ( wasDirty )
            await InvokeAsync( StateHasChanged );
        else
            await Reload();
    }

    /// <summary>
    /// Updates the cell of the current editing item that matches the <paramref name="fieldName"/>.
    /// </summary>
    /// <param name="fieldName">Cell field name.</param>
    /// <param name="value">New cell value.</param>
    public void UpdateCellEditValue( string fieldName, object value )
    {
        if ( editState == DataGridEditState.None )
            return;

        var column = Columns.Find( x => x.Field == fieldName );

        if ( column != null && editItemCellValues.TryGetValue( column.ElementId, out var cellEditContext ) )
        {
            cellEditContext.CellValue = value;
        }

        InvokeAsync( StateHasChanged );
    }

    /// <summary>
    /// Reads the cell value of the current editing item that matches the <paramref name="fieldName"/>.
    /// </summary>
    /// <param name="fieldName">Cell field name.</param>
    /// <returns>Cell value.</returns>
    public object ReadCellEditValue( string fieldName )
    {
        if ( editState == DataGridEditState.None )
            return null;

        var column = Columns.Find( x => x.Field == fieldName );

        if ( column != null && editItemCellValues.TryGetValue( column.ElementId, out var cellEditContext ) )
        {
            return cellEditContext.CellValue;
        }

        return null;
    }

    /// <summary>
    /// Toggles DetailRow while evaluating the <see cref="DetailRowTrigger"/> if provided.
    /// Use <paramref name="forceDetailRow"/> to ignore <see cref="DetailRowTrigger"/> and toggle the DetailRow.
    /// </summary>
    /// <param name="item">Row item.</param>
    /// <param name="forceDetailRow">Ignores DetailRowTrigger and toggles the DetailRow.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public Task ToggleDetailRow( TItem item, bool forceDetailRow = false )
    {
        if ( forceDetailRow )
        {
            pendingForcedDetailRowToggleTracker.Register( item );
        }

        return ToggleDetailRow( item, DetailRowTriggerType.Manual, forceDetailRow, true );
    }

    /// <summary>
    /// Toggles detail row.
    /// </summary>
    protected internal Task ToggleDetailRow( TItem item, DetailRowTriggerType detailRowTriggerType, bool forceDetailRow = false, bool skipDetailRowTriggerType = false )
    {
        if ( detailRowTriggerType == DetailRowTriggerType.RowClick && pendingForcedDetailRowToggleTracker.TryConsume( item ) )
        {
            return Task.CompletedTask;
        }

        return ToggleDetailRow( GetRowInfo( item ), detailRowTriggerType, forceDetailRow, skipDetailRowTriggerType );
    }

    /// <summary>
    /// Toggles detail row.
    /// </summary>
    protected internal async Task ToggleDetailRow( DataGridRowInfo<TItem> rowInfo, DetailRowTriggerType detailRowTriggerType, bool forceDetailRow = false, bool skipDetailRowTriggerType = false )
    {
        if ( rowInfo is not null )
        {
            if ( forceDetailRow )
            {
                rowInfo.ToggleDetailRow();
            }
            else if ( DetailRowTrigger is not null )
            {
                var detailRowTriggerContext = new DetailRowTriggerEventArgs<TItem>( rowInfo.Item );
                var detailRowTriggerResult = DetailRowTrigger( detailRowTriggerContext );

                if ( !skipDetailRowTriggerType && detailRowTriggerType != detailRowTriggerContext.DetailRowTriggerType )
                    return;

                rowInfo.SetRowDetail( detailRowTriggerResult, detailRowTriggerContext.Toggleable );

                if ( rowInfo.DetailRowVisible && detailRowTriggerContext.Single )
                {
                    foreach ( var row in Rows.Where( x => !x.IsEqual( rowInfo ) ) )
                    {
                        row.SetRowDetail( false, false );
                    }
                }
            }
            else
            {
                rowInfo.ToggleDetailRow();
            }

            await Refresh();
        }
    }

    /// <summary>
    /// Expands a row.
    /// </summary>
    /// <param name="item">Row item.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public Task ExpandRow( TItem item )
        => ExpandRowInternal( item, refresh: true );

    /// <summary>
    /// Collapses a row.
    /// </summary>
    /// <param name="item">Row item.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public Task CollapseRow( TItem item )
        => CollapseRowInternal( item );

    /// <summary>
    /// Toggles a row.
    /// </summary>
    /// <param name="item">Row item.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task ToggleRow( TItem item )
    {
        if ( !IsSelfReferenceEnabled )
            return;

        if ( IsSelfReferenceRowExpanded( item ) )
        {
            await CollapseRowInternal( item );
        }
        else
        {
            await ExpandRowInternal( item, refresh: true );
        }
    }

    /// <summary>
    /// Expands all rows for the current root view.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task ExpandAllRows()
    {
        if ( !IsSelfReferenceEnabled )
            return;

        if ( dirtyFilter )
            FilterData();

        var changed = false;

        foreach ( var rootItem in GetRootViewData().ToList() )
        {
            changed |= await ExpandAllRowsInternal( rootItem, CancellationToken.None, new List<TItem>() );
        }

        if ( changed )
        {
            await NotifyExpandedRowsChanged();
            SetDirty();
            await Refresh();
        }
    }

    /// <summary>
    /// Collapses all rows.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task CollapseAllRows()
    {
        if ( !IsSelfReferenceEnabled )
            return;

        var changed = false;

        foreach ( var state in selfReferenceNodeStates.Where( x => x.Expanded ).ToList() )
        {
            state.Expanded = false;
            changed = true;

            await RowCollapsed.InvokeAsync( new DataGridExpandRowEventArgs<TItem>( state.Item ) );
        }

        if ( changed )
        {
            await NotifyExpandedRowsChanged();
            SetDirty();
            await Refresh();
        }
    }

    /// <summary>
    /// If <see cref="FixedHeader"/> or <see cref="Virtualize"/> is enabled, it will scroll position to the provided pixels.
    /// </summary>
    /// <param name="pixels">Offset in pixels from the top of the DataGrid.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public ValueTask ScrollToPixels( int pixels )
        => tableRef.ScrollToPixels( pixels );

    /// <summary>
    /// If <see cref="FixedHeader"/> or <see cref="Virtualize"/> is enabled, it will scroll position to the provided row.
    /// </summary>
    /// <param name="row">Zero-based index of DataGrid row to scroll to.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public ValueTask ScrollToRow( int row )
    {
        if ( Virtualize )
        {
            var totalRows = VirtualizeManualReadMode ? TotalItems.GetValueOrDefault() : DisplayData.Count();

            return JSModule.ScrollToVirtualizedRow( tableRef.ElementRef, ElementId, row, totalRows );
        }

        return tableRef.ScrollToRow( row );
    }

    /// <summary>
    /// Forces the active cell editor to blur so pending change events are dispatched.
    /// </summary>
    private async Task BlurActiveCellEditorAsync()
    {
        if ( tableRef is null )
            return;

        await JSModule.BlurActiveCellEditor( tableRef.ElementRef, ElementId );

        await Task.Yield();
    }

    internal ValueTask FocusNumericCellEditor( string elementId, bool selectText )
        => JSModule.FocusNumericCellEditor( elementId, selectText );

    private async Task<string> CaptureCellEditWidth( TItem item, DataGridColumn<TItem> column )
    {
        if ( tableRef is null || item is null || column is null )
            return null;

        var rowIndex = ResolveItemIndex( item );
        if ( rowIndex < 0 )
            return null;

        var width = await JSModule.GetCellWidth( tableRef.ElementRef, ElementId, rowIndex, column.ElementId );

        return width > 0
            ? $"{width}px"
            : null;
    }

    #endregion

    #region Editing

    /// <summary>
    /// Create new empty instance of TItem.
    /// </summary>
    /// <returns>Return new instance of TItem.</returns>
    private TItem CreateNewItem()
        => NewItemCreator is not null ? NewItemCreator.Invoke() : newItemCreator.Value();

    /// <summary>
    /// Prepares edit item and it's cell values for editing.
    /// </summary>
    /// <param name="item">Item to set.</param>
    [UnconditionalSuppressMessage( "Trimming", "IL2026", Justification = "The documented validation contract requires ValidationItemCreator or preserved model metadata for recursive activation." )]
    private void InitEditItem( TItem item )
    {
        editItem = item;
        editItemCellValues = new();

        validationItem = UseValidation
            ? ValidationItemCreator is null ? RecursiveObjectActivator.CreateInstance<TItem>() : ValidationItemCreator()
            : default;

        foreach ( var column in EditableColumns )
        {
            var cellValue = column.GetValue( editItem );
            editItemCellValues.Add( column.ElementId, new CellEditContext<TItem>( item, cellValue, UpdateCellEditValue, ReadCellEditValue, EditState ) );

            if ( validationItem is not null )
                column.SetValue( validationItem, cellValue );
        }
    }

    [UnconditionalSuppressMessage( "Trimming", "IL2072", Justification = "Only value-type columns are activated. Cell editing requires the application to preserve explicit public parameterless struct constructors." )]
    internal async Task HandleCellEdit( DataGridColumn<TItem> column, TItem item, string startingvalue = null )
    {
        if ( !IsCellEdit )
            return;

        await SelectRow( item, true );

        var batchEditItem = BatchEdit
            ? GetBatchEditItem( item )
            : null;


        await SaveInternal();

        if ( EditState == DataGridEditState.Edit )
            return;

        if ( IsCellEdit && column.Editable && EditState != DataGridEditState.New )
        {
            activeCellEditWidth = await CaptureCellEditWidth( item, column );

            foreach ( var editableColumn in EditableColumns )
                editableColumn.CellEditing = false;

            column.CellEditing = true;
            if ( BatchEdit )
            {
                batchEditItem = batchEditItem ??
                    GetBatchEditItem( item );
            }

            TItem editingItem = batchEditItem is not null ? batchEditItem.NewItem : item;

            InitEditItem( EditItemCreator != null ? EditItemCreator.Invoke( editingItem ) : editingItem );

            editState = DataGridEditState.Edit;

            // Apply the starting value before the first render initializes and focuses the editor.
            if ( startingvalue is not null )
            {
                Type columnType = column.GetValueType( editItem );

                if ( startingvalue == string.Empty )
                {
                    UpdateCellEditValue( column.Field, columnType.IsValueType ? Activator.CreateInstance( columnType ) : startingvalue );
                    return;
                }
                else if ( Converters.TryChangeType( startingvalue, columnType, out var parsedStartingValue ) )
                {
                    UpdateCellEditValue( column.Field, parsedStartingValue );
                    return;
                }
            }

            await InvokeAsync( StateHasChanged );
        }
    }

    internal Task OnRowMouseOverCommand( DataGridRowMouseEventArgs<TItem> eventArgs )
    {
        return RowMouseOver.InvokeAsync( eventArgs );
    }

    internal Task OnRowMouseLeaveCommand( DataGridRowMouseEventArgs<TItem> eventArgs )
    {
        return RowMouseLeave.InvokeAsync( eventArgs );
    }

    internal Task OnRowClickedCommand( DataGridRowMouseEventArgs<TItem> eventArgs )
    {
        return RowClicked.InvokeAsync( eventArgs );
    }

    internal Task OnRowDoubleClickedCommand( DataGridRowMouseEventArgs<TItem> eventArgs )
    {
        return RowDoubleClicked.InvokeAsync( eventArgs );
    }

    internal Task OnRowContextMenuCommand( DataGridRowMouseEventArgs<TItem> eventArgs )
    {
        return RowContextMenu.InvokeAsync( eventArgs );
    }

    /// <summary>
    /// Resolves item index.
    /// </summary>
    protected internal int ResolveItemIndex( TItem item )
    {
        var index = 0;

        foreach ( var displayItem in DisplayData )
        {
            if ( item.IsEqual( displayItem ) )
            {
                break;
            }

            index++;
        }

        return index;
    }

    /// <summary>
    /// Resolves the row index across the complete virtualized data set.
    /// </summary>
    internal int ResolveVirtualRowIndex( int rowIndex )
    {
        if ( rowIndex < 0 || ( VirtualizeManualReadMode && virtualizeState.StartIndex < 0 ) )
        {
            return -1;
        }

        return rowIndex + ( VirtualizeManualReadMode ? virtualizeState.StartIndex : 0 );
    }

    internal async Task OnMultiSelectCommand( DataGridMultiSelectionChangedEventArgs<TItem> eventArgs )
    {
        SelectedAllRows = false;
        UnSelectAllRows = false;

        SelectedRows ??= new();

        await HandleShiftClick( eventArgs );

        if ( eventArgs.Selected && !SelectedRows.Contains( eventArgs.Item ) && !eventArgs.ShiftKey )
        {
            SelectedRows.Add( eventArgs.Item );

            if ( MultiSelectColumn is not null )
            {
                await MultiSelectColumn.SelectionChanged.InvokeAsync( eventArgs );
            }
        }
        else if ( !eventArgs.Selected && SelectedRows.Contains( eventArgs.Item ) && !eventArgs.ShiftKey )
        {
            SelectedRows.Remove( eventArgs.Item );

            if ( MultiSelectColumn is not null )
            {
                await MultiSelectColumn.SelectionChanged.InvokeAsync( eventArgs );
            }

            if ( SelectedRow.IsEqual( eventArgs.Item ) )
            {
                await SelectedRowChanged.InvokeAsync( default );
            }
        }

        await SelectedRowsChanged.InvokeAsync( SelectedRows );
        await Refresh();
    }

    private async Task HandleShiftClick( DataGridMultiSelectionChangedEventArgs<TItem> eventArgs )
    {
        if ( eventArgs.ShiftKey )
        {
            SelectedRows.Clear();

            var currIndex = ResolveItemIndex( eventArgs.Item );

            if ( currIndex >= lastSelectedRowIndex )
            {
                foreach ( var item in DisplayData.Skip( lastSelectedRowIndex ).Take( currIndex - lastSelectedRowIndex + 1 ) )
                {
                    SelectedRows.Add( item );
                }
            }
            else
            {
                foreach ( var item in DisplayData.Skip( currIndex ).Take( lastSelectedRowIndex - currIndex + 1 ) )
                {
                    SelectedRows.Add( item );
                }
            }

            if ( !SelectedRows.Contains( SelectedRow ) )
            {
                await SelectedRowChanged.InvokeAsync( default( TItem ) );
            }
        }
        else
            lastSelectedRowIndex = ResolveItemIndex( eventArgs.Item );
    }

    /// <summary>
    /// Handles multi select all.
    /// </summary>
    protected internal async Task OnMultiSelectAll( bool selectAll )
    {
        SelectedRows ??= new();

        if ( selectAll )
        {
            SelectedRows.Clear();

            if ( RowSelectable is not null )
            {
                foreach ( var item in DisplayData )
                {
                    if ( RowSelectable.Invoke( new( item, DataGridSelectReason.MultiSelectAll ) ) )
                    {
                        SelectedRows.Add( item );
                    }
                }
            }
            else
            {
                SelectedRows.AddRange( DisplayData );
            }
        }
        else
        {
            SelectedRows.Clear();

            await SelectedRowChanged.InvokeAsync( default( TItem ) );
        }

        SelectedAllRows = selectAll;
        UnSelectAllRows = !selectAll;

        await SelectedRowsChanged.InvokeAsync( SelectedRows );
        await Refresh();
    }

    // this is to give user a way to stop save if necessary
    internal async Task<bool> IsSafeToProceed<TValues>( EventCallback<CancellableRowChange<TItem, TValues>> handler, TItem item, TItem newItem, TValues editedCellValues )
    {
        if ( handler.HasDelegate )
        {
            var args = new CancellableRowChange<TItem, TValues>( item, newItem, editedCellValues );

            await handler.InvokeAsync( args );

            if ( args.Cancel )
            {
                return false;
            }
        }

        return true;
    }

    internal async Task<bool> IsSafeToProceed( EventCallback<CancellableRowChange<TItem>> handler, TItem item, TItem newItem )
    {
        if ( handler.HasDelegate )
        {
            var args = new CancellableRowChange<TItem>( item, newItem );

            await handler.InvokeAsync( args );

            if ( args.Cancel )
            {
                return false;
            }
        }

        return true;
    }

    internal async Task<bool> IsSafeToProceed( EventCallback<DataGridBatchSavingEventArgs<TItem>> handler, IReadOnlyList<DataGridBatchEditItem<TItem>> batchEditItems )
    {
        if ( handler.HasDelegate )
        {
            var args = new DataGridBatchSavingEventArgs<TItem>( batchEditItems );

            await handler.InvokeAsync( args );

            if ( args.Cancel )
            {
                return false;
            }
        }

        return true;
    }

    #endregion

    #region Filtering

    /// <summary>
    /// Marks the current filter and view as dirty, indicating that they require updating.
    /// </summary>
    protected void SetDirty()
    {
        dirtyFilter = dirtyView = true;
    }

    /// <summary>
    /// Triggers the reload of the <see cref="DataGrid{TItem}"/> data.
    /// </summary>
    /// <returns>Returns the awaitable task.</returns>
    private async Task ReloadInternal( CancellationToken cancellationToken = default )
    {
        SetDirty();

        if ( ManualReadMode )
        {
            await InvokeAsync( () => HandleReadData( cancellationToken ) );
        }
        else if ( VirtualizeManualReadMode )
        {
            if ( virtualizeFilterChanged )
            {
                virtualizeFilterChanged = false;
                await VirtualizeScrollToTop();
            }

            if ( virtualizeRef is null )
                await InvokeAsync( () => HandleVirtualizeReadData( 0, PageSize, cancellationToken ) );
            else
                await virtualizeRef.RefreshDataAsync();
            await InvokeAsync( StateHasChanged );
        }
        else
        {
            await InvokeAsync( StateHasChanged );
        }
    }

    /// <summary>
    /// Triggers the reload of the <see cref="DataGrid{TItem}"/> data.
    /// Makes sure not to reload if the DataGrid is in a loading state.
    /// </summary>
    /// <returns>Returns the awaitable task.</returns>
    public async Task Reload( CancellationToken cancellationToken = default )
    {
        if ( IsLoading )
            return;

        await ReloadInternal( cancellationToken );
    }

    /// <summary>
    /// Notifies the <see cref="DataGrid{TItem}"/> to refresh.
    /// </summary>
    /// <returns></returns>
    public virtual async Task Refresh()
        => await InvokeAsync( StateHasChanged );

    /// <summary>
    /// Handles read data.
    /// </summary>
    protected async Task HandleReadData( CancellationToken cancellationToken )
    {
        try
        {
            IsLoading = true;

            await InvokeAsync( StateHasChanged );
            await Task.Yield();

            if ( !cancellationToken.IsCancellationRequested )
                await ReadData.InvokeAsync( new DataGridReadDataEventArgs<TItem>( DataGridReadDataMode.Paging, Columns, SortByColumns, Page, PageSize, 0, 0, cancellationToken ) );
        }
        finally
        {
            IsLoading = false;

            await InvokeAsync( StateHasChanged );
        }
    }

    /// <summary>
    /// Handles virtualize read data.
    /// </summary>
    protected async Task HandleVirtualizeReadData( int startIdx, int count, CancellationToken cancellationToken )
    {
        try
        {
            IsLoading = true;

            if ( !cancellationToken.IsCancellationRequested )
                await ReadData.InvokeAsync( new DataGridReadDataEventArgs<TItem>( DataGridReadDataMode.Virtualize, Columns, SortByColumns, 0, 0, virtualizeOffset: startIdx, virtualizeCount: count, cancellationToken ) );
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Loads the item window requested by the virtualizer.
    /// </summary>
    protected async ValueTask<ItemsProviderResult<TItem>> VirtualizeItemsProviderHandler( ItemsProviderRequest request )
    {
        // Credit to Steve Sanderson's Quickgrid implementation
        // Debounce the requests. This eliminates a lot of redundant queries at the cost of slight lag after interactions.
        // TODO: Consider making this configurable, or smarter (e.g., doesn't delay on first call in a batch, then the amount
        // of delay increases if you rapidly issue repeated requests, such as when scrolling a long way)
        await Task.Delay( 100 );

        if ( request.CancellationToken.IsCancellationRequested )
            return default;

        var requestCount = request.StartIndex > 0
            ? Math.Min( request.Count, TotalItems.Value - request.StartIndex )
            : request.Count;

        // Data may cause a render before the provider has committed the new window.
        virtualizeState.StartIndex = -1;

        await HandleVirtualizeReadData( request.StartIndex, requestCount, request.CancellationToken );
        await Task.Yield(); // This line makes sure SetParametersAsync catches up, since we depend upon Data Parameter.

        if ( request.CancellationToken.IsCancellationRequested )
        {
            return default;
        }

        virtualizeState.StartIndex = request.StartIndex;

        return new( Data.ToList(), TotalItems.Value );
    }

    internal async Task HandleSelectedCell( TItem item, DataGridRowInfo<TItem> rowInfo, DataGridColumn<TItem> column )
    {
        SelectedCell = new( item, rowInfo, column, column.ToColumnInfo( SortByColumns ), ResolveItemIndex( item ) );

        await SelectedCellChanged.InvokeAsync( SelectedCell );
    }

    /// <summary>
    /// Handles sort column.
    /// </summary>
    protected void HandleSortColumn( DataGridColumn<TItem> column, bool changeSortDirection, SortDirection? sortDirection = null ) =>
        HandleSortColumn( column, changeSortDirection, sortDirection, false );

    private void HandleSortColumn( DataGridColumn<TItem> column, bool changeSortDirection, SortDirection? sortDirection,
        bool suppressSortChangedEvent )
    {
        if ( !Sortable || !column.CanSort() )
            return;

        if ( SortMode == DataGridSortMode.Single )
        {
            // in single-mode we need to reset all other columns to default state
            foreach ( var c in Columns.Where( x => x.GetFieldToSort() != column.GetFieldToSort() ) )
            {
                c.CurrentSortDirection = SortDirection.Default;
            }

            // and also remove any column sort info except for current one
            SortByColumns.RemoveAll( x => x.GetFieldToSort() != column.GetFieldToSort() );
        }

        if ( changeSortDirection )
        {
            column.CurrentSortDirection =
                sortDirection ?? column.CurrentSortDirection.NextDirection( column.ReverseSorting );
        }

        if ( SortByColumns.TrueForAll( c => c.GetFieldToSort() != column.GetFieldToSort() ) )
        {
            var nextOrderToSort = SortByColumns.Count == 0 ? 0 : SortByColumns.Max( x => x.SortOrder ) + 1;
            column.SetSortOrder( nextOrderToSort );
            SortByColumns.Add( column );
        }
        else if ( column.CurrentSortDirection == SortDirection.Default )
        {
            SortByColumns.Remove( column );
            column.ResetSortOrder();
        }

        static Task RaiseSortChanged( DataGrid<TItem> dataGrid, DataGridColumn<TItem> c ) =>
            dataGrid.SortChanged.InvokeAsync( new DataGridSortChangedEventArgs(
                c.GetFieldToSort(),
                c.Field,
                c.CurrentSortDirection ) );

        if ( changeSortDirection && !suppressSortChangedEvent )
        {
            _ = InvokeAsync( async () =>
            {
                await RaiseSortChanged( this, column );
            } );
        }
    }

    /// <summary>
    /// Handles pagination item click.
    /// </summary>
    protected Task OnPaginationItemClick( string pageName )
    {
        if ( int.TryParse( pageName, out var pageNumber ) )
        {
            Page = pageNumber;
        }
        else
        {
            if ( pageName == "prev" )
            {
                Page--;

                if ( Page < 1 )
                    Page = 1;
            }
            else if ( pageName == "next" )
            {
                Page++;

                if ( Page > paginationContext.LastPage )
                    Page = paginationContext.LastPage;
            }
            else if ( pageName == "first" )
            {
                Page = 1;
            }
            else if ( pageName == "last" )
            {
                Page = paginationContext.LastPage;
            }
        }

        return Task.CompletedTask;
    }

    [UnconditionalSuppressMessage( "Trimming", "IL2026", Justification = "The let clauses construct anonymous types. Their expression trees reference the constructor and property getters directly." )]
    private void FilterData( IQueryable<TItem> query )
    {
        dirtyFilter = false;

        if ( query is null )
        {
            filteredData.Clear();
            FilteredDataChanged?.Invoke( new( filteredData, 0, 0 ) );

            return;
        }

        if ( !ManualReadMode )
        {
            var firstSort = true;

            foreach ( var sortByColumn in SortByColumns.OrderBy( x => x.SortOrder ) )
            {
                Func<TItem, object> sortFunction = sortByColumn.GetValueForSort;

                if ( firstSort )
                {
                    if ( sortByColumn.CurrentSortDirection == SortDirection.Ascending )
                    {
                        query = sortByColumn.SortComparer == null
                            ? query.OrderBy( x => sortFunction( x ) )
                            : query.OrderBy( x => x, sortByColumn.SortComparer );
                    }
                    else
                    {
                        query = sortByColumn.SortComparer == null
                            ? query.OrderByDescending( x => sortFunction( x ) )
                            : query.OrderByDescending( x => x, sortByColumn.SortComparer );
                    }

                    firstSort = false;
                }
                else
                {
                    if ( sortByColumn.CurrentSortDirection == SortDirection.Ascending )
                    {
                        query = sortByColumn.SortComparer is null
                            ? ( query as IOrderedQueryable<TItem> ).ThenBy( x => sortFunction( x ) )
                            : ( query as IOrderedQueryable<TItem> ).ThenBy( x => x, sortByColumn.SortComparer );
                    }
                    else
                    {
                        query = sortByColumn.SortComparer is null
                            ? ( query as IOrderedQueryable<TItem> ).ThenByDescending( x => sortFunction( x ) )
                            : ( query as IOrderedQueryable<TItem> ).ThenByDescending( x => x, sortByColumn.SortComparer );
                    }
                }

            }

            if ( CustomFilter != null )
            {
                query = from item in query
                        where item != null
                        where CustomFilter( item )
                        select item;
            }

            foreach ( var column in Columns )
            {
                if ( column.ExcludeFromFilter )
                    continue;

                if ( column.CustomFilter is not null )
                {
                    query = from item in query
                            let cellRealValue = column.GetValue( item )
                            where column.CustomFilter( cellRealValue, column.EffectiveSearchValue )
                            select item;
                }
                else
                {
                    var currentFilterMode = column.EffectiveFilterMethod;

                    var shouldCompareDates = column is DataGridDateColumn<TItem> { FilterComparisonMode: DateComparisonMode.DateOnly }
                        && DataGridFilterUtils.IsDateComparisonMethod( currentFilterMode );

                    if ( currentFilterMode == DataGridColumnFilterMethod.Between )
                    {
                        var rangeSearchValues = column.EffectiveSearchValue as object[];

                        if ( rangeSearchValues is null || rangeSearchValues.Length < 2 )
                        {
                            continue;
                        }

                        var stringSearchValue1 = ( shouldCompareDates ? DataGridFilterUtils.NormalizeDateFilterValue( rangeSearchValues[0] ) : rangeSearchValues[0] )?.ToString();
                        var stringSearchValue2 = ( shouldCompareDates ? DataGridFilterUtils.NormalizeDateFilterValue( rangeSearchValues[1] ) : rangeSearchValues[1] )?.ToString();

                        query = from item in query
                                let cellRealValue = column.GetValue( item )
                                let cellFilterValue = shouldCompareDates ? DataGridFilterUtils.NormalizeDateFilterValue( cellRealValue ) : cellRealValue
                                let cellStringValue = cellFilterValue == null ? string.Empty : cellFilterValue.ToString()
                                where CompareFilterRangeValues( cellStringValue, stringSearchValue1, stringSearchValue2, currentFilterMode, column.ColumnType, shouldCompareDates ? typeof( DateTime ) : column.GetValueType( item ) )
                                select item;

                        continue;
                    }

                    var stringSearchValue = ( shouldCompareDates ? DataGridFilterUtils.NormalizeDateFilterValue( column.EffectiveSearchValue ) : column.EffectiveSearchValue )?.ToString();

                    if ( string.IsNullOrEmpty( stringSearchValue ) )
                    {
                        continue;
                    }

                    query = from item in query
                            let cellRealValue = column.GetValue( item )
                            let cellFilterValue = shouldCompareDates ? DataGridFilterUtils.NormalizeDateFilterValue( cellRealValue ) : cellRealValue
                            let cellStringValue = cellFilterValue == null ? string.Empty : cellFilterValue.ToString()
                            where CompareFilterValues( cellStringValue, stringSearchValue, currentFilterMode, column.ColumnType, shouldCompareDates ? typeof( DateTime ) : column.GetValueType( item ) )
                            select item;
                }
            }
        }

        filteredData.Clear();

        if ( BatchEdit && !batchChanges.IsNullOrEmpty() )
        {
            var newChanges = batchChanges.Where( x => x.State == DataGridBatchEditItemState.New );

            if ( newChanges.Any() )
            {
                foreach ( var newChange in newChanges )
                {
                    filteredData.Add( newChange.NewItem );
                }
            }
        }

        var maxRowsLimit = BlazoriseLicenseLimitsHelper.GetDataGridRowsLimit( LicenseChecker );

        if ( maxRowsLimit.HasValue )
        {
            filteredData.AddRange( query.Take( maxRowsLimit.Value ).ToList() );
        }
        else
        {
            filteredData.AddRange( query.ToList() );
        }

        FilteredDataChanged?.Invoke( new(
            filteredData,
            filteredData.Count,
            ( ManualReadMode ? TotalItems : Data?.Count() ) ?? 0 ) );
    }

    private void ResetFilterCts()
    {
        var oldCts = filterCancellationTokenSource;
        oldCts?.Cancel();
        filterCancellationTokenSource = new();
        oldCts?.Dispose();
    }

    /// <summary>
    /// Handles filter changed.
    /// </summary>
    protected internal Task OnFilterChanged( DataGridColumn<TItem> column, object value )
    {
        column.Filter.SearchValue = value;

        if ( FilterApplyMode == DataGridFilterApplyMode.Deferred )
        {
            return Task.CompletedTask;
        }

        ResetFilterCts();

        virtualizeFilterChanged = true;
        return Reload( filterCancellationTokenSource.Token );
    }

    private bool CompareFilterRangeValues( string searchValue, string value1, string value2, DataGridColumnFilterMethod? columnFilterMethod, DataGridColumnType columnType, Type columnValueType )
    {
        if ( columnFilterMethod is not null )
        {
            switch ( columnFilterMethod )
            {
                case DataGridColumnFilterMethod.Between:
                    if ( columnType == DataGridColumnType.Numeric )
                    {
                        if ( columnValueType == typeof( decimal ) || columnValueType == typeof( decimal? ) )
                            return decimal.TryParse( value1, out var value1Decimal ) && decimal.TryParse( value2, out var value2Decimal ) && decimal.TryParse( searchValue, out var searchValueDecimal ) && searchValueDecimal >= value1Decimal && searchValueDecimal <= value2Decimal;

                        if ( columnValueType == typeof( double ) || columnValueType == typeof( double? ) )
                            return double.TryParse( value1, out var value1Double ) && double.TryParse( value2, out var value2Double ) && double.TryParse( searchValue, out var searchValueDouble ) && searchValueDouble >= value1Double && searchValueDouble <= value2Double;

                        if ( columnValueType == typeof( float ) || columnValueType == typeof( float? ) )
                            return float.TryParse( value1, out var value1Float ) && float.TryParse( value2, out var value2Float ) && double.TryParse( searchValue, out var searchValueFloat ) && searchValueFloat >= value1Float && searchValueFloat <= value2Float;

                        if ( columnValueType == typeof( int ) || columnValueType == typeof( int? ) )
                            return int.TryParse( value1, out var value1Int ) && int.TryParse( value2, out var value2Int ) && int.TryParse( searchValue, out var searchValueInt ) && searchValueInt >= value1Int && searchValueInt <= value2Int;

                        if ( columnValueType == typeof( short ) || columnValueType == typeof( short? ) )
                            return short.TryParse( value1, out var value1Short ) && short.TryParse( value2, out var value2Short ) && short.TryParse( searchValue, out var searchValueShort ) && searchValueShort >= value1Short && searchValueShort <= value2Short;
                    }
                    else if ( columnType == DataGridColumnType.Date )
                    {
                        if ( columnValueType == typeof( DateTime ) || columnValueType == typeof( DateTime? ) )
                            return DateTime.TryParse( value1, out var value1DateTime ) && DateTime.TryParse( value2, out var value2DateTime ) && DateTime.TryParse( searchValue, out var searchValueDateTime ) && searchValueDateTime >= value1DateTime && searchValueDateTime <= value2DateTime;

                        if ( columnValueType == typeof( DateTimeOffset ) || columnValueType == typeof( DateTimeOffset? ) )
                            return DateTimeOffset.TryParse( value1, out var value1DateTimeOffset ) && DateTimeOffset.TryParse( value2, out var value2DateTimeOffset ) && DateTimeOffset.TryParse( searchValue, out var searchValueDateTimeOffset ) && searchValueDateTimeOffset >= value1DateTimeOffset && searchValueDateTimeOffset <= value2DateTimeOffset;

                        if ( columnValueType == typeof( DateOnly ) || columnValueType == typeof( DateOnly? ) )
                            return DateOnly.TryParse( value1, out var value1DateOnly ) && DateOnly.TryParse( value2, out var value2DateOnly ) && DateOnly.TryParse( searchValue, out var searchValueDateOnly ) && searchValueDateOnly >= value1DateOnly && searchValueDateOnly <= value2DateOnly;

                        if ( columnValueType == typeof( TimeOnly ) || columnValueType == typeof( TimeOnly? ) )
                            return TimeOnly.TryParse( value1, out var value1TimeOnly ) && TimeOnly.TryParse( value2, out var value2TimeOnly ) && TimeOnly.TryParse( searchValue, out var searchValueTimeOnly ) && searchValueTimeOnly >= value1TimeOnly && searchValueTimeOnly <= value2TimeOnly;

                        if ( columnValueType == typeof( TimeSpan ) || columnValueType == typeof( TimeSpan? ) )
                            return TimeSpan.TryParse( value1, out var value1TimeSpan ) && TimeSpan.TryParse( value2, out var value2TimeSpan ) && TimeSpan.TryParse( searchValue, out var searchValueTimeSpan ) && searchValueTimeSpan >= value1TimeSpan && searchValueTimeSpan <= value2TimeSpan;
                    }
                    return false;
            }
            return false;

        }
        return false;
    }
    private bool CompareFilterValues( string searchValue, string compareTo, DataGridColumnFilterMethod? columnFilterMethod, DataGridColumnType columnType, Type columnValueType )
    {
        if ( columnFilterMethod is not null )
        {
            switch ( columnFilterMethod )
            {
                case DataGridColumnFilterMethod.StartsWith:
                    return searchValue.StartsWith( compareTo, StringComparison.OrdinalIgnoreCase );
                case DataGridColumnFilterMethod.EndsWith:
                    return searchValue.EndsWith( compareTo, StringComparison.OrdinalIgnoreCase );
                case DataGridColumnFilterMethod.Equals:
                    if ( columnType == DataGridColumnType.Numeric )
                    {
                        if ( columnValueType == typeof( decimal ) || columnValueType == typeof( decimal? ) )
                            return decimal.TryParse( compareTo, out var compareToDecimal ) && decimal.TryParse( searchValue, out var searchValueDecimal ) && searchValueDecimal == compareToDecimal;

                        if ( columnValueType == typeof( double ) || columnValueType == typeof( double? ) )
                            return double.TryParse( compareTo, out var compareToDouble ) && double.TryParse( searchValue, out var searchValueDouble ) && searchValueDouble == compareToDouble;

                        if ( columnValueType == typeof( float ) || columnValueType == typeof( float? ) )
                            return float.TryParse( compareTo, out var compareToFloat ) && float.TryParse( searchValue, out var searchValueFloat ) && searchValueFloat == compareToFloat;

                        if ( columnValueType == typeof( int ) || columnValueType == typeof( int? ) )
                            return int.TryParse( compareTo, out var compareToInt ) && int.TryParse( searchValue, out var searchValueInt ) && searchValueInt == compareToInt;

                        if ( columnValueType == typeof( short ) || columnValueType == typeof( short? ) )
                            return short.TryParse( compareTo, out var compareToShort ) && short.TryParse( searchValue, out var searchValueShort ) && searchValueShort == compareToShort;
                    }
                    else if ( columnType == DataGridColumnType.Date )
                    {
                        if ( columnValueType == typeof( DateTime ) || columnValueType == typeof( DateTime? ) )
                            return DateTime.TryParse( compareTo, out var compareToDateTime ) && DateTime.TryParse( searchValue, out var searchValueDateTime ) && searchValueDateTime == compareToDateTime;

                        if ( columnValueType == typeof( DateTimeOffset ) || columnValueType == typeof( DateTimeOffset? ) )
                            return DateTimeOffset.TryParse( compareTo, out var compareToDateTimeOffset ) && DateTimeOffset.TryParse( searchValue, out var searchValueDateTimeOffset ) && searchValueDateTimeOffset == compareToDateTimeOffset;

                        if ( columnValueType == typeof( DateOnly ) || columnValueType == typeof( DateOnly? ) )
                            return DateOnly.TryParse( compareTo, out var compareToDateOnly ) && DateOnly.TryParse( searchValue, out var SearchValueDateOnly ) && SearchValueDateOnly == compareToDateOnly;

                        if ( columnValueType == typeof( TimeOnly ) || columnValueType == typeof( TimeOnly? ) )
                            return TimeOnly.TryParse( compareTo, out var compareToTimeOnly ) && TimeOnly.TryParse( searchValue, out var searchValueTimeOnly ) && searchValueTimeOnly == compareToTimeOnly;

                        if ( columnValueType == typeof( TimeSpan ) || columnValueType == typeof( TimeSpan? ) )
                            return TimeSpan.TryParse( compareTo, out var compareToTimeSpan ) && TimeSpan.TryParse( searchValue, out var searchValueTimeSpan ) && searchValueTimeSpan == compareToTimeSpan;
                    }

                    return searchValue.Equals( compareTo, StringComparison.OrdinalIgnoreCase );
                case DataGridColumnFilterMethod.NotEquals:
                    if ( columnType == DataGridColumnType.Numeric )
                    {
                        if ( columnValueType == typeof( decimal ) || columnValueType == typeof( decimal? ) )
                            return decimal.TryParse( compareTo, out var compareToDecimal ) && decimal.TryParse( searchValue, out var searchValueDecimal ) && searchValueDecimal != compareToDecimal;

                        if ( columnValueType == typeof( double ) || columnValueType == typeof( double? ) )
                            return double.TryParse( compareTo, out var compareToDouble ) && double.TryParse( searchValue, out var searchValueDouble ) && searchValueDouble != compareToDouble;

                        if ( columnValueType == typeof( float ) || columnValueType == typeof( float? ) )
                            return float.TryParse( compareTo, out var compareToFloat ) && float.TryParse( searchValue, out var searchValueFloat ) && searchValueFloat != compareToFloat;

                        if ( columnValueType == typeof( int ) || columnValueType == typeof( int? ) )
                            return int.TryParse( compareTo, out var compareToInt ) && int.TryParse( searchValue, out var searchValueInt ) && searchValueInt != compareToInt;

                        if ( columnValueType == typeof( short ) || columnValueType == typeof( short? ) )
                            return short.TryParse( compareTo, out var compareToShort ) && short.TryParse( searchValue, out var searchValueShort ) && searchValueShort != compareToShort;
                    }
                    else if ( columnType == DataGridColumnType.Date )
                    {
                        if ( columnValueType == typeof( DateTime ) || columnValueType == typeof( DateTime? ) )
                            return DateTime.TryParse( compareTo, out var compareToDateTime ) && DateTime.TryParse( searchValue, out var searchValueDateTime ) && searchValueDateTime != compareToDateTime;

                        if ( columnValueType == typeof( DateTimeOffset ) || columnValueType == typeof( DateTimeOffset? ) )
                            return DateTimeOffset.TryParse( compareTo, out var compareToDateTimeOffset ) && DateTimeOffset.TryParse( searchValue, out var searchValueDateTimeOffset ) && searchValueDateTimeOffset != compareToDateTimeOffset;

                        if ( columnValueType == typeof( DateOnly ) || columnValueType == typeof( DateOnly? ) )
                            return DateOnly.TryParse( compareTo, out var compareToDateOnly ) && DateOnly.TryParse( searchValue, out var SearchValueDateOnly ) && SearchValueDateOnly != compareToDateOnly;

                        if ( columnValueType == typeof( TimeOnly ) || columnValueType == typeof( TimeOnly? ) )
                            return TimeOnly.TryParse( compareTo, out var compareToTimeOnly ) && TimeOnly.TryParse( searchValue, out var searchValueTimeOnly ) && searchValueTimeOnly != compareToTimeOnly;

                        if ( columnValueType == typeof( TimeSpan ) || columnValueType == typeof( TimeSpan? ) )
                            return TimeSpan.TryParse( compareTo, out var compareToTimeSpan ) && TimeSpan.TryParse( searchValue, out var searchValueTimeSpan ) && searchValueTimeSpan != compareToTimeSpan;
                    }
                    return !searchValue.Equals( compareTo, StringComparison.OrdinalIgnoreCase );
                case DataGridColumnFilterMethod.LessThan:
                    if ( columnType == DataGridColumnType.Numeric )
                    {
                        if ( columnValueType == typeof( decimal ) || columnValueType == typeof( decimal? ) )
                            return decimal.TryParse( compareTo, out var compareToDecimal ) && decimal.TryParse( searchValue, out var searchValueDecimal ) && searchValueDecimal < compareToDecimal;

                        if ( columnValueType == typeof( double ) || columnValueType == typeof( double? ) )
                            return double.TryParse( compareTo, out var compareToDouble ) && double.TryParse( searchValue, out var searchValueDouble ) && searchValueDouble < compareToDouble;

                        if ( columnValueType == typeof( float ) || columnValueType == typeof( float? ) )
                            return float.TryParse( compareTo, out var compareToFloat ) && float.TryParse( searchValue, out var searchValueFloat ) && searchValueFloat < compareToFloat;

                        if ( columnValueType == typeof( int ) || columnValueType == typeof( int? ) )
                            return int.TryParse( compareTo, out var compareToInt ) && int.TryParse( searchValue, out var searchValueInt ) && searchValueInt < compareToInt;

                        if ( columnValueType == typeof( short ) || columnValueType == typeof( short? ) )
                            return short.TryParse( compareTo, out var compareToShort ) && short.TryParse( searchValue, out var searchValueShort ) && searchValueShort < compareToShort;
                    }
                    else if ( columnType == DataGridColumnType.Date )
                    {
                        if ( columnValueType == typeof( DateTime ) || columnValueType == typeof( DateTime? ) )
                            return DateTime.TryParse( compareTo, out var compareToDateTime ) && DateTime.TryParse( searchValue, out var searchValueDateTime ) && searchValueDateTime < compareToDateTime;

                        if ( columnValueType == typeof( DateTimeOffset ) || columnValueType == typeof( DateTimeOffset? ) )
                            return DateTimeOffset.TryParse( compareTo, out var compareToDateTimeOffset ) && DateTimeOffset.TryParse( searchValue, out var searchValueDateTimeOffset ) && searchValueDateTimeOffset < compareToDateTimeOffset;

                        if ( columnValueType == typeof( DateOnly ) || columnValueType == typeof( DateOnly? ) )
                            return DateOnly.TryParse( compareTo, out var compareToDateOnly ) && DateOnly.TryParse( searchValue, out var SearchValueDateOnly ) && SearchValueDateOnly < compareToDateOnly;

                        if ( columnValueType == typeof( TimeOnly ) || columnValueType == typeof( TimeOnly? ) )
                            return TimeOnly.TryParse( compareTo, out var compareToTimeOnly ) && TimeOnly.TryParse( searchValue, out var searchValueTimeOnly ) && searchValueTimeOnly < compareToTimeOnly;

                        if ( columnValueType == typeof( TimeSpan ) || columnValueType == typeof( TimeSpan? ) )
                            return TimeSpan.TryParse( compareTo, out var compareToTimeSpan ) && TimeSpan.TryParse( searchValue, out var searchValueTimeSpan ) && searchValueTimeSpan < compareToTimeSpan;
                    }
                    return false;
                case DataGridColumnFilterMethod.LessThanOrEqual:
                    if ( columnType == DataGridColumnType.Numeric )
                    {
                        if ( columnValueType == typeof( decimal ) || columnValueType == typeof( decimal? ) )
                            return decimal.TryParse( compareTo, out var compareToDecimal ) && decimal.TryParse( searchValue, out var searchValueDecimal ) && searchValueDecimal <= compareToDecimal;

                        if ( columnValueType == typeof( double ) || columnValueType == typeof( double? ) )
                            return double.TryParse( compareTo, out var compareToDouble ) && double.TryParse( searchValue, out var searchValueDouble ) && searchValueDouble <= compareToDouble;

                        if ( columnValueType == typeof( float ) || columnValueType == typeof( float? ) )
                            return float.TryParse( compareTo, out var compareToFloat ) && float.TryParse( searchValue, out var searchValueFloat ) && searchValueFloat <= compareToFloat;

                        if ( columnValueType == typeof( int ) || columnValueType == typeof( int? ) )
                            return int.TryParse( compareTo, out var compareToInt ) && int.TryParse( searchValue, out var searchValueInt ) && searchValueInt <= compareToInt;

                        if ( columnValueType == typeof( short ) || columnValueType == typeof( short? ) )
                            return short.TryParse( compareTo, out var compareToShort ) && short.TryParse( searchValue, out var searchValueShort ) && searchValueShort <= compareToShort;
                    }
                    else if ( columnType == DataGridColumnType.Date )
                    {
                        if ( columnValueType == typeof( DateTime ) || columnValueType == typeof( DateTime? ) )
                            return DateTime.TryParse( compareTo, out var compareToDateTime ) && DateTime.TryParse( searchValue, out var searchValueDateTime ) && searchValueDateTime <= compareToDateTime;

                        if ( columnValueType == typeof( DateTimeOffset ) || columnValueType == typeof( DateTimeOffset? ) )
                            return DateTimeOffset.TryParse( compareTo, out var compareToDateTimeOffset ) && DateTimeOffset.TryParse( searchValue, out var searchValueDateTimeOffset ) && searchValueDateTimeOffset <= compareToDateTimeOffset;

                        if ( columnValueType == typeof( DateOnly ) || columnValueType == typeof( DateOnly? ) )
                            return DateOnly.TryParse( compareTo, out var compareToDateOnly ) && DateOnly.TryParse( searchValue, out var SearchValueDateOnly ) && SearchValueDateOnly <= compareToDateOnly;

                        if ( columnValueType == typeof( TimeOnly ) || columnValueType == typeof( TimeOnly? ) )
                            return TimeOnly.TryParse( compareTo, out var compareToTimeOnly ) && TimeOnly.TryParse( searchValue, out var searchValueTimeOnly ) && searchValueTimeOnly <= compareToTimeOnly;

                        if ( columnValueType == typeof( TimeSpan ) || columnValueType == typeof( TimeSpan? ) )
                            return TimeSpan.TryParse( compareTo, out var compareToTimeSpan ) && TimeSpan.TryParse( searchValue, out var searchValueTimeSpan ) && searchValueTimeSpan <= compareToTimeSpan;
                    }
                    return false;
                case DataGridColumnFilterMethod.GreaterThan:
                    if ( columnType == DataGridColumnType.Numeric )
                    {
                        if ( columnValueType == typeof( decimal ) || columnValueType == typeof( decimal? ) )
                            return decimal.TryParse( compareTo, out var compareToDecimal ) && decimal.TryParse( searchValue, out var searchValueDecimal ) && searchValueDecimal > compareToDecimal;

                        if ( columnValueType == typeof( double ) || columnValueType == typeof( double? ) )
                            return double.TryParse( compareTo, out var compareToDouble ) && double.TryParse( searchValue, out var searchValueDouble ) && searchValueDouble > compareToDouble;

                        if ( columnValueType == typeof( float ) || columnValueType == typeof( float? ) )
                            return float.TryParse( compareTo, out var compareToFloat ) && float.TryParse( searchValue, out var searchValueFloat ) && searchValueFloat > compareToFloat;

                        if ( columnValueType == typeof( int ) || columnValueType == typeof( int? ) )
                            return int.TryParse( compareTo, out var compareToInt ) && int.TryParse( searchValue, out var searchValueInt ) && searchValueInt > compareToInt;

                        if ( columnValueType == typeof( short ) || columnValueType == typeof( short? ) )
                            return short.TryParse( compareTo, out var compareToShort ) && short.TryParse( searchValue, out var searchValueShort ) && searchValueShort > compareToShort;
                    }
                    else if ( columnType == DataGridColumnType.Date )
                    {
                        if ( columnValueType == typeof( DateTime ) || columnValueType == typeof( DateTime? ) )
                            return DateTime.TryParse( compareTo, out var compareToDateTime ) && DateTime.TryParse( searchValue, out var searchValueDateTime ) && searchValueDateTime > compareToDateTime;

                        if ( columnValueType == typeof( DateTimeOffset ) || columnValueType == typeof( DateTimeOffset? ) )
                            return DateTimeOffset.TryParse( compareTo, out var compareToDateTimeOffset ) && DateTimeOffset.TryParse( searchValue, out var searchValueDateTimeOffset ) && searchValueDateTimeOffset > compareToDateTimeOffset;

                        if ( columnValueType == typeof( DateOnly ) || columnValueType == typeof( DateOnly? ) )
                            return DateOnly.TryParse( compareTo, out var compareToDateOnly ) && DateOnly.TryParse( searchValue, out var SearchValueDateOnly ) && SearchValueDateOnly > compareToDateOnly;

                        if ( columnValueType == typeof( TimeOnly ) || columnValueType == typeof( TimeOnly? ) )
                            return TimeOnly.TryParse( compareTo, out var compareToTimeOnly ) && TimeOnly.TryParse( searchValue, out var searchValueTimeOnly ) && searchValueTimeOnly > compareToTimeOnly;

                        if ( columnValueType == typeof( TimeSpan ) || columnValueType == typeof( TimeSpan? ) )
                            return TimeSpan.TryParse( compareTo, out var compareToTimeSpan ) && TimeSpan.TryParse( searchValue, out var searchValueTimeSpan ) && searchValueTimeSpan > compareToTimeSpan;
                    }
                    return false;
                case DataGridColumnFilterMethod.GreaterThanOrEqual:
                    if ( columnType == DataGridColumnType.Numeric )
                    {
                        if ( columnValueType == typeof( decimal ) || columnValueType == typeof( decimal? ) )
                            return decimal.TryParse( compareTo, out var compareToDecimal ) && decimal.TryParse( searchValue, out var searchValueDecimal ) && searchValueDecimal >= compareToDecimal;

                        if ( columnValueType == typeof( double ) || columnValueType == typeof( double? ) )
                            return double.TryParse( compareTo, out var compareToDouble ) && double.TryParse( searchValue, out var searchValueDouble ) && searchValueDouble >= compareToDouble;

                        if ( columnValueType == typeof( float ) || columnValueType == typeof( float? ) )
                            return float.TryParse( compareTo, out var compareToFloat ) && float.TryParse( searchValue, out var searchValueFloat ) && searchValueFloat >= compareToFloat;

                        if ( columnValueType == typeof( int ) || columnValueType == typeof( int? ) )
                            return int.TryParse( compareTo, out var compareToInt ) && int.TryParse( searchValue, out var searchValueInt ) && searchValueInt >= compareToInt;

                        if ( columnValueType == typeof( short ) || columnValueType == typeof( short? ) )
                            return short.TryParse( compareTo, out var compareToShort ) && short.TryParse( searchValue, out var searchValueShort ) && searchValueShort >= compareToShort;
                    }
                    else if ( columnType == DataGridColumnType.Date )
                    {
                        if ( columnValueType == typeof( DateTime ) || columnValueType == typeof( DateTime? ) )
                            return DateTime.TryParse( compareTo, out var compareToDateTime ) && DateTime.TryParse( searchValue, out var searchValueDateTime ) && searchValueDateTime >= compareToDateTime;

                        if ( columnValueType == typeof( DateTimeOffset ) || columnValueType == typeof( DateTimeOffset? ) )
                            return DateTimeOffset.TryParse( compareTo, out var compareToDateTimeOffset ) && DateTimeOffset.TryParse( searchValue, out var searchValueDateTimeOffset ) && searchValueDateTimeOffset >= compareToDateTimeOffset;

                        if ( columnValueType == typeof( DateOnly ) || columnValueType == typeof( DateOnly? ) )
                            return DateOnly.TryParse( compareTo, out var compareToDateOnly ) && DateOnly.TryParse( searchValue, out var SearchValueDateOnly ) && SearchValueDateOnly >= compareToDateOnly;

                        if ( columnValueType == typeof( TimeOnly ) || columnValueType == typeof( TimeOnly? ) )
                            return TimeOnly.TryParse( compareTo, out var compareToTimeOnly ) && TimeOnly.TryParse( searchValue, out var searchValueTimeOnly ) && searchValueTimeOnly >= compareToTimeOnly;

                        if ( columnValueType == typeof( TimeSpan ) || columnValueType == typeof( TimeSpan? ) )
                            return TimeSpan.TryParse( compareTo, out var compareToTimeSpan ) && TimeSpan.TryParse( searchValue, out var searchValueTimeSpan ) && searchValueTimeSpan >= compareToTimeSpan;
                    }
                    return false;
                case DataGridColumnFilterMethod.Contains:
                default:
                    return searchValue.Contains( compareTo, StringComparison.OrdinalIgnoreCase );
            }
        }

        return FilterMethod switch
        {
            DataGridFilterMethod.StartsWith => searchValue.StartsWith( compareTo, StringComparison.OrdinalIgnoreCase ),
            DataGridFilterMethod.EndsWith => searchValue.EndsWith( compareTo, StringComparison.OrdinalIgnoreCase ),
            DataGridFilterMethod.Equals => searchValue.Equals( compareTo, StringComparison.OrdinalIgnoreCase ),
            DataGridFilterMethod.NotEquals => !searchValue.Equals( compareTo, StringComparison.OrdinalIgnoreCase ),
            _ => searchValue.Contains( compareTo, StringComparison.OrdinalIgnoreCase ),
        };
    }

    private IEnumerable<TItem> FilterViewData()
    {
        if ( dirtyFilter )
            FilterData();

        var sourceData = GetRootViewData();

        if ( !IsSelfReferenceEnabled )
        {
            selfReferenceViewInfos.Clear();
            return sourceData;
        }

        return BuildSelfReferenceViewData( sourceData );
    }

    private IEnumerable<TItem> BuildSelfReferenceViewData( IEnumerable<TItem> sourceData )
    {
        selfReferenceViewInfos.Clear();

        if ( sourceData is null )
            return Enumerable.Empty<TItem>();

        var flatViewData = new List<TItem>();

        foreach ( var rootItem in sourceData )
        {
            AppendSelfReferenceViewData( flatViewData, rootItem, 0, new List<TItem>() );
        }

        return flatViewData;
    }

    private void AppendSelfReferenceViewData( List<TItem> flatViewData, TItem item, int level, List<TItem> parentChain )
    {
        var rowState = GetSelfReferenceNodeState( item );
        var expandable = ResolveSelfReferenceRowExpandable( item, rowState );

        selfReferenceViewInfos.Add( new DataGridExpandItemInfo<TItem>( item, level, expandable, rowState.Expanded ) );
        flatViewData.Add( item );

        if ( !rowState.Expanded || !expandable || !rowState.ChildrenLoaded || rowState.Children.IsNullOrEmpty() )
            return;

        parentChain.Add( item );

        foreach ( var child in rowState.Children )
        {
            if ( parentChain.Any( x => x.IsEqual( child ) ) )
                continue;

            AppendSelfReferenceViewData( flatViewData, child, level + 1, parentChain );
        }

        parentChain.RemoveAt( parentChain.Count - 1 );
    }

    private Task SelectRow( TItem item, bool forceSelect = false )
    {
        if ( editState != DataGridEditState.None && !forceSelect )
            return Task.CompletedTask;

        SelectedRow = item;
        return SelectedRowChanged.InvokeAsync( item );
    }

    internal int GetRowNavigationPageSize()
    {
        if ( Virtualize )
        {
            var visibleRowCount = Rows?.Count ?? 0;
            if ( visibleRowCount <= 0 )
                return 1;

            var overscan = VirtualizeOptions?.OverscanCount ?? 0;
            var adjusted = visibleRowCount - Math.Min( overscan, Math.Max( visibleRowCount - 1, 0 ) );
            return Math.Max( 1, adjusted );
        }

        if ( !ManualReadMode )
            return Math.Max( 1, PageSize );

        var renderedRows = Rows?.Count ?? 0;
        if ( renderedRows > 0 )
            return renderedRows;

        return Math.Max( 1, PageSize );
    }

    /// <summary>
    /// Returns row info.
    /// </summary>
    public DataGridRowInfo<TItem> GetRowInfo( TItem item )
        => Rows?.LastOrDefault( x => x.Item.IsEqual( item ) );

    #endregion

    #region SelfReference

    private async Task NotifyExpandedRowsChanged()
    {
        var expandedRows = selfReferenceNodeStates.Where( x => x.Expanded ).Select( x => x.Item ).ToList();
        ExpandedRows = expandedRows;

        if ( ExpandedRowsChanged.HasDelegate )
            await ExpandedRowsChanged.InvokeAsync( expandedRows );
    }

    private void ResetSelfReferenceState()
    {
        selfReferenceNodeStates.Clear();
        selfReferenceViewInfos.Clear();
        ExpandedRows = new List<TItem>();
    }

    private bool ApplyExpandedRows( IList<TItem> expandedRows )
    {
        var changed = false;
        var expandedItems = expandedRows?.ToList() ?? new List<TItem>();

        foreach ( var state in selfReferenceNodeStates )
        {
            var shouldExpand = expandedItems.Any( x => x.IsEqual( state.Item ) );

            if ( shouldExpand && !ResolveSelfReferenceRowExpandable( state.Item, state ) )
                shouldExpand = false;

            if ( state.Expanded != shouldExpand )
            {
                state.Expanded = shouldExpand;
                changed = true;
            }
        }

        foreach ( var expandedItem in expandedItems )
        {
            var state = GetSelfReferenceNodeState( expandedItem );

            if ( !ResolveSelfReferenceRowExpandable( expandedItem, state ) )
                continue;

            if ( !state.Expanded )
            {
                state.Expanded = true;
                changed = true;
            }
        }

        return changed;
    }

    private async Task<bool> ExpandAllRowsInternal( TItem item, CancellationToken cancellationToken, List<TItem> parentChain )
    {
        if ( parentChain.Any( x => x.IsEqual( item ) ) )
            return false;

        parentChain.Add( item );

        try
        {
            var changed = await ExpandRowInternal( item, refresh: false, notifyExpandedRowsChanged: false, cancellationToken );
            var state = GetSelfReferenceNodeState( item, false );

            if ( state is null || !state.ChildrenLoaded || state.Children.IsNullOrEmpty() )
                return changed;

            foreach ( var child in state.Children )
            {
                changed |= await ExpandAllRowsInternal( child, cancellationToken, parentChain );
            }

            return changed;
        }
        finally
        {
            parentChain.RemoveAt( parentChain.Count - 1 );
        }
    }

    private async Task<bool> ExpandRowInternal( TItem item, bool refresh, bool notifyExpandedRowsChanged = true, CancellationToken cancellationToken = default )
    {
        if ( !IsSelfReferenceEnabled )
        {
            return false;
        }

        var rowState = GetSelfReferenceNodeState( item );

        if ( !ResolveSelfReferenceRowExpandable( item, rowState ) )
        {
            return false;
        }

        await EnsureSelfReferenceChildrenLoaded( item, rowState, cancellationToken );

        if ( !rowState.Expandable || rowState.Expanded )
        {
            return false;
        }

        if ( ExpandMode == DataGridExpandMode.Single )
        {
            foreach ( var expandedState in selfReferenceNodeStates.Where( x => x.Expanded && !x.Item.IsEqual( item ) ).ToList() )
            {
                expandedState.Expanded = false;

                await RowCollapsed.InvokeAsync( new DataGridExpandRowEventArgs<TItem>( expandedState.Item ) );
            }
        }

        rowState.Expanded = true;

        await RowExpanded.InvokeAsync( new DataGridExpandRowEventArgs<TItem>( item ) );

        if ( notifyExpandedRowsChanged )
        {
            await NotifyExpandedRowsChanged();
        }

        SetDirty();

        if ( refresh )
        {
            await Refresh();
        }

        return true;
    }

    private async Task CollapseRowInternal( TItem item )
    {
        if ( !IsSelfReferenceEnabled )
        {
            return;
        }

        var rowState = GetSelfReferenceNodeState( item, false );

        if ( rowState is null || !rowState.Expanded )
        {
            return;
        }

        rowState.Expanded = false;

        await RowCollapsed.InvokeAsync( new DataGridExpandRowEventArgs<TItem>( item ) );
        await NotifyExpandedRowsChanged();

        SetDirty();

        await Refresh();
    }

    private IEnumerable<TItem> GetRootViewData()
    {
        if ( ManualReadMode || Virtualize )
        {
            return filteredData;
        }

        var skipElements = ( Page - 1 ) * PageSize;

        if ( skipElements > filteredData.Count )
        {
            Page = paginationContext.LastPage;
            skipElements = ( Page - 1 ) * PageSize;
        }

        return filteredData.Skip( skipElements ).Take( PageSize );
    }

    private async Task EnsureSelfReferenceChildrenLoaded( TItem item, DataGridExpandNodeState<TItem> rowState, CancellationToken cancellationToken )
    {
        if ( rowState.ChildrenLoaded )
            return;

        if ( !ReadChildData.HasDelegate )
        {
            rowState.Children = new();
            rowState.ChildrenLoaded = true;
            rowState.Expandable = false;
            rowState.ExpandableResolved = true;
            rowState.Expanded = false;
            return;
        }

        var childArgs = new DataGridReadChildDataEventArgs<TItem>( item, cancellationToken );
        await ReadChildData.InvokeAsync( childArgs );

        rowState.Children = childArgs.Data?.ToList() ?? new();
        rowState.ChildrenLoaded = true;

        if ( rowState.Children.Count == 0 )
        {
            rowState.Expandable = false;
            rowState.ExpandableResolved = true;
            rowState.Expanded = false;
        }
        else if ( !rowState.ExpandableResolved )
        {
            rowState.Expandable = true;
            rowState.ExpandableResolved = true;
        }
    }

    private bool ResolveSelfReferenceRowExpandable( TItem item, DataGridExpandNodeState<TItem> rowState )
    {
        if ( rowState.ExpandableResolved )
            return rowState.Expandable;

        if ( ExpandRowTrigger is not null )
        {
            var triggerArgs = new DataGridExpandRowTriggerEventArgs<TItem>( item );
            rowState.Expandable = ExpandRowTrigger( triggerArgs ) && triggerArgs.Expandable;
        }
        else
        {
            rowState.Expandable = ReadChildData.HasDelegate;
        }

        rowState.ExpandableResolved = true;

        if ( !rowState.Expandable )
            rowState.Expanded = false;

        return rowState.Expandable;
    }

    private DataGridExpandNodeState<TItem> GetSelfReferenceNodeState( TItem item, bool createIfNotExists = true )
    {
        var rowState = selfReferenceNodeStates.LastOrDefault( x => x.Item.IsEqual( item ) );

        if ( rowState is null && createIfNotExists )
        {
            rowState = new( item );
            selfReferenceNodeStates.Add( rowState );
        }

        return rowState;
    }

    /// <summary>
    /// Gets self-reference nesting level for the row item.
    /// </summary>
    /// <param name="item">Row item.</param>
    /// <returns>SelfReference level starting from 0.</returns>
    internal int GetSelfReferenceRowLevel( TItem item )
        => selfReferenceViewInfos.LastOrDefault( x => x.Item.IsEqual( item ) )?.Level ?? 0;

    /// <summary>
    /// Gets whether the self-reference row is expandable.
    /// </summary>
    /// <param name="item">Row item.</param>
    /// <returns>True if the row can be expanded.</returns>
    internal bool IsSelfReferenceRowExpandable( TItem item )
    {
        var viewInfo = selfReferenceViewInfos.LastOrDefault( x => x.Item.IsEqual( item ) );
        if ( viewInfo is not null )
            return viewInfo.Expandable;

        var rowState = GetSelfReferenceNodeState( item, false ) ?? GetSelfReferenceNodeState( item );
        return ResolveSelfReferenceRowExpandable( item, rowState );
    }

    /// <summary>
    /// Gets whether the self-reference row is currently expanded.
    /// </summary>
    /// <param name="item">Row item.</param>
    /// <returns>True if expanded.</returns>
    internal bool IsSelfReferenceRowExpanded( TItem item )
    {
        var viewInfo = selfReferenceViewInfos.LastOrDefault( x => x.Item.IsEqual( item ) );
        if ( viewInfo is not null )
            return viewInfo.Expanded;

        return GetSelfReferenceNodeState( item, false )?.Expanded ?? false;
    }

    /// <summary>
    /// Gets a regular display column used for self-reference indentation and toggle.
    /// If a regular column defines <see cref="DataGridColumn{TItem}.ExpandTemplate"/>,
    /// that column is used as the self-reference host.
    /// </summary>
    /// <param name="columns">Row columns.</param>
    /// <returns>The self-reference column.</returns>
    internal DataGridColumn<TItem> GetSelfReferenceColumn( IEnumerable<DataGridColumn<TItem>> columns )
    {
        if ( columns.IsNullOrEmpty() )
            return null;

        var regularColumns = columns.Where( x => x.IsRegularColumn ).ToList();

        if ( regularColumns.IsNullOrEmpty() )
            return null;

        var templateColumn = regularColumns.FirstOrDefault( x => x.ExpandTemplate is not null );

        if ( templateColumn is not null )
            return templateColumn;

        var minimumRecommendedWidth = ( SelfReferenceIndentSize * 4 * 16d ) + 16d;

        var preferredColumn = regularColumns.FirstOrDefault( x =>
        {
            var fixedWidth = x.Width?.FixedSize;
            return !fixedWidth.HasValue
                || fixedWidth.Value <= 0
                || fixedWidth.Value >= minimumRecommendedWidth;
        } );

        return preferredColumn ?? regularColumns.OrderByDescending( x => x.Width?.FixedSize ?? 0d ).First();
    }

    #endregion

    #endregion

    #region Properties

    /// <summary>
    /// Cascaded theme settings.
    /// </summary>
    [CascadingParameter] public Theme Theme { get; set; }

    /// <summary>
    /// Gets or sets the <see cref="IJSUtilitiesModule"/> instance.
    /// </summary>
    [Inject] public IJSUtilitiesModule JSUtilitiesModule { get; set; }

    /// <summary>
    /// Gets or sets the license checker for the user session.
    /// </summary>
    [Inject] internal BlazoriseLicenseChecker LicenseChecker { get; set; }

    /// <summary>
    /// Gets or sets The service provider.
    /// </summary>
    [Inject] internal IServiceProvider ServiceProvider { get; set; }

    /// <summary>
    /// Whether the cell enters edit mode on single click.
    /// </summary>
    internal bool IsCellEditOnSingleClick
        => IsCellEdit && ( EditModeOptions?.CellEditOnSingleClick ?? false );

    /// <summary>
    /// Whether the cell enters edit mode on double click.
    /// </summary>
    internal bool IsCellEditOnDoubleClick
        => IsCellEdit && ( EditModeOptions?.CellEditOnDoubleClick ?? true );

    /// <summary>
    /// Whether the cell selects all text on edit.
    /// </summary>
    internal bool IsCellEditSelectTextOnEdit
        => IsCellEdit && ( EditModeOptions?.CellEditSelectTextOnEdit ?? false );

    /// <summary>
    /// Whether the Datagrid is Cell Navigable.
    /// </summary>
    internal bool IsCellNavigable
        => NavigationMode == DataGridNavigationMode.Cell;

    /// <summary>
    /// Whether the Datagrid is Row Navigable.
    /// </summary>
    internal bool IsRowNavigable
        => NavigationMode == DataGridNavigationMode.Row;

    /// <summary>
    /// Whether the TIem is a dynamic item.
    /// </summary>
    internal bool IsDynamicItem
        => typeof( TItem ) == typeof( ExpandoObject );

    /// <summary>
    /// Makes sure the DataGrid has columns defined as groupable.
    /// </summary>
    /// <returns></returns>
    internal bool IsGroupableByColumn
        => Groupable && ShowGrouping && ( Columns.Exists( x => x.Groupable ) );

    /// <summary>
    /// Makes sure the DataGrid has enough defined conditions to group data.
    /// </summary>
    /// <returns></returns>
    internal bool IsGroupEnabled
        => Groupable && ( GroupBy is not null || !groupableColumns.IsNullOrEmpty() );

    /// <summary>
    /// Makes sure the DataGrid has enough defined conditions to display self-reference.
    /// </summary>
    internal bool IsSelfReferenceEnabled
        => !IsGroupEnabled
           && ( ReadChildData.HasDelegate
                || ExpandRowTrigger is not null
                || ExpandedRows is not null
                || RowExpanded.HasDelegate
                || RowCollapsed.HasDelegate );

    /// <summary>
    /// Gets whether row click should toggle row expansion.
    /// </summary>
    internal bool IsExpandByRowClick
        => ExpandTrigger == DataGridExpandTrigger.RowClick
            || ExpandTrigger == DataGridExpandTrigger.RowAndToggleClick;

    /// <summary>
    /// Gets whether toggle icon click should toggle row expansion.
    /// </summary>
    internal bool IsExpandByToggleClick
        => ExpandTrigger == DataGridExpandTrigger.ToggleClick
            || ExpandTrigger == DataGridExpandTrigger.RowAndToggleClick;

    /// <summary>
    /// Gets self-reference indentation size in rem.
    /// </summary>
    internal double SelfReferenceIndentSize
        => ExpandOptions?.IndentSize ?? DataGridExpandOptions.DefaultIndentSize;

    /// <summary>
    /// Gets self-reference expand icon.
    /// </summary>
    internal IconName SelfReferenceExpandIcon
        => ExpandOptions?.ExpandIcon ?? DataGridExpandOptions.DefaultExpandIcon;

    /// <summary>
    /// Gets self-reference collapse icon.
    /// </summary>
    internal IconName SelfReferenceCollapseIcon
        => ExpandOptions?.CollapseIcon ?? DataGridExpandOptions.DefaultCollapseIcon;

    /// <summary>
    /// Gets the DataGrid columns that are currently marked for Grouping Count.
    /// </summary>
    internal int GroupableColumnsCount
        => groupableColumns?.Count ?? 0;

    /// <summary>
    /// Whether the DataGrid is considered to be in a FixedHeader state.
    /// </summary>
    internal bool IsFixedHeader
        => Virtualize || FixedHeader;

    /// <summary>
    /// Whether the DataGrid is considered in is Cell Edit Mode.
    /// </summary>
    protected internal bool IsCellEdit
        => Editable && EditMode == DataGridEditMode.Cell;

    /// <summary>
    /// Gets the DataGrid standard class and other existing Class
    /// </summary>
    protected string ClassNames
        => classBuilder.Class;

    /// <summary>
    /// Gets the DataGrid standard styles and other existing Style.
    /// </summary>
    protected string StyleNames
        => styleBuilder.Styles;

    /// <summary>
    /// Gets the data to show on grid based on the filter and current page.
    /// </summary>
    protected List<DataGridRowInfo<TItem>> Rows { get; } = new();

    /// <summary>
    /// List of all the columns associated with this datagrid.
    /// </summary>
    protected List<DataGridColumn<TItem>> Columns { get; } = new();

    /// <summary>
    /// List of all the aggregate columns associated with this datagrid.
    /// </summary>
    protected List<DataGridAggregate<TItem>> Aggregates { get; } = new();

    /// <summary>
    /// Gets only columns that are available for editing.
    /// </summary>
    protected internal IEnumerable<DataGridColumn<TItem>> EditableColumns => Columns.Where( x => !x.ExcludeFromEdit && x.Editable );

    /// <summary>
    /// Gets only columns that are available for display in the grid.
    /// </summary>
    internal IEnumerable<DataGridColumn<TItem>> DisplayableColumns
    {
        get
        {
            var orderedDisplayColumns = Columns
                .Where( x => x.IsDisplayable || x.Displaying )
                .OrderBy( x => x.GetDisplayOrder() );


            if ( !IsGroupHeaderCaptionsEnabled )
            {
                foreach ( var orderedDisplayColumn in orderedDisplayColumns )
                {
                    yield return orderedDisplayColumn;

                }
                yield break;
            }

            var orderedDisplayColumnsAsList = orderedDisplayColumns.ToList();

            for ( int i = 0; i < orderedDisplayColumnsAsList.Count; i++ )
            {
                var displayColumn = orderedDisplayColumnsAsList[i];
                yield return displayColumn;

                if ( !string.IsNullOrWhiteSpace( displayColumn.HeaderGroupCaption ) && orderedDisplayColumnsAsList.Count > i + 1 )
                {
                    var toRemove = new List<DataGridColumn<TItem>>();

                    foreach ( var remainingDisplayColumn in orderedDisplayColumnsAsList.Skip( i + 1 ) )
                    {
                        if ( remainingDisplayColumn.HeaderGroupCaption == displayColumn.HeaderGroupCaption )
                        {
                            yield return remainingDisplayColumn;
                            toRemove.Add( remainingDisplayColumn );
                        }
                    }

                    orderedDisplayColumnsAsList.RemoveAll( x => toRemove.Contains( x ) );
                }
            }
        }
    }

    /// <summary>
    /// Gets only columns that are available for display in the grid group header.
    /// </summary>
    internal IEnumerable<(DataGridColumn<TItem> col, int colSpan)> DisplayableHeaderGroupColumns
    {
        get
        {
            var orderedDisplayColumns = Columns
                .Where( x => x.IsDisplayable || x.Displaying )
                .OrderBy( x => x.GetDisplayOrder() )
                .ToList();


            for ( int i = 0; i < orderedDisplayColumns.Count; i++ )
            {
                var displayColumn = orderedDisplayColumns[i];
                var colSpan = 1;

                if ( !string.IsNullOrWhiteSpace( displayColumn.HeaderGroupCaption ) && orderedDisplayColumns.Count > i + 1 )
                {
                    var toRemove = new List<DataGridColumn<TItem>>();

                    foreach ( var remainingDisplayColumn in orderedDisplayColumns.Skip( i + 1 ) )
                    {
                        if ( remainingDisplayColumn.HeaderGroupCaption == displayColumn.HeaderGroupCaption )
                        {
                            colSpan++;
                            toRemove.Add( remainingDisplayColumn );
                        }
                    }

                    orderedDisplayColumns.RemoveAll( x => toRemove.Contains( x ) );
                }

                yield return ( (displayColumn, colSpan) );
            }

        }
    }

    /// <summary>
    /// Gets or sets whether user can see group header column captions.
    /// </summary>
    internal bool IsGroupHeaderCaptionsEnabled
        => ShowHeaderGroupCaptions && Columns.Exists( x => !string.IsNullOrWhiteSpace( x.HeaderGroupCaption ) );

    /// <summary>
    /// Returns true if <see cref="Data"/> is safe to modify.
    /// </summary>
    protected bool CanInsertNewItem => Editable && Data is ICollection<TItem>;

    /// <summary>
    /// Returns true if any aggregate is defines on columns.
    /// </summary>
    protected bool HasAggregates => Aggregates.Count > 0;

    /// <summary>
    /// If true, aggregates will be shown on top of the table.
    /// </summary>
    protected bool ShowAggregatesOnTop => AggregateRowPosition == DataGridAggregateRowPosition.Top || AggregateRowPosition == DataGridAggregateRowPosition.TopAndBottom;

    /// <summary>
    /// If true, aggregates will be shown on bottom of the table.
    /// </summary>
    protected bool ShowAggregatesOnBottom => AggregateRowPosition == DataGridAggregateRowPosition.Bottom || AggregateRowPosition == DataGridAggregateRowPosition.TopAndBottom;

    /// <summary>
    /// Returns true if the data rows should be displayed, including while a loading overlay is visible.
    /// </summary>
    protected bool IsDisplayDataVisible => !IsLoadingReplacementVisible && !IsEmptyTemplateVisible;

    /// <summary>
    /// Resolves the default loading display mode based on whether a loading template is supplied.
    /// </summary>
    protected DataGridLoadingDisplayMode EffectiveLoadingDisplayMode
        => LoadingDisplayMode == DataGridLoadingDisplayMode.Default
            ? LoadingTemplate is not null ? DataGridLoadingDisplayMode.Replace : DataGridLoadingDisplayMode.None
            : LoadingDisplayMode;

    /// <summary>
    /// Returns true if custom or default loading content should be displayed in a non-virtualized grid.
    /// </summary>
    protected bool IsLoadingTemplateVisible => !IsNewItemInGrid && IsLoading && !Virtualize && EffectiveLoadingDisplayMode != DataGridLoadingDisplayMode.None;

    /// <summary>
    /// Returns true if loading content should overlay the grid.
    /// </summary>
    protected bool IsLoadingOverlayVisible => IsLoadingTemplateVisible && EffectiveLoadingDisplayMode == DataGridLoadingDisplayMode.Overlay;

    /// <summary>
    /// Returns true if loading content should replace the data rows.
    /// </summary>
    protected bool IsLoadingReplacementVisible => IsLoadingTemplateVisible && EffectiveLoadingDisplayMode == DataGridLoadingDisplayMode.Replace;

    /// <summary>
    /// Returns true if ReadData will be invoked.
    /// </summary>
    public bool IsLoading { get; protected set; }

    /// <summary>
    /// Returns true if EmptyTemplate is set and Data is null or empty.
    /// </summary>
    protected bool IsEmptyTemplateVisible
        => !IsLoading && !IsNewItemInGrid && EmptyTemplate != null && Data.IsNullOrEmpty() && VirtualizeRendered;

    /// <summary>
    /// Returns true if EmptyFilterTemplate is set and FilteredData is null or empty.
    /// </summary>
    protected bool IsEmptyFilterTemplateVisible
        => !IsLoading && !IsNewItemInGrid && EmptyFilterTemplate != null && ( !Data.IsNullOrEmpty() && FilteredData.IsNullOrEmpty() ) && VirtualizeRendered;

    /// <summary>
    /// Returns true if Virtualize is false or if Virtualize is true &amp; Rendered
    /// This flag is to make sure Templates don't 'fight' for control over the Virtualize Initial Render.
    /// </summary>
    protected bool VirtualizeRendered => !Virtualize || ( Virtualize && Rendered );

    /// <summary>
    /// Returns true if the pager or column chooser should be displayed, including while a loading overlay is visible.
    /// </summary>
    protected bool IsPagerVisible
        => ( ShowPager || ShowColumnChooser ) && !IsLoadingReplacementVisible && ( ( IsButtonRowVisible && ButtonRowTemplate != null ) || !IsEmptyTemplateVisible );

    /// <summary>
    /// Returns true if current state is for new item and editing fields are shown on datagrid.
    /// </summary>
    protected bool IsNewItemInGrid
        => Editable && editState == DataGridEditState.New && EditMode != DataGridEditMode.Popup;

    /// <summary>
    /// Returns true if the datagrid is in edit mode and the item is the currently selected edititem
    /// </summary>
    protected bool IsEditItemInGrid( TItem item )
    {
        var insideGridEditMode = Editable && editState == DataGridEditState.Edit && EditMode != DataGridEditMode.Popup;
        var hasBeenBatchEditItem = BatchEdit && ( GetBatchEditItemByOriginal( item )?.NewItem.IsEqual( editItem ) ?? false );

        return insideGridEditMode && ( hasBeenBatchEditItem || item.IsEqual( editItem ) );
    }

    /// <summary>
    /// True if user is using <see cref="ReadData"/> for loading the data.
    /// </summary>
    public bool ManualReadMode => ReadData.HasDelegate && !Virtualize;

    /// <summary>
    /// True if user is using <see cref="ReadData"/> and <see cref="Virtualize"/> for loading the data.
    /// </summary>
    public bool VirtualizeManualReadMode => ReadData.HasDelegate && Virtualize;

    /// <summary>
    /// Gets the current datagrid editing state.
    /// </summary>
    public DataGridEditState EditState => editState;

    /// <summary>
    /// Gets the sort column info for current SortMode.
    /// </summary>
    protected List<DataGridColumn<TItem>> SortByColumns => sortByColumnsDictionary[SortMode];

    /// <summary>
    /// True if button row should be rendered.
    /// </summary>
    public bool IsButtonRowVisible => CommandMode is DataGridCommandMode.Default or DataGridCommandMode.ButtonRow;

    /// <summary>
    /// True if command buttons should be rendered.
    /// </summary>
    public bool IsCommandVisible => Editable && CommandMode is DataGridCommandMode.Default or DataGridCommandMode.Commands;

    /// <summary>
    /// Trigger to unselect all rows.
    /// Set it back to false.
    /// </summary>
    internal bool UnSelectAllRows { get; set; }

    /// <summary>
    /// Trigger to select all rows.
    /// </summary>
    internal bool SelectedAllRows { get; set; }

    /// <summary>
    /// Checks if the DataGrid is currently on single selection mode.
    /// </summary>
    internal bool SingleSelect
        => ( SelectionMode == DataGridSelectionMode.Single );

    /// <summary>
    /// Checks if the DataGrid is currently on multiple selection mode.
    /// </summary>
    internal bool MultiSelect
        => ( SelectionMode == DataGridSelectionMode.Multiple );

    /// <summary>
    /// Tracks whether the current client is a Macintosh Operating System.
    /// </summary>
    internal bool IsClientMacintoshOS { get; private set; }

    /// <summary>
    /// Gets template for title of popup modal. Defaults to <c>Built-in template</c>.
    /// </summary>
    /// <remarks>Displays "Row Edit" when editing and "Row Create" when creating.</remarks>
    [Parameter]
    public RenderFragment<PopupTitleContext<TItem>> PopupTitleTemplate { get; set; } = context =>
    {
        return builder =>
        {
            builder.AddContent( 0, context.EditState == DataGridEditState.Edit ? "Row Edit" : "Row Create" );
        };
    };

    /// <summary>
    /// Gets the flag which indicates if popup editor is visible.
    /// </summary>
    protected bool PopupVisible => EditMode == DataGridEditMode.Popup && EditState != DataGridEditState.None;

    /// <summary>
    /// Disable the default form behaviour where pressing enter submits the form and posts the page which is not expected in typical SPA fashion.
    /// </summary>
    private bool PreventDefaultSubmitBehavior =>
        ( IsCellEdit && ( CommandColumn is null || !CommandColumn.SaveCommandAllowed ) )
        || ( Filterable && !SubmitFormOnEnter ); //prevents submits on Enter within Filter input

    /// <summary>
    /// Specifies the size of popup dialog.
    /// </summary>
    [Parameter] public ModalSize PopupSize { get; set; } = ModalSize.Default;

    /// <summary>
    /// Occurs before the popup dialog is closed.
    /// </summary>
    [Parameter] public Func<ModalClosingEventArgs, Task> PopupClosing { get; set; }

    /// <summary>
    /// Gets the reference to the associated command column.
    /// </summary>
    public DataGridCommandColumn<TItem> CommandColumn { get; private set; }

    /// <summary>
    /// Gets the reference to the associated multiselect column.
    /// </summary>
    public DataGridMultiSelectColumn<TItem> MultiSelectColumn { get; private set; }

    /// <summary>
    /// Checks if the MultiSelectAll is checked, meaning that all of the current view rows are selected.
    /// </summary>
    private bool IsMultiSelectAllChecked
        => ( !SelectedRows.IsNullOrEmpty() )
            && DisplayData.Any()
            && !DisplayData.Except( SelectedRows ).Any();

    /// <summary>
    /// Checks if the MultiSelectAll is indeterminate, meaning that only some of the current view rows are selected.
    /// </summary>
    private bool IsMultiSelectAllIndeterminate
    {
        get
        {
            var hasSelectedRows = SelectedRows?.Any() ?? false;

            if ( hasSelectedRows )
            {
                var unselectedRows = DisplayData.Except( SelectedRows ).Count();

                return MultiSelect && unselectedRows > 0 && unselectedRows < DisplayData.Count();
            }

            return false;
        }
    }

    /// <summary>
    /// Gets true if <see cref="ShowValidationsSummary"/> is enabled, and there are validation error messages <seealso cref="ValidationsSummaryErrors"/>.
    /// </summary>
    internal bool HasValidationsSummary => ShowValidationsSummary && ValidationsSummaryErrors?.Length > 0;

    /// <summary>
    /// Gets the pagination context.
    /// </summary>
    protected PaginationContext<TItem> PaginationContext => paginationContext;

    /// <summary>
    /// Gets the pagination templates.
    /// </summary>
    protected PaginationTemplates<TItem> PaginationTemplates => paginationTemplates;

    /// <summary>
    /// Specifies the data source displayed by the data grid.
    /// </summary>
    [Parameter]
    public IEnumerable<TItem> Data { get; set; }

    /// <summary>
    /// Specifies the aggregate data shown when using manual read mode.
    /// </summary>
    /// <remarks>
    /// Used only in manual read mode along with the <see cref="ReadData"/> handler.
    /// </remarks>
    [Parameter] public IEnumerable<TItem> AggregateData { get; set; }

    /// <summary>
    /// Specifies the total number of items available when data is loaded through <see cref="ReadData"/>. Defaults to <c>0</c>.
    /// </summary>
    /// <remarks>
    /// This field must be set only when <see cref="ReadData"/> is used to load the data.
    /// <para>Uses the filtered item count for local data, or 0 until supplied when using ReadData.</para>
    /// </remarks>
    [Parameter] public int? TotalItems { get => paginationContext.TotalItems; set => paginationContext.TotalItems = value; }

    /// <summary>
    /// Gets the data after all of the filters have being applied.
    /// </summary>
    public IEnumerable<TItem> FilteredData
    {
        get
        {
            if ( dirtyFilter )
                FilterData();

            return filteredData;
        }
    }

    /// <summary>
    /// Raises an event every time that filtered data is refreshed.
    /// </summary>
    [Parameter] public Action<DataGridFilteredDataEventArgs<TItem>> FilteredDataChanged { get; set; }

    /// <summary>
    /// Gets the data to show on grid based on the filter and current page.
    /// </summary>
    public IEnumerable<TItem> DisplayData
    {
        get
        {
            if ( dirtyView )
                viewData = FilterViewData();

            dirtyView = false;

            return viewData ?? Enumerable.Empty<TItem>();
        }
    }

    /// <summary>
    /// Gets the grouped data to show on grid based on the filter, current page &amp; grouping.
    /// </summary>
    public IEnumerable<GroupContext<TItem>> DisplayGroupedData
    {
        get
        {
            if ( dirtyView )
                GroupDisplayData();

            return groupedData ?? Enumerable.Empty<GroupContext<TItem>>();
        }
    }

    /// <summary>
    /// Gets the Batch Changes.
    /// </summary>
    public IReadOnlyList<DataGridBatchEditItem<TItem>> BatchChanges
    {
        get
        {
            return batchChanges;
        }
    }

    /// <summary>
    /// Specifies the behaviour of datagrid editing.
    /// </summary>
    /// <remarks>
    /// Disabling this option will send all changes to the RowInserted and RowUpdated but nothing will be saved unless the user manually update the item values.
    /// </remarks>
    [Parameter] public bool UseInternalEditing { get; set; } = true;

    /// <summary>
    /// Determines whether users can edit datagrid rows.
    /// </summary>
    [Parameter] public bool Editable { get; set; }

    /// <summary>
    /// Determines whether the datagrid will use the Virtualize functionality.
    /// </summary>
    [Parameter] public bool Virtualize { get; set; }

    /// <summary>
    /// Specifies Virtualize options when using the Virtualize functionality.
    /// </summary>
    [Parameter] public VirtualizeOptions VirtualizeOptions { get; set; }

#if NET11_0_OR_GREATER
    /// <summary>
    /// Compares rows loaded by a virtualized data provider. Supply a comparer based on a unique key when a reload returns new instances.
    /// </summary>
    [Parameter] public IEqualityComparer<TItem> VirtualizeItemComparer { get; set; } = EqualityComparer<TItem>.Default;
#endif

    /// <summary>
    /// Specifies Pager options.
    /// </summary>
    [Parameter] public DataGridPagerOptions PagerOptions { get; set; }

    /// <summary>
    /// Determines whether users can resize datagrid columns.
    /// </summary>
    [Parameter] public bool Resizable { get; set; }

    /// <summary>
    /// Determines whether the user can resize on header or columns.
    /// </summary>
    [Parameter] public TableResizeMode ResizeMode { get; set; }

    /// <summary>
    /// Determines whether end-users can sort data by the column's values.
    /// </summary>
    [Parameter] public bool Sortable { get; set; } = true;

    /// <summary>
    /// Determines whether the user can sort only by one column or by multiple.
    /// </summary>
    [Parameter] public DataGridSortMode SortMode { get; set; } = DataGridSortMode.Multiple;

    /// <summary>
    /// Determines whether users can filter rows by its cell values.
    /// </summary>
    [Parameter] public bool Filterable { get; set; }

    /// <summary>
    /// Specifies the filter mode.
    /// </summary>
    [Parameter] public DataGridFilterMode FilterMode { get; set; }

    /// <summary>
    /// Determines when column filter changes are applied. Defaults to <see cref="DataGridFilterApplyMode.Immediate"/>.
    /// </summary>
    /// <remarks>
    /// In deferred mode, editing or clearing column filters does not reload data. Call <see cref="ApplyFilters"/>
    /// to apply pending values and operators. Paging, sorting, and <see cref="Reload"/> use the last applied filters.
    /// </remarks>
    [Parameter] public DataGridFilterApplyMode FilterApplyMode { get; set; }

    /// <summary>
    /// Determines whether the data will be grouped. Column groups need to be configured.
    /// </summary>
    [Parameter] public bool Groupable { get; set; }

    /// <summary>
    /// Defines a custom GroupBy function. <see cref="Groupable"/> needs to be active.
    /// If this is defined at the DataGrid level, column grouping will not be considered.
    /// </summary>
    [Parameter] public Func<TItem, object> GroupBy { get; set; }

    /// <summary>
    /// Determines whether user can see and edit column grouping.
    /// </summary>
    [Parameter] public bool ShowGrouping { get; set; }

    /// <summary>
    /// Determines whether user can see a column captions.
    /// </summary>
    [Parameter] public bool ShowCaptions { get; set; } = true;

    /// <summary>
    /// Determines whether users can navigate datagrid by using pagination controls.
    /// </summary>
    [Parameter] public bool ShowPager { get; set; }

    /// <summary>
    /// Specifies the position of the pager.
    /// </summary>
    [Parameter] public DataGridPagerPosition PagerPosition { get; set; } = DataGridPagerPosition.Bottom;

    /// <summary>
    /// Specifies the position of the aggregate row.
    /// </summary>
    [Parameter] public DataGridAggregateRowPosition AggregateRowPosition { get; set; } = DataGridAggregateRowPosition.Bottom;

    /// <summary>
    /// Determines whether users can adjust the page size of the datagrid.
    /// </summary>
    [Parameter] public bool ShowPageSizes { get => paginationContext.ShowPageSizes; set => paginationContext.ShowPageSizes = value; }

    /// <summary>
    /// Specifies the chooseable page sizes of the datagrid. Defaults to <c>5, 10, 25, 50, 100, 250</c>.
    /// </summary>
    [Parameter] public IEnumerable<int> PageSizes { get => paginationContext.PageSizes; set => paginationContext.PageSizes = value; }

    /// <summary>
    /// Specifies the current page number. Defaults to <c>1</c>.
    /// </summary>
    [Parameter] public int Page { get => paginationContext.Page; set => paginationContext.Page = value; }

    /// <summary>
    /// Occurs after the selected page has changed.
    /// </summary>
    [Parameter] public EventCallback<int> PageChanged { get; set; }

    /// <summary>
    /// Defines content of table body for empty DisplayData.
    /// </summary>
    [Parameter] public RenderFragment EmptyTemplate { get; set; }

    /// <summary>
    /// Defines content of table body for the empty filter DisplayData.
    /// </summary>
    [Parameter] public RenderFragment EmptyFilterTemplate { get; set; }

    /// <summary>
    /// Defines content of cell body for empty DisplayData.
    /// </summary>
    [Parameter] public RenderFragment<CellDisplayContext<TItem>> EmptyCellTemplate { get; set; }

    /// <summary>
    /// Defines custom content displayed while loading.
    /// </summary>
    /// <remarks>
    /// Placement is controlled by <see cref="LoadingDisplayMode"/>. Overlay mode centers the content;
    /// virtualized grids render it inside placeholder rows. When omitted, Overlay and Replace modes
    /// use a built-in spinner, with a backdrop in Overlay mode.
    /// </remarks>
    [Parameter] public RenderFragment LoadingTemplate { get; set; }

    /// <summary>
    /// Specifies how loading content is displayed. Defaults to <see cref="DataGridLoadingDisplayMode.Default"/>.
    /// </summary>
    /// <remarks>
    /// Default mode replaces rows only when <see cref="LoadingTemplate"/> is supplied.
    /// None disables loading content. Virtualized grids use placeholder rows for enabled loading content.
    /// </remarks>
    [Parameter] public DataGridLoadingDisplayMode LoadingDisplayMode { get; set; } = DataGridLoadingDisplayMode.Default;

    /// <summary>
    /// Defines content of button row of pager.
    /// </summary>
    [Parameter] public RenderFragment<ButtonRowContext<TItem>> ButtonRowTemplate { get; set; }

    /// <summary>
    /// Defines content of column chooser of pager.
    /// </summary>
    [Parameter] public RenderFragment<ColumnChooserContext<TItem>> ColumnChooserTemplate { get; set; }

    /// <summary>
    /// Defines content of first button of pager.
    /// </summary>
    [Parameter] public RenderFragment FirstPageButtonTemplate { get => paginationTemplates.FirstPageButtonTemplate; set => paginationTemplates.FirstPageButtonTemplate = value; }

    /// <summary>
    /// Defines content of last button of pager.
    /// </summary>
    [Parameter] public RenderFragment LastPageButtonTemplate { get => paginationTemplates.LastPageButtonTemplate; set => paginationTemplates.LastPageButtonTemplate = value; }

    /// <summary>
    /// Defines content of previous button of pager.
    /// </summary>
    [Parameter] public RenderFragment PreviousPageButtonTemplate { get => paginationTemplates.PreviousPageButtonTemplate; set => paginationTemplates.PreviousPageButtonTemplate = value; }

    /// <summary>
    /// Defines content of next button of pager.
    /// </summary>
    [Parameter] public RenderFragment NextPageButtonTemplate { get => paginationTemplates.NextPageButtonTemplate; set => paginationTemplates.NextPageButtonTemplate = value; }

    /// <summary>
    /// Defines content of page buttons of pager.
    /// </summary>
    [Parameter] public RenderFragment<PageButtonContext> PageButtonTemplate { get => paginationTemplates.PageButtonTemplate; set => paginationTemplates.PageButtonTemplate = value; }

    /// <summary>
    /// Defines content of items per page of grid.
    /// </summary>
    [Parameter] public RenderFragment ItemsPerPageTemplate { get => paginationTemplates.ItemsPerPageTemplate; set => paginationTemplates.ItemsPerPageTemplate = value; }

    /// <summary>
    /// Defines content of total items grid for small devices.
    /// </summary>
    [Parameter] public RenderFragment<PaginationContext<TItem>> TotalItemsShortTemplate { get => paginationTemplates.TotalItemsShortTemplate; set => paginationTemplates.TotalItemsShortTemplate = value; }

    /// <summary>
    /// Defines content of total items grid.
    /// </summary>In
    [Parameter] public RenderFragment<PaginationContext<TItem>> TotalItemsTemplate { get => paginationTemplates.TotalItemsTemplate; set => paginationTemplates.TotalItemsTemplate = value; }

    /// <summary>
    /// Defines content of the page selector. The selector is only displayed under the tablets breakpoint. You will have to construct it using the provided pagination context.
    /// </summary>
    [Parameter] public RenderFragment<PaginationContext<TItem>> PageSelectorTemplate { get => paginationTemplates.PageSelectorTemplate; set => paginationTemplates.PageSelectorTemplate = value; }

    /// <summary>
    /// Defines content of the page sizes selector. You will have to construct it using the provided pagination context.
    /// </summary>
    [Parameter] public RenderFragment<PaginationContext<TItem>> PageSizesTemplate { get => paginationTemplates.PageSizesTemplate; set => paginationTemplates.PageSizesTemplate = value; }

    /// <summary>
    /// Specifies the maximum number of items for each page. Defaults to <c>10</c>.
    /// </summary>
    [Parameter] public int PageSize { get => paginationContext.PageSize; set => paginationContext.PageSize = value; }

    /// <summary>
    /// Occurs after the <see cref="PageSize"/> has changed.
    /// </summary>
    [Parameter] public EventCallback<int> PageSizeChanged { get; set; }

    /// <summary>
    /// Specifies the maximum number of visible pagination links. It has to be odd for well look. Defaults to <c>5</c>.
    /// </summary>
    [Parameter] public int MaxPaginationLinks { get => paginationContext.MaxPaginationLinks; set => paginationContext.MaxPaginationLinks = value; }

    /// <summary>
    /// Specifies the filter method to be applied when filtering data in the grid.
    /// </summary>
    [Parameter] public DataGridFilterMethod FilterMethod { get; set; }

    /// <summary>
    /// Specifies the currently selected tree row item.
    /// </summary>
    [Parameter] public TItem SelectedRow { get; set; }

    /// <summary>
    /// Specifies the currently selected rows.
    /// </summary>
    [Parameter] public List<TItem> SelectedRows { get; set; }

    /// <summary>
    /// Specifies the current selection mode.
    /// </summary>
    [Parameter] public DataGridSelectionMode SelectionMode { get; set; }

    /// <summary>
    /// Occurs after the selected row has changed.
    /// </summary>
    [Parameter] public EventCallback<TItem> SelectedRowChanged { get; set; }

    /// <summary>
    /// Occurs after multi selection has changed.
    /// </summary>
    [Parameter] public EventCallback<List<TItem>> SelectedRowsChanged { get; set; }

    /// <summary>
    /// Cancelable event called before the row is inserted.
    /// </summary>
    [Parameter] public EventCallback<CancellableRowChange<TItem, Dictionary<string, object>>> RowInserting { get; set; }

    /// <summary>
    /// Cancelable event called before the row is updated.
    /// </summary>
    [Parameter] public EventCallback<CancellableRowChange<TItem, Dictionary<string, object>>> RowUpdating { get; set; }

    /// <summary>
    /// Cancelable event called before the row is removed.
    /// </summary>
    [Parameter] public EventCallback<CancellableRowChange<TItem>> RowRemoving { get; set; }

    /// <summary>
    /// Event called after the row is inserted.
    /// </summary>
    [Parameter] public EventCallback<SavedRowItem<TItem, Dictionary<string, object>>> RowInserted { get; set; }

    /// <summary>
    /// Event called after the row is updated.
    /// </summary>
    [Parameter] public EventCallback<SavedRowItem<TItem, Dictionary<string, object>>> RowUpdated { get; set; }

    /// <summary>
    /// Event called after the row is removed.
    /// </summary>
    [Parameter] public EventCallback<TItem> RowRemoved { get; set; }

    /// <summary>
    /// Event called after the mouse leaves the row.
    /// </summary>
    [Parameter] public EventCallback<DataGridRowMouseEventArgs<TItem>> RowMouseLeave { get; set; }

    /// <summary>
    /// Event called after the mouse is over the row.
    /// </summary>
    [Parameter] public EventCallback<DataGridRowMouseEventArgs<TItem>> RowMouseOver { get; set; }

    /// <summary>
    /// Event called after the row is clicked.
    /// </summary>
    [Parameter] public EventCallback<DataGridRowMouseEventArgs<TItem>> RowClicked { get; set; }

    /// <summary>
    /// Event called after the row is double clicked.
    /// </summary>
    [Parameter] public EventCallback<DataGridRowMouseEventArgs<TItem>> RowDoubleClicked { get; set; }

    /// <summary>
    /// Event called after the row has requested a context menu.
    /// </summary>
    [Parameter] public EventCallback<DataGridRowMouseEventArgs<TItem>> RowContextMenu { get; set; }

    /// <summary>
    /// Used to prevent the default action for an <see cref="RowContextMenu"/> event.
    /// </summary>
    [Parameter] public bool RowContextMenuPreventDefault { get; set; }

    /// <summary>
    /// Event handler used to load data manually based on the current page and filter data settings.
    /// </summary>
    [Parameter] public EventCallback<DataGridReadDataEventArgs<TItem>> ReadData { get; set; }

    /// <summary>
    /// Occurs after the sort direction of a single column has changed.
    /// </summary>
    [Parameter] public EventCallback<DataGridSortChangedEventArgs> SortChanged { get; set; }

    /// <summary>
    /// Occurs after grouped columns have changed.
    /// </summary>
    [Parameter] public EventCallback<DataGridGroupingChangedEventArgs<TItem>> GroupingChanged { get; set; }

    /// <summary>
    /// Specifies the grid editing modes.
    /// </summary>
    [Parameter] public DataGridEditMode EditMode { get; set; } = DataGridEditMode.Form;

    /// <summary>
    /// Specifies the grid command mode.
    /// </summary>
    [Parameter] public DataGridCommandMode CommandMode { get; set; }

    /// <summary>
    /// A trigger function used to handle the visibility of detail row.
    /// </summary>
    [Parameter] public Func<DetailRowTriggerEventArgs<TItem>, bool> DetailRowTrigger { get; set; }

    /// <summary>
    /// Handles the selection of the DataGrid row.
    /// If not set it will default to always true.
    /// </summary>
    [Parameter] public Func<RowSelectableEventArgs<TItem>, bool> RowSelectable { get; set; }

    /// <summary>
    /// Handles the selection of the cursor for a hovered row.
    /// If not set, <see cref="Cursor.Default"/> will be used.
    /// </summary>
    [Parameter] public Func<TItem, Cursor> RowHoverCursor { get; set; }

    /// <summary>
    /// Template for displaying detail or nested row.
    /// </summary>
    [Parameter] public RenderFragment<DetailRowContext<TItem>> DetailRowTemplate { get; set; }

    /// <summary>
    /// A trigger function used to determine whether a row can be expanded in self-reference mode.
    /// </summary>
    [Parameter] public Func<DataGridExpandRowTriggerEventArgs<TItem>, bool> ExpandRowTrigger { get; set; }

    /// <summary>
    /// Event handler used to load children for a self-reference row.
    /// </summary>
    [Parameter] public EventCallback<DataGridReadChildDataEventArgs<TItem>> ReadChildData { get; set; }

    /// <summary>
    /// Event called after a self-reference row is expanded.
    /// </summary>
    [Parameter] public EventCallback<DataGridExpandRowEventArgs<TItem>> RowExpanded { get; set; }

    /// <summary>
    /// Event called after a self-reference row is collapsed.
    /// </summary>
    [Parameter] public EventCallback<DataGridExpandRowEventArgs<TItem>> RowCollapsed { get; set; }

    /// <summary>
    /// Specifies the currently expanded self-reference rows.
    /// </summary>
    [Parameter] public IList<TItem> ExpandedRows { get; set; }

    /// <summary>
    /// Occurs after <see cref="ExpandedRows"/> has changed.
    /// </summary>
    [Parameter] public EventCallback<IList<TItem>> ExpandedRowsChanged { get; set; }

    /// <summary>
    /// Specifies row expand mode.
    /// </summary>
    [Parameter] public DataGridExpandMode ExpandMode { get; set; } = DataGridExpandMode.Multiple;

    /// <summary>
    /// Specifies how a row expansion can be triggered.
    /// </summary>
    [Parameter] public DataGridExpandTrigger ExpandTrigger { get; set; } = DataGridExpandTrigger.ToggleClick;

    /// <summary>
    /// Specifies row expand related behavior options.
    /// </summary>
    [Parameter] public DataGridExpandOptions ExpandOptions { get; set; }

    /// <summary>
    /// Function, that is called, when a new item is created for inserting new entry.
    /// </summary>
    [Parameter] public Action<TItem> NewItemDefaultSetter { get; set; }

    /// <summary>
    /// Function that, if set, is called to create new instance of an item. If left null a default constructor will be used.
    /// </summary>
    [Parameter] public Func<TItem> NewItemCreator { get; set; }

    /// <summary>
    /// Function that, if set, is called to create a validation instance of an item that it's used as a separate instance for Datagrid's internal processing of validation. If left null, Datagrid will try to use it's own implementation to instantiate.
    /// </summary>
    [Parameter] public Func<TItem> ValidationItemCreator { get; set; }

    /// <summary>
    /// Function that, if set, is called to create a instance of the selected item to edit. If left null the selected item will be used.
    /// </summary>
    [Parameter] public Func<TItem, TItem> EditItemCreator { get; set; }

    /// <summary>
    /// Function that, if set, is called to clone an instance of the saving item. If left null the built-in DeepClone method will be used.
    /// </summary>
    [Parameter] public Func<TItem, TItem> CloneItemCreator { get; set; }

    /// <summary>
    /// Adds stripes to the table.
    /// </summary>
    [Parameter] public bool Striped { get; set; }

    /// <summary>
    /// Adds borders to all the cells.
    /// </summary>
    [Parameter] public bool Bordered { get; set; }

    /// <summary>
    /// Makes the table without any borders.
    /// </summary>
    [Parameter] public bool Borderless { get; set; }

    /// <summary>
    /// Adds a hover effect when mousing over rows.
    /// </summary>
    [Parameter] public bool Hoverable { get; set; }

    /// <summary>
    /// Makes the table more compact by cutting cell padding in half.
    /// </summary>
    [Parameter] public bool Narrow { get; set; }

    /// <summary>
    /// Makes table responsive by adding the horizontal scroll bar.
    /// </summary>
    /// <remarks>
    /// In some cases <see cref="Dropdown"/> component placed inside of a table marked with <see cref="Responsive"/>
    /// flag might not show dropdown menu properly. To make it work you might need to add some
    /// <see href="https://stackoverflow.com/questions/49346755/bootstrap-4-drop-down-menu-in-table">additional CSS rules</see>.
    /// </remarks>
    [Parameter] public bool Responsive { get; set; }

    /// <summary>
    /// Custom css classname.
    /// </summary>
    [Parameter]
    public string Class
    {
        get => classValue;
        set
        {
            if ( classValue.IsEqual( value ) )
                return;

            classValue = value;

            DirtyClasses();
        }
    }

    /// <summary>
    /// Custom html style.
    /// </summary>
    [Parameter]
    public string Style
    {
        get => styleValue;
        set
        {
            if ( styleValue.IsEqual( value ) )
                return;

            styleValue = value;

            DirtyStyles();
        }
    }

    /// <summary>
    /// Supplies additional CSS classes for DataGrid elements.
    /// </summary>
    [Parameter]
    public DataGridClasses Classes
    {
        get => classesValue;
        set
        {
            if ( classesValue.IsEqual( value ) )
                return;

            classesValue = value;

            DirtyClasses();
        }
    }

    /// <summary>
    /// Supplies additional CSS styles for DataGrid elements.
    /// </summary>
    [Parameter]
    public DataGridStyles Styles
    {
        get => stylesValue;
        set
        {
            if ( stylesValue.IsEqual( value ) )
                return;

            stylesValue = value;

            DirtyStyles();
        }
    }

    /// <summary>
    /// Specifies the element margin spacing.
    /// </summary>
    [Parameter] public IFluentSpacing Margin { get; set; }

    /// <summary>
    /// Specifies the element padding spacing.
    /// </summary>
    [Parameter] public IFluentSpacing Padding { get; set; }

    /// <summary>
    /// Custom handler for each row in the datagrid.
    /// Applied to the <c>tr</c> element, so provider table CSS may still override text or background styles on the row cells.
    /// </summary>
    [Parameter] public Action<TItem, DataGridRowStyling> RowStyling { get; set; }

    /// <summary>
    /// Custom handler for currently selected row.
    /// Applied to the <c>tr</c> element, so provider table CSS may still override text or background styles on the row cells.
    /// </summary>
    [Parameter] public Action<TItem, DataGridRowStyling> SelectedRowStyling { get; set; }

    /// <summary>
    /// Custom handler for the row that has batch edit changes.
    /// </summary>
    [Parameter] public Action<DataGridBatchEditItem<TItem>, DataGridRowStyling> RowBatchEditStyling { get; set; }

    /// <summary>
    /// Handler for custom filtering on datagrid item.
    /// </summary>
    [Parameter] public DataGridCustomFilter<TItem> CustomFilter { get; set; }

    /// <summary>
    /// Custom styles for header row.
    /// </summary>
    [Parameter] public DataGridRowStyling HeaderRowStyling { get; set; }

    /// <summary>
    /// Custom styles for filter row.
    /// </summary>
    [Parameter] public DataGridRowStyling FilterRowStyling { get; set; }

    /// <summary>
    /// Custom styles for aggregate row.
    /// </summary>
    [Parameter] public DataGridRowStyling AggregateRowStyling { get; set; }

    /// <summary>
    /// Template for holding the datagrid columns.
    /// </summary>
    [Parameter] public RenderFragment DataGridColumns { get; set; }

    /// <summary>
    /// Template for holding the datagrid aggregate columns.
    /// </summary>
    [Parameter] public RenderFragment DataGridAggregates { get; set; }

    /// <summary>
    /// If true, DataGrid will use validation when editing the fields.
    /// </summary>
    [Parameter] public bool UseValidation { get; set; }

    /// <summary>
    /// If true, shows feedbacks for all validations.
    /// </summary>
    [Parameter] public bool ShowValidationFeedback { get; set; } = false;

    /// <summary>
    /// If true, shows summary for all validations.
    /// </summary>
    [Parameter] public bool ShowValidationsSummary { get; set; } = true;

    /// <summary>
    /// Label for validations summary.
    /// </summary>
    [Parameter] public string ValidationsSummaryLabel { get; set; }

    /// <summary>
    /// List of custom error messages for the validations summary.
    /// </summary>
    [Parameter] public string[] ValidationsSummaryErrors { get; set; }

    /// <summary>
    /// Specifies the default handler type that will be used by the validation, unless it is overriden by <see cref="Validation.HandlerType"/> property.
    /// </summary>
    [Parameter] public Type ValidationsHandlerType { get; set; }

    /// <summary>
    /// Custom localizer handlers to override default <see cref="DataGrid{TItem}"/> localization.
    /// </summary>
    [Parameter] public DataGridLocalizers Localizers { get; set; }

    /// <summary>
    /// Specifies the content to be rendered inside this <see cref="DataGrid{TItem}"/>.
    /// </summary>
    [Parameter] public RenderFragment ChildContent { get; set; }

    /// <summary>
    /// Makes Datagrid have a fixed header and enabling a scrollbar in the Datagrid body.
    /// </summary>
    [Parameter] public bool FixedHeader { get; set; }

    /// <summary>
    /// Makes Datagrid have a fixed set of columns. This will make it so that the table columns could be fixed to the side of the table.
    /// </summary>
    [Parameter] public bool FixedColumns { get; set; }

    /// <summary>
    /// Determines whether the <see cref="FixedColumns"/> feature automatically resynchronizes the columns positions when they are added or removed.
    /// </summary>
    /// <remarks>
    /// Enabling this feature may impact performance due to constant recalculations of fixed column positions.
    /// </remarks>
    [Parameter] public bool FixedColumnsPositionSync { get; set; }

    /// <summary>
    /// Sets the Datagrid height when <see cref="FixedHeader"/> feature is enabled (defaults to 500px).
    /// </summary>
    [Parameter] public string FixedHeaderDataGridHeight { get; set; } = "500px";

    /// <summary>
    /// Sets the Datagrid max height when <see cref="FixedHeader"/> feature is enabled (defaults to 500px).
    /// </summary>
    [Parameter] public string FixedHeaderDataGridMaxHeight { get; set; } = "500px";

    /// <summary>
    /// Sets the Datagrid's table header <see cref="ThemeContrast"/>.
    /// </summary>
    [Parameter] public ThemeContrast HeaderThemeContrast { get; set; }

    /// <summary>
    /// If true, the edit form will have the Save button as <c>type="submit"</c>, and it will react to Enter keys being pressed.
    /// </summary>
    [Parameter] public bool SubmitFormOnEnter { get; set; } = true;

    /// <summary>
    /// Controls whether DetailRow will start visible if <see cref="DetailRowTemplate"/> is set. <see cref="DetailRowTrigger"/> will be evaluated if set.
    /// </summary>
    [Parameter] public bool DetailRowStartsVisible { get; set; } = true;

    /// <summary>
    /// Determines whether default sort icon should display.
    /// </summary>
    [Parameter] public bool ShowDefaultSortIcon { get; set; }

    /// <summary>
    /// Captures all the custom attribute that are not part of Blazorise component.
    /// </summary>
    [Parameter( CaptureUnmatchedValues = true )]
    public Dictionary<string, object> Attributes { get; set; }

    /// <summary>
    /// Gets a zero-based index of the currently selected row if found; otherwise it'll return -1. Considers the current pagination.
    /// </summary>
    public int SelectedRowIndex
    {
        get
        {
            var selectedRowDataIdx = Data.Index( x => x.IsEqual( SelectedRow ) );

            return Virtualize
                ? selectedRowDataIdx
                : ( selectedRowDataIdx == -1 )
                    ? -1
                    : selectedRowDataIdx + ( Page - 1 ) * PageSize;
        }
    }

    /// <summary>
    /// Template for mouse hover overlay display formatting.
    /// </summary>
    [Parameter] public RenderFragment<RowOverlayContext<TItem>> RowOverlayTemplate { get; set; }

    /// <summary>
    /// Specifies the position of the row overlay.
    /// </summary>
    [Parameter] public DataGridRowOverlayPosition RowOverlayPosition { get; set; } = DataGridRowOverlayPosition.End;

    /// <summary>
    /// Specifies the background of the row overlay.
    /// </summary>
    [Parameter] public Background RowOverlayBackground { get; set; } = Background.Light;

    /// <summary>
    /// Determines whether user can see defined header group captions.
    /// </summary>
    [Parameter] public bool ShowHeaderGroupCaptions { get; set; }

    /// <summary>
    /// Template for header group caption.
    /// <para>Suggested usage: rendering content conditionally according to the defined <see cref="HeaderGroupContext.HeaderGroupCaption"/></para>
    /// </summary>
    [Parameter] public RenderFragment<HeaderGroupContext> HeaderGroupCaptionTemplate { get; set; }

    /// <summary>
    /// Template for the filter column. When filter mode is set to DataGridFilterMode.Menu, this template will be used to render the filter content.
    /// </summary>
    [Parameter] public RenderFragment<FilterColumnContext<TItem>> FilterMenuTemplate { get; set; }

    /// <summary>
    /// Whether the DataGrid will be in batch edit mode. This will make it so every change will only be saved when <see cref="Save"/> is called.
    /// </summary>
    [Parameter] public bool BatchEdit { get; set; }

    /// <summary>
    /// Cancelable event before batch edit is saved.
    /// </summary>
    [Parameter] public EventCallback<DataGridBatchSavingEventArgs<TItem>> BatchSaving { get; set; }

    /// <summary>
    /// Event called after the batch edit is saved.
    /// </summary>
    [Parameter] public EventCallback<DataGridBatchSavedEventArgs<TItem>> BatchSaved { get; set; }

    /// <summary>
    /// Event called after a batch change is made.
    /// </summary>
    [Parameter] public EventCallback<DataGridBatchChangeEventArgs<TItem>> BatchChange { get; set; }

    /// <summary>
    /// Custom handler for the cell styling.
    /// Prefer this when provider-specific table CSS overrides row-level styling.
    /// </summary>
    [Parameter] public Action<TItem, DataGridColumn<TItem>, DataGridCellStyling> CellStyling { get; set; }

    /// <summary>
    /// Custom handler for the selected cell styling.
    /// Prefer this when provider-specific table CSS overrides selected row styling.
    /// </summary>
    [Parameter] public Action<TItem, DataGridColumn<TItem>, DataGridCellStyling> SelectedCellStyling { get; set; }

    /// <summary>
    /// Custom handler for the cell styling when the cell has batch edit changes.
    /// </summary>
    [Parameter] public Action<DataGridBatchEditItem<TItem>, DataGridColumn<TItem>, DataGridCellStyling> BatchEditCellStyling { get; set; }

    /// <summary>
    /// Determines whether the column chooser is visible.
    /// </summary>
    [Parameter] public bool ShowColumnChooser { get; set; }

    /// <summary>
    /// Event called after a column display change is made.
    /// </summary>
    [Parameter] public EventCallback<ColumnDisplayChangedEventArgs<TItem>> ColumnDisplayingChanged { get; set; }

    /// <summary>
    /// Event called after a column display order change is made.
    /// </summary>
    [Parameter] public EventCallback<ColumnDisplayOrderChangedEventArgs<TItem>> ColumnDisplayOrderChanged { get; set; }

    /// <summary>
    /// Determines whether the DataGrid should automatically generate columns.
    /// <para>Columns will only be automatically generated if no columns have been provided.</para>
    /// <para>Defaults to true.</para>
    /// </summary>
    [Parameter] public bool AutoGenerateColumns { get; set; } = true;

    /// <summary>
    /// Specifies DataGridEditMode options, allowing to customize how the edit mode will work.
    /// </summary>
    [Parameter] public DataGridEditModeOptions EditModeOptions { get; set; }

    /// <summary>
    /// Specifies the DataGrid navigation mode, allowing to control the navigation via keyboard.
    /// </summary>
    [Parameter] public DataGridNavigationMode NavigationMode { get; set; }

    /// <summary>
    /// Specifies the Table's responsive mode.
    /// </summary>
    [Parameter] public TableResponsiveMode ResponsiveMode { get; set; }

    /// <summary>
    /// Specifies the currently selected cell in the data grid.
    /// </summary>
    /// <remarks>
    /// This property is only applicable when <see cref="NavigationMode"/> is set to <see cref="DataGridNavigationMode.Cell"/>.
    /// </remarks>
    [Parameter] public DataGridCellInfo<TItem> SelectedCell { get; set; }

    /// <summary>
    /// Occurs after the selected cell has changed in the data grid.
    /// </summary>
    /// <remarks>
    /// This event is triggered when <see cref="NavigationMode"/> is set to <see cref="DataGridNavigationMode.Cell"/>, indicating that cell-level navigation is enabled.
    /// Make sure to handle this event if you need to respond to cell selection changes.
    /// </remarks>
    [Parameter] public EventCallback<DataGridCellInfo<TItem>> SelectedCellChanged { get; set; }

    /// <summary>
    /// Specifies the caption of the table, usually used to describe the table content.
    /// </summary>
    [Parameter] public string Caption { get; set; }

    /// <summary>
    /// Specifies the placement of the <see cref="Caption"/> element.
    /// </summary>
    [Parameter] public TableCaptionSide CaptionSide { get; set; }

    #endregion
}