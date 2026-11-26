#region Using directives
using System.Diagnostics.CodeAnalysis;
#endregion

namespace Blazorise.DataGrid;

/// <summary>
/// Provides data grid check column behavior within a DataGrid.
/// </summary>
public class DataGridCheckColumn<
    [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicProperties
        | DynamicallyAccessedMemberTypes.PublicFields
        | DynamicallyAccessedMemberTypes.PublicMethods
        | DynamicallyAccessedMemberTypes.PublicParameterlessConstructor
        | DynamicallyAccessedMemberTypes.NonPublicConstructors )] TItem> : DataGridColumn<TItem>
{
    /// <inheritdoc/>
    internal override DataGridColumnFilterMethod GetDefaultFilterMethod()
        => DataGridColumnFilterMethod.Equals;

    /// <inheritdoc/>
    public override DataGridColumnType ColumnType
        => DataGridColumnType.Check;
}