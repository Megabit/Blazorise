#region Using directives
using System.Diagnostics.CodeAnalysis;
#endregion

namespace Blazorise.PivotGrid;

internal class PivotGridRuntimeField<
    [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicProperties
        | DynamicallyAccessedMemberTypes.PublicFields )] TItem> : BasePivotGridField<TItem>
{
    public PivotGridRuntimeField( PivotGridFieldArea fieldArea, BasePivotGridField<TItem> source, PivotGridFieldState state )
    {
        FieldArea = fieldArea;
        ApplyRuntimeMetadata( source, state );
    }

    public override PivotGridFieldArea FieldArea { get; }
}