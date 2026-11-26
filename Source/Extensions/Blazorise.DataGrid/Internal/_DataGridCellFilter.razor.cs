#region Using directives
using System.Diagnostics.CodeAnalysis;
#endregion

namespace Blazorise.DataGrid.Internal;

/// <summary>
/// Declares the model member requirements of this Razor component.
/// </summary>
public partial class _DataGridCellFilter<
    [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicProperties
        | DynamicallyAccessedMemberTypes.PublicFields
        | DynamicallyAccessedMemberTypes.PublicMethods
        | DynamicallyAccessedMemberTypes.PublicParameterlessConstructor
        | DynamicallyAccessedMemberTypes.NonPublicConstructors )] TItem>
{
}