#region Using directives
using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Blazorise.PivotGrid.Utilities;
using Blazorise.Utilities;
using Microsoft.AspNetCore.Components;
#endregion

namespace Blazorise.PivotGrid;

/// <summary>
/// Base class for PivotGrid declarative fields.
/// </summary>
/// <typeparam name="TItem">Item type.</typeparam>
[CascadingTypeParameter( nameof( TItem ) )]
public abstract class BasePivotGridField<
    [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicProperties
        | DynamicallyAccessedMemberTypes.PublicFields )] TItem> : ComponentBase, IDisposable
{
    #region Members

    private Func<TItem, object> valueGetter;
    private string valueGetterField;

    #endregion

    #region Methods

    /// <inheritdoc />
    public override async Task SetParametersAsync( ParameterView parameters )
    {
        await base.SetParametersAsync( parameters );

        PivotGrid?.RegisterField( this );
    }

    /// <summary>
    /// Gets the field value from the supplied item.
    /// </summary>
    public virtual object GetValue( TItem item )
    {
        if ( item is null || string.IsNullOrWhiteSpace( Field ) )
            return null;

        if ( valueGetter is null || !string.Equals( valueGetterField, Field, StringComparison.Ordinal ) )
        {
            valueGetterField = Field;
            valueGetter = PivotGridFunctionCompiler.CreateValueGetter<TItem>( Field );
        }

        return valueGetter.Invoke( item );
    }

    /// <summary>
    /// Formats a field value.
    /// </summary>
    public virtual string FormatValue( object value )
    {
        return Formaters.FormatDisplayValue( value, DisplayFormat, DisplayFormatProvider ) ?? EmptyText;
    }

    /// <summary>
    /// Gets the field caption.
    /// </summary>
    public string GetCaption()
        => string.IsNullOrWhiteSpace( Caption ) ? Field : Caption;

    /// <inheritdoc />
    public void Dispose()
    {
        PivotGrid?.RemoveField( this );
    }

    /// <summary>
    /// Gets a hash representing field parameter state that affects pivot calculation or rendering.
    /// </summary>
    internal virtual int GetFieldStateHash()
        => HashCode.Combine(
            Field,
            Caption,
            Visible,
            DisplayFormat,
            DisplayFormatProvider,
            EmptyText,
            FieldArea );

    /// <summary>
    /// Applies runtime metadata copied from a declared PivotGrid field.
    /// </summary>
    internal void ApplyRuntimeMetadata( BasePivotGridField<TItem> source, PivotGridFieldState state )
    {
        Field = state.Field;
        Caption = string.IsNullOrWhiteSpace( state.Caption ) ? state.Field : state.Caption;

        if ( source is null )
            return;

        if ( !string.IsNullOrWhiteSpace( source.Caption ) )
            Caption = source.Caption;

        DisplayFormat = source.DisplayFormat;
        DisplayFormatProvider = source.DisplayFormatProvider;
        EmptyText = source.EmptyText;
        HeaderTemplate = source.HeaderTemplate;
        DisplayTemplate = source.DisplayTemplate;
        Visible = source.Visible;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Parent PivotGrid component.
    /// </summary>
    [CascadingParameter] public PivotGrid<TItem> PivotGrid { get; set; }

    /// <summary>
    /// Field path bound to this PivotGrid field.
    /// </summary>
    [Parameter, EditorRequired] public string Field { get; set; }

    /// <summary>
    /// Optional caption shown in headers. Defaults to <c>Field</c>.
    /// </summary>
    [Parameter] public string Caption { get; set; }

    /// <summary>
    /// Determines whether this field participates in the PivotGrid.
    /// </summary>
    [Parameter] public bool Visible { get; set; } = true;

    /// <summary>
    /// Specifies a direct format specifier or composite format string for the default display text.
    /// </summary>
    [Parameter] public string DisplayFormat { get; set; }

    /// <summary>
    /// Specifies display format provider.
    /// </summary>
    [Parameter] public IFormatProvider DisplayFormatProvider { get; set; }

    /// <summary>
    /// Text shown when the field value is null.
    /// </summary>
    [Parameter] public string EmptyText { get; set; } = string.Empty;

    /// <summary>
    /// Defines custom header template.
    /// </summary>
    [Parameter] public RenderFragment<PivotGridHeaderContext<TItem>> HeaderTemplate { get; set; }

    /// <summary>
    /// Defines custom field value template.
    /// </summary>
    [Parameter] public RenderFragment<PivotGridFieldValueContext<TItem>> DisplayTemplate { get; set; }

    /// <summary>
    /// Gets the PivotGrid layout area for this field.
    /// </summary>
    public abstract PivotGridFieldArea FieldArea { get; }

    #endregion
}