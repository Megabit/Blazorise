#region Using directives
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
#endregion

namespace Blazorise.PivotGrid.Components;

/// <summary>
/// Internal PivotGrid aggregate cell.
/// </summary>
/// <typeparam name="TItem">Item type.</typeparam>
public partial class _PivotGridCell<
    [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicProperties
        | DynamicallyAccessedMemberTypes.PublicFields )] TItem>
{
    private PivotGridCellContext<TItem> CellContext
        => new(
            Cell.DataColumn.Aggregate,
            Cell.Value,
            Cell.FormattedValue,
            Row.Values,
            Cell.DataColumn.Column.Values,
            Cell.Items,
            Cell.IsRowTotal,
            Cell.IsColumnTotal,
            Cell.IsGrandTotal );

    private TextWeight CellTextWeight
        => Cell.IsRowTotal || Cell.IsColumnTotal ? TextWeight.Bold : TextWeight.Default;

    private Background CellBackground
        => Background.Default;

    private PivotGridCellStyling GetCellStyling()
    {
        var styling = new PivotGridCellStyling
        {
            Background = CellBackground,
            TextWeight = CellTextWeight,
        };

        PivotGrid.CellStyling?.Invoke( CellContext, styling );

        return styling;
    }

    private Task OnClicked( MouseEventArgs eventArgs )
        => PivotGrid.NotifyCellClicked( Cell, Row );

    /// <summary>
    /// Parent PivotGrid component.
    /// </summary>
    [CascadingParameter] public PivotGrid<TItem> PivotGrid { get; set; }

    /// <summary>
    /// Row associated with the cell.
    /// </summary>
    [Parameter] public PivotGridAxisItem<TItem> Row { get; set; }

    /// <summary>
    /// Cell to render.
    /// </summary>
    [Parameter] public PivotGridCell<TItem> Cell { get; set; }
}