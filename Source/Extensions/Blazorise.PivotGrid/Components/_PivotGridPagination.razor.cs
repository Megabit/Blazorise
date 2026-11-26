#region Using directives
using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Blazorise.Localization;
using Microsoft.AspNetCore.Components;
#endregion

namespace Blazorise.PivotGrid.Components;

/// <summary>
/// Internal PivotGrid pagination renderer.
/// </summary>
/// <typeparam name="TItem">Item type.</typeparam>
public partial class _PivotGridPagination<
    [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicProperties
        | DynamicallyAccessedMemberTypes.PublicFields )] TItem> : IDisposable
{
    #region Methods

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        LocalizerService.LocalizationChanged += OnLocalizationChanged;

        base.OnInitialized();
    }

    void IDisposable.Dispose()
    {
        LocalizerService.LocalizationChanged -= OnLocalizationChanged;
    }

    private async void OnLocalizationChanged( object sender, EventArgs eventArgs )
    {
        await InvokeAsync( StateHasChanged );
    }

    private Task SelectPage( string page )
        => PivotGrid.SelectPage( page );

    private Task SetPageSize( int pageSize )
        => PivotGrid.SetPageSize( pageSize );

    #endregion

    #region Properties

    private string PaginationStateKey
        => $"{CurrentPage}:{LastPage}:{PageSize}:{TotalRows}";

    /// <summary>
    /// Parent PivotGrid component.
    /// </summary>
    [CascadingParameter] public PivotGrid<TItem> PivotGrid { get; set; }

    /// <summary>
    /// Currently selected page.
    /// </summary>
    [Parameter] public int CurrentPage { get; set; }

    /// <summary>
    /// Last available page.
    /// </summary>
    [Parameter] public int LastPage { get; set; }

    /// <summary>
    /// Currently selected page size.
    /// </summary>
    [Parameter] public int PageSize { get; set; }

    /// <summary>
    /// Total number of pivot rows, or top-level groups when group paging is enabled.
    /// </summary>
    [Parameter] public int TotalRows { get; set; }

    /// <summary>
    /// Controls whether page size selector is visible.
    /// </summary>
    [Parameter] public bool ShowPageSizes { get; set; }

    /// <summary>
    /// Gets text localizer service.
    /// </summary>
    [Inject] protected ITextLocalizerService LocalizerService { get; set; }

    #endregion
}