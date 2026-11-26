#region Using directives
using System.Diagnostics.CodeAnalysis;
#endregion

namespace Blazorise.PivotGrid;

/// <summary>
/// Defines a row dimension in <see cref="PivotGrid{TItem}"/>.
/// </summary>
/// <typeparam name="TItem">Item type.</typeparam>
public class PivotGridRow<
    [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicProperties
        | DynamicallyAccessedMemberTypes.PublicFields )] TItem> : BasePivotGridField<TItem>
{
    /// <inheritdoc />
    public override PivotGridFieldArea FieldArea => PivotGridFieldArea.Row;
}