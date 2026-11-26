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
public partial class _DataGridCellNumericEdit<
    [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicProperties
        | DynamicallyAccessedMemberTypes.PublicFields
        | DynamicallyAccessedMemberTypes.PublicMethods
        | DynamicallyAccessedMemberTypes.PublicParameterlessConstructor
        | DynamicallyAccessedMemberTypes.NonPublicConstructors )] TItem> : ComponentBase
{
    #region Members

    /// <summary>
    /// Element Id identifying content in the data grid cell numeric edit.
    /// </summary>
    protected string elementId;

    /// <summary>
    /// Value data type.
    /// </summary>
    private Type valueType;

    #endregion

    #region Methods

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
                var cellValue = ParentDataGrid.ReadCellEditValue( Column.Field )?.ToString();
                var columnValue = Column.GetValue( ParentDataGrid.editItem )?.ToString();
                var valueHasChanged = cellValue != columnValue;

                await Task.Yield();

                if ( shouldRestoreFocus )
                {
                    await Focus();
                }
                else if ( !Column.NativeInputMode && ( valueHasChanged || ParentDataGrid.IsCellEditSelectTextOnEdit ) )
                {
                    await ParentDataGrid.FocusNumericCellEditor( elementId, !valueHasChanged );
                }
                else if ( ParentDataGrid.IsCellEditSelectTextOnEdit && !valueHasChanged )
                {
                    await Select();
                }
                else
                {
                    await Focus();
                }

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
    /// Selects the cell editor contents.
    /// </summary>
    public async Task Select()
    {
        await JSUtilitiesModule.Select( default, elementId, true );
    }

    #endregion

    #region Properties

    private RenderFragment NumericPickerFragment => builder =>
    {
        var underlyingType = Nullable.GetUnderlyingType( valueType ) ?? valueType;
        var nullableType = typeof( Nullable<> ).MakeGenericType( underlyingType );
        var type = typeof( NumericPicker<> ).MakeGenericType( nullableType ); //"type" will always be nullable

        var cellValue = CellValue;

        builder.OpenComponent( 0, type );
        builder.AddAttribute( 1, nameof( NumericPicker<object>.Value ), cellValue );

        object valueChanged = underlyingType switch
        {
            not null when underlyingType == typeof( decimal ) => EventCallback.Factory.Create<decimal?>( this, OnCellValueChanged ),
            not null when underlyingType == typeof( double ) => EventCallback.Factory.Create<double?>( this, OnCellValueChanged ),
            not null when underlyingType == typeof( float ) => EventCallback.Factory.Create<float?>( this, OnCellValueChanged ),
            not null when underlyingType == typeof( int ) => EventCallback.Factory.Create<int?>( this, OnCellValueChanged ),
            not null when underlyingType == typeof( long ) => EventCallback.Factory.Create<long?>( this, OnCellValueChanged ),
            _ => throw new InvalidOperationException( $"Unsupported type {valueType}" )
        };

        builder.AddAttribute( 2, nameof( NumericPicker<object>.ValueChanged ), valueChanged );
        builder.AddAttribute( 3, nameof( BaseInputComponent<object>.ReadOnly ), Column.Readonly );
        builder.AddAttribute( 4, nameof( NumericPicker<object>.Step ), Column.Step );
        builder.AddAttribute( 5, nameof( NumericPicker<object>.Decimals ), Column.Decimals );
        builder.AddAttribute( 6, nameof( NumericPicker<object>.DecimalSeparator ), Column.DecimalSeparator );
        builder.AddAttribute( 6, nameof( NumericPicker<object>.GroupSeparator ), Column.GroupSeparator );
        builder.AddAttribute( 7, nameof( NumericPicker<object>.Culture ), Column.Culture );
        builder.AddAttribute( 8, nameof( NumericPicker<object>.ShowStepButtons ), Column.ShowStepButtons );
        builder.AddAttribute( 9, nameof( NumericPicker<object>.EnableStep ), Column.EnableStep );
        builder.AddAttribute( 10, nameof( NumericPicker<object>.ElementId ), elementId );
        builder.CloseComponent();
    };

    private RenderFragment NumericInputFragment => builder =>
    {
        var underlyingType = Nullable.GetUnderlyingType( valueType ) ?? valueType;
        var nullableType = typeof( Nullable<> ).MakeGenericType( underlyingType );
        var type = typeof( NumericInput<> ).MakeGenericType( nullableType );

        var cellValue = CellValue;

        builder.OpenComponent( 0, type );
        builder.AddAttribute( 1, nameof( NumericInput<object>.Value ), cellValue );

        object valueChanged = underlyingType switch
        {
            Type t when t == typeof( decimal ) => EventCallback.Factory.Create<decimal?>( this, OnCellValueChanged ),
            Type t when t == typeof( double ) => EventCallback.Factory.Create<double?>( this, OnCellValueChanged ),
            Type t when t == typeof( float ) => EventCallback.Factory.Create<float?>( this, OnCellValueChanged ),
            Type t when t == typeof( int ) => EventCallback.Factory.Create<int?>( this, OnCellValueChanged ),
            Type t when t == typeof( long ) => EventCallback.Factory.Create<long?>( this, OnCellValueChanged ),
            _ => throw new InvalidOperationException( $"Unsupported type {valueType}" )
        };

        builder.AddAttribute( 2, nameof( NumericInput<object>.ValueChanged ), valueChanged );
        builder.AddAttribute( 3, nameof( BaseInputComponent<object>.ReadOnly ), Column.Readonly );
        builder.AddAttribute( 4, nameof( NumericInput<object>.Step ), Column.Step );
        builder.AddAttribute( 5, nameof( NumericInput<object>.Culture ), Column.Culture );
        builder.AddAttribute( 6, nameof( NumericInput<object>.ElementId ), elementId );
        builder.CloseComponent();
    };

    /// <summary>
    /// Parent Data Grid identifying content in the data grid cell numeric edit.
    /// </summary>
    [CascadingParameter] public DataGrid<TItem> ParentDataGrid { get; set; }

    /// <summary>
    /// Creates the DOM identifier used by the numeric editor.
    /// </summary>
    [Inject] public IIdGenerator IdGenerator { get; set; }
    /// <summary>
    /// Specifies the <see cref="IJSUtilitiesModule"/> instance.
    /// </summary>
    [Inject] public IJSUtilitiesModule JSUtilitiesModule { get; set; }

    /// <summary>
    /// Column that this cell belongs to.
    /// </summary>
    [Parameter] public DataGridNumericColumn<TItem> Column { get; set; }

    /// <summary>
    /// Currently editing cell value.
    /// </summary>
    [Parameter] public object CellValue { get; set; }

    /// <summary>
    /// Raises when cell value changes.
    /// </summary>
    [Parameter] public EventCallback<object> CellValueChanged { get; set; }

    #endregion
}