#region Using directives
using System;
using System.Diagnostics.CodeAnalysis;
#endregion

namespace Blazorise.PivotGrid.Utilities;

/// <summary>
/// Utility class for compiling field access delegates.
/// </summary>
/// <remarks>
/// In trimmed apps, preserve each member named by a nested path and any interface that declares an inherited member.
/// </remarks>
public static class PivotGridFunctionCompiler
{
    /// <summary>
    /// Creates a dynamic getter.
    /// </summary>
    public static Func<TItem, object> CreateValueGetter<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem>( string fieldName )
    {
        return PivotGridExpressionCompiler.CreateValueGetterExpression<TItem>( fieldName ).Compile();
    }
}