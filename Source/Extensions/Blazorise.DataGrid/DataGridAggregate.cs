#region Using directives
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using Blazorise.Extensions;
using Blazorise.Utilities;
using Microsoft.AspNetCore.Components;
#endregion

namespace Blazorise.DataGrid;

/// <summary>
/// Supports data grid aggregate behavior in DataGrid components.
/// </summary>
public class DataGridAggregate<
    [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicProperties
        | DynamicallyAccessedMemberTypes.PublicFields
        | DynamicallyAccessedMemberTypes.PublicMethods
        | DynamicallyAccessedMemberTypes.PublicParameterlessConstructor
        | DynamicallyAccessedMemberTypes.NonPublicConstructors )] TItem> : BaseDataGridComponent
{
    #region Members

    private static readonly Type[] ValidNumericTypes = {
        typeof( decimal ), typeof( long ), typeof( int ), typeof( double ), typeof( float ), typeof( short ), typeof( byte ),
        typeof( decimal? ), typeof( long? ), typeof( int? ), typeof( double? ), typeof( float? ), typeof( short? ), typeof( byte? ),
    };

    private static readonly Type[] ValidBooleanTypes = { typeof( bool ), typeof( bool? ) };

    #endregion

    #region Methods

    /// <summary>
    /// Summary of numeric value.
    /// </summary>
    public static object Sum( IEnumerable<TItem> Data, DataGridColumn<TItem> column )
    {
        if ( Data.IsNullOrEmpty() )
            return 0;

        if ( !ValidNumericTypes.Contains( column.GetValueType( Data.FirstOrDefault() ) ) )
            return 0;

        return ( from item in Data
                 let value = column.GetValue( item )
                 select Convert.ToDecimal( value ) ).Sum();
    }

    /// <summary>
    /// Min value of numeric value.
    /// </summary>
    public static object Min( IEnumerable<TItem> Data, DataGridColumn<TItem> column )
    {
        if ( Data.IsNullOrEmpty() )
            return 0;

        if ( !ValidNumericTypes.Contains( column.GetValueType( Data.FirstOrDefault() ) ) )
            return 0;

        return ( from item in Data
                 let value = column.GetValue( item )
                 select Convert.ToDecimal( value ) ).Min();
    }

    /// <summary>
    /// Max value of numeric value.
    /// </summary>
    public static object Max( IEnumerable<TItem> Data, DataGridColumn<TItem> column )
    {
        if ( Data.IsNullOrEmpty() )
            return 0;

        if ( !ValidNumericTypes.Contains( column.GetValueType( Data.FirstOrDefault() ) ) )
            return 0;

        return ( from item in Data
                 let value = column.GetValue( item )
                 select Convert.ToDecimal( value ) ).Max();
    }

    /// <summary>
    /// Average value of numeric value.
    /// </summary>
    public static object Average( IEnumerable<TItem> Data, DataGridColumn<TItem> column )
    {
        if ( Data.IsNullOrEmpty() )
            return 0;

        if ( !ValidNumericTypes.Contains( column.GetValueType( Data.FirstOrDefault() ) ) )
            return 0;

        return ( from item in Data
                 let value = column.GetValue( item )
                 select Convert.ToDecimal( value ) ).Average();
    }

    /// <summary>
    /// Count all values that are not null.
    /// </summary>
    public static object Count( IEnumerable<TItem> Data, DataGridColumn<TItem> column )
    {
        if ( Data.IsNullOrEmpty() )
            return 0;

        return Data.Count( x => column.GetValue( x ) != null );
    }

    /// <summary>
    /// Count all boolean values that are true.
    /// </summary>
    public static object TrueCount( IEnumerable<TItem> Data, DataGridColumn<TItem> column )
    {
        if ( Data.IsNullOrEmpty() )
            return 0;

        if ( !ValidBooleanTypes.Contains( column.GetValueType( Data.FirstOrDefault() ) ) )
            return 0;

        return ( from item in Data
                 let value = Convert.ToBoolean( column.GetValue( item ) )
                 where value
                 select value ).Count();
    }

    /// <summary>
    /// Count all boolean values that are false.
    /// </summary>
    public static object FalseCount( IEnumerable<TItem> Data, DataGridColumn<TItem> column )
    {
        if ( Data.IsNullOrEmpty() )
            return 0;

        if ( !ValidBooleanTypes.Contains( column.GetValueType( Data.FirstOrDefault() ) ) )
            return 0;

        return ( from item in Data
                 let value = Convert.ToBoolean( column.GetValue( item ) )
                 where !value
                 select value ).Count();
    }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        // connect column to the parent datagrid
        ParentDataGrid?.AddAggregate( this );

        base.OnInitialized();
    }

    /// <inheritdoc />
    protected override ValueTask DisposeAsync( bool disposing )
    {
        if ( disposing )
        {
            ParentDataGrid?.RemoveAggregate( this );
        }

        return base.DisposeAsync( disposing );
    }

    /// <summary>
    /// Gets the formatted display value.
    /// </summary>
    /// <param name="value">Item the contains the value to format.</param>
    /// <returns>Formatted display value.</returns>
    internal string FormatDisplayValue( object value )
    {
        return Formaters.FormatDisplayValue( value, DisplayFormat, DisplayFormatProvider );
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the case-sensitive <see cref="BaseDataGridColumn{TItem}.Name"/> of the target column. When non-empty, takes precedence over <see cref="Field"/> and does not fall back to field matching.
    /// </summary>
    [Parameter] public string ColumnName { get; set; }

    /// <summary>
    /// Gets or sets the data field of the target column. Used when <see cref="ColumnName"/> is null or empty.
    /// </summary>
    [Parameter] public string Field { get; set; }

    /// <summary>
    /// Type of aggregate calculation.
    /// </summary>
    /// <see cref="AggregationFunction"/>
    [Parameter]
    public DataGridAggregateType Aggregate
    {
        get
        {
            if ( AggregationFunction == null )
                return DataGridAggregateType.None;
            if ( AggregationFunction == Sum )
                return DataGridAggregateType.Sum;
            if ( AggregationFunction == Average )
                return DataGridAggregateType.Average;
            if ( AggregationFunction == Min )
                return DataGridAggregateType.Min;
            if ( AggregationFunction == Max )
                return DataGridAggregateType.Max;
            if ( AggregationFunction == Count )
                return DataGridAggregateType.Count;
            if ( AggregationFunction == FalseCount )
                return DataGridAggregateType.FalseCount;
            if ( AggregationFunction == TrueCount )
                return DataGridAggregateType.TrueCount;
            // other custom functions are not mapped
            throw new InvalidOperationException( "Unable to map custom aggregation function to predefined DataGridAggregateType!" );
        }
        set
        {
            switch ( value )
            {
                case DataGridAggregateType.None:
                    AggregationFunction = null;
                    break;
                case DataGridAggregateType.Sum:
                    AggregationFunction = Sum;
                    break;
                case DataGridAggregateType.Average:
                    AggregationFunction = Average;
                    break;
                case DataGridAggregateType.Min:
                    AggregationFunction = Min;
                    break;
                case DataGridAggregateType.Max:
                    AggregationFunction = Max;
                    break;
                case DataGridAggregateType.Count:
                    AggregationFunction = Count;
                    break;
                case DataGridAggregateType.FalseCount:
                    AggregationFunction = FalseCount;
                    break;
                case DataGridAggregateType.TrueCount:
                    AggregationFunction = TrueCount;
                    break;
                default:
                    throw new ArgumentOutOfRangeException( nameof( Aggregate ), value, "Invalid aggregation type!" );
            }
        }
    }

    /// <summary>
    /// Aggregation calculation.
    /// </summary>
    [Parameter] public Func<IEnumerable<TItem>, DataGridColumn<TItem>, object> AggregationFunction { get; set; }

    /// <summary>
    /// Optional display template for aggregate values.
    /// </summary>
    [Parameter] public RenderFragment<AggregateContext<TItem>> DisplayTemplate { get; set; }

    /// <summary>
    /// Specifies a direct format specifier or composite format string for the display value.
    /// </summary>
    [Parameter] public string DisplayFormat { get; set; }

    /// <summary>
    /// Specifies the format provider info for display value.
    /// </summary>
    [Parameter] public IFormatProvider DisplayFormatProvider { get; set; }

    /// <summary>
    /// Specifies the content to be rendered inside this <see cref="DataGridAggregate{TItem}"/>.
    /// </summary>
    [Parameter] public RenderFragment ChildContent { get; set; }

    /// <summary>
    /// Specifies the parent <see cref="DataGrid{TItem}"/> of the this component.
    /// </summary>
    [CascadingParameter] public DataGrid<TItem> ParentDataGrid { get; set; }

    /// <summary>
    /// Optional row containing this aggregate. Unwrapped aggregates share a single row.
    /// </summary>
    [CascadingParameter] public DataGridAggregateRow ParentAggregateRow { get; set; }

    #endregion
}