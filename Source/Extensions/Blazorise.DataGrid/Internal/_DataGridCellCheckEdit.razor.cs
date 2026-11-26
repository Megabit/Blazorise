#region Using directives
using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Blazorise.Modules;
using Microsoft.AspNetCore.Components;
#endregion

namespace Blazorise.DataGrid.Internal;

/// <summary>
/// Internal component for editing the row item cell value.
/// </summary>
/// <typeparam name="TItem"></typeparam>
public partial class _DataGridCellCheckEdit<
    [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicProperties
        | DynamicallyAccessedMemberTypes.PublicFields
        | DynamicallyAccessedMemberTypes.PublicMethods
        | DynamicallyAccessedMemberTypes.PublicParameterlessConstructor
        | DynamicallyAccessedMemberTypes.NonPublicConstructors )] TItem> : ComponentBase
{
    /// <summary>
    /// Element Id identifying content in the data grid cell check edit.
    /// </summary>
    protected string elementId;

    /// <summary>
    /// Value data type.
    /// </summary>
    private Type valueType;

    /// <inheritdoc/>
    protected override void OnInitialized()
    {
        valueType = Column.GetValueType( default );
        elementId = IdGenerator.Generate;
        base.OnInitialized();
    }

    /// <summary>
    /// Handles cell value changed.
    /// </summary>
    public Task OnCellValueChanged<TValue>( TValue value )
        => CellValueChanged.InvokeAsync( value );

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync( bool firstRender )
    {
        if ( ParentDataGrid.IsCellEdit && Column.CellEditing )
        {
            var shouldRestoreFocus = ParentDataGrid.ConsumePendingCellEditFocusRestore();

            if ( firstRender || shouldRestoreFocus )
            {
                await Task.Yield();
                await Focus();
            }
        }
        await base.OnAfterRenderAsync( firstRender );
    }

    /// <summary>
    /// Moves keyboard focus to the cell editor.
    /// </summary>
    public async Task Focus()
    {
        await JSUtilitiesModule.Focus( default, elementId, true );
    }


    /// <summary>
    /// Parent Data Grid identifying content in the data grid cell check edit.
    /// </summary>
    [CascadingParameter] public DataGrid<TItem> ParentDataGrid { get; set; }

    /// <summary>
    /// Creates the DOM identifier used by the check editor.
    /// </summary>
    [Inject] public IIdGenerator IdGenerator { get; set; }
    /// <summary>
    /// Specifies the <see cref="IJSUtilitiesModule"/> instance.
    /// </summary>
    [Inject] public IJSUtilitiesModule JSUtilitiesModule { get; set; }

    /// <summary>
    /// Column that this cell belongs to.
    /// </summary>
    [Parameter] public DataGridCheckColumn<TItem> Column { get; set; }

    /// <summary>
    /// Currently editing cell value.
    /// </summary>
    [Parameter] public object CellValue { get; set; }

    /// <summary>
    /// Raises when cell value changes.
    /// </summary>
    [Parameter] public EventCallback<object> CellValueChanged { get; set; }
}