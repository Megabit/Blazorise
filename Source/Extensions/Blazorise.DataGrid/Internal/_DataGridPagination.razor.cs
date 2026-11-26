#region Using directives
using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Blazorise.Localization;
using Microsoft.AspNetCore.Components;
#endregion

namespace Blazorise.DataGrid.Internal;

/// <summary>
/// Coordinates pager controls, grid commands, and pagination templates.
/// </summary>
partial class _DataGridPagination<
    [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicProperties
        | DynamicallyAccessedMemberTypes.PublicFields
        | DynamicallyAccessedMemberTypes.PublicMethods
        | DynamicallyAccessedMemberTypes.PublicParameterlessConstructor
        | DynamicallyAccessedMemberTypes.NonPublicConstructors )] TItem> : BaseComponent, IDisposable
{
    #region Methods

    private bool ShowButtonRow
        => ButtonRowTemplate is not null && ParentDataGrid.IsButtonRowVisible;

    private bool ShowColumnChooser
        => ParentDataGrid.ShowColumnChooser;

    private bool ShowPager
        => ParentDataGrid.ShowPager;

    private PagerElementPosition GetButtonRowPosition()
        => ParentDataGrid.PagerOptions?.ButtonRowPosition ?? PagerElementPosition.Default;

    private PagerElementPosition GetColumnChooserPosition()
        => ParentDataGrid.PagerOptions?.ColumnChooserPosition ?? PagerElementPosition.Default;

    private PagerElementPosition GetPaginationPosition()
        => ParentDataGrid.PagerOptions?.PaginationPosition ?? PagerElementPosition.Default;

    private PagerElementPosition GetTotalItemsPosition()
        => ParentDataGrid.PagerOptions?.TotalItemsPosition ?? PagerElementPosition.Default;

    private Size GetSize()
        => ParentDataGrid.PagerOptions?.ButtonSize ?? ParentDataGrid.Theme?.PaginationOptions?.Size ?? Size.Default;

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        LocalizerService.LocalizationChanged += OnLocalizationChanged;

        base.OnInitialized();
    }

    /// <inheritdoc/>
    protected override void Dispose( bool disposing )
    {
        if ( disposing )
        {
            LocalizerService.LocalizationChanged -= OnLocalizationChanged;
        }

        base.Dispose( disposing );
    }

    private async Task ColumnDisplayingChanged( DataGridColumn<TItem> dataGridColumn, bool displaying )
    {
        await dataGridColumn.SetDisplaying( displaying );
    }

    private async void OnLocalizationChanged( object sender, EventArgs e )
    {
        await InvokeAsync( StateHasChanged );
    }

    /// <summary>
    /// Starts creation of a new row.
    /// </summary>
    protected EventCallback NewClick
        => EventCallback.Factory.Create( this, ParentDataGrid.New );

    /// <summary>
    /// Opens the selected row for editing.
    /// </summary>
    protected EventCallback EditClick
        => EventCallback.Factory.Create( this, () => ParentDataGrid.Edit( SelectedRow ) );

    /// <summary>
    /// Requests deletion of the selected row.
    /// </summary>
    protected EventCallback DeleteClick
        => EventCallback.Factory.Create( this, () => ParentDataGrid.Delete( SelectedRow ) );

    /// <summary>
    /// Removes every active grid filter.
    /// </summary>
    protected EventCallback ClearFilterClick
        => EventCallback.Factory.Create( this, ParentDataGrid.ClearFilter );

    /// <summary>
    /// Commits the pending batch edits.
    /// </summary>
    protected EventCallback SaveBatchClick
         => EventCallback.Factory.Create( this, ParentDataGrid.SaveBatch );

    /// <summary>
    /// Discards the pending batch edits.
    /// </summary>
    protected EventCallback CancelBatchClick
        => EventCallback.Factory.Create( this, ParentDataGrid.Cancel );

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets content of button row of pager.
    /// </summary>
    public RenderFragment<ButtonRowContext<TItem>> ButtonRowTemplate
        => ParentDataGrid?.ButtonRowTemplate;

    /// <summary>
    /// Gets or sets content of column chooser of pager.
    /// </summary>
    public RenderFragment<ColumnChooserContext<TItem>> ColumnChooserTemplate
        => ParentDataGrid?.ColumnChooserTemplate;

    /// <summary>
    /// Gets the margin for the column chooser.
    /// </summary>
    IFluentSpacing ColumnChooserMargin => GetColumnChooserPosition() switch
    {
        PagerElementPosition.End => Blazorise.Margin.Is2.FromStart.IsAuto.OnY,
        _ => Blazorise.Margin.Is2.FromEnd
    };

    /// <summary>
    /// Signals when pager translations have changed.
    /// </summary>
    [Inject] protected ITextLocalizerService LocalizerService { get; set; }

    /// <summary>
    /// Supplies translated pager and command labels.
    /// </summary>
    [Inject] protected ITextLocalizer<DataGrid<TItem>> Localizer { get; set; }

    /// <summary>
    /// Specifies the pagination context.
    /// </summary>
    [Parameter] public PaginationContext<TItem> PaginationContext { get; set; }

    /// <summary>
    /// Specifies the pagination templates.
    /// </summary>
    [Parameter]
    public PaginationTemplates<TItem> PaginationTemplates
    {
        get
        {
            return new()
            {
                PageButtonTemplate = PageButtonTemplate,
                FirstPageButtonTemplate = FirstPageButtonTemplate,
                LastPageButtonTemplate = LastPageButtonTemplate,
                PreviousPageButtonTemplate = PreviousPageButtonTemplate,
                NextPageButtonTemplate = NextPageButtonTemplate,
                ItemsPerPageTemplate = ItemsPerPageTemplate,
                TotalItemsShortTemplate = TotalItemsShortTemplate,
                TotalItemsTemplate = TotalItemsTemplate,
                PageSelectorTemplate = PageSelectorTemplate,
                PageSizesTemplate = PageSizesTemplate
            };
        }
        set
        {
            PageButtonTemplate = value.PageButtonTemplate;
            FirstPageButtonTemplate = value.FirstPageButtonTemplate;
            LastPageButtonTemplate = value.LastPageButtonTemplate;
            PreviousPageButtonTemplate = value.PreviousPageButtonTemplate;
            NextPageButtonTemplate = value.NextPageButtonTemplate;
            ItemsPerPageTemplate = value.ItemsPerPageTemplate;
            TotalItemsShortTemplate = value.TotalItemsShortTemplate;
            TotalItemsTemplate = value.TotalItemsTemplate;
            PageSelectorTemplate = value.PageSelectorTemplate;
            PageSizesTemplate = value.PageSizesTemplate;
        }
    }

    /// <summary>
    /// Specifies the currently selected tree row item.
    /// </summary>
    [Parameter] public TItem SelectedRow { get; set; }

    /// <summary>
    /// Defines content of page buttons of pager.
    /// </summary>
    [Parameter] public RenderFragment<PageButtonContext> PageButtonTemplate { get; set; }

    /// <summary>
    /// Defines content of first button of pager.
    /// </summary>
    [Parameter] public RenderFragment FirstPageButtonTemplate { get; set; }

    /// <summary>
    /// Defines content of last button of pager.
    /// </summary>
    [Parameter] public RenderFragment LastPageButtonTemplate { get; set; }

    /// <summary>
    /// Defines content of previous button of pager.
    /// </summary>
    [Parameter] public RenderFragment PreviousPageButtonTemplate { get; set; }

    /// <summary>
    /// Defines content of next button of pager.
    /// </summary>
    [Parameter] public RenderFragment NextPageButtonTemplate { get; set; }

    /// <summary>
    /// Defines content of items per page of grid.
    /// </summary>
    [Parameter] public RenderFragment ItemsPerPageTemplate { get; set; }

    /// <summary>
    /// Defines content of the page selector. The selector is only displayed under the tablets breakpoint. You will have to construct it using the provided pagination context.
    /// </summary>
    [Parameter] public RenderFragment<PaginationContext<TItem>> PageSelectorTemplate { get; set; }

    /// <summary>
    /// Defines content of the page sizes selector. You will have to construct it using the provided pagination context.
    /// </summary>
    [Parameter] public RenderFragment<PaginationContext<TItem>> PageSizesTemplate { get; set; }

    /// <summary>
    /// Defines content of total items grid for small devices.
    /// </summary>
    [Parameter] public RenderFragment<PaginationContext<TItem>> TotalItemsShortTemplate { get; set; }

    /// <summary>
    /// Defines content of total items grid.
    /// </summary>
    [Parameter] public RenderFragment<PaginationContext<TItem>> TotalItemsTemplate { get; set; }

    /// <summary>
    /// Receives the page identifier selected by the user.
    /// </summary>
    [Parameter] public EventCallback<string> OnPaginationItemClick { get; set; }

    /// <summary>
    /// Specifies the parent <see cref="DataGrid{TItem}"/> of the this component.
    /// </summary>
    [CascadingParameter] public DataGrid<TItem> ParentDataGrid { get; set; }

    #endregion
}