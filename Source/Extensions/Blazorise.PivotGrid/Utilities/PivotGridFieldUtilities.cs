#region Using directives
using System;
using System.Diagnostics.CodeAnalysis;
#endregion

namespace Blazorise.PivotGrid.Utilities;

internal static class PivotGridFieldUtilities
{
    internal static Type GetFieldValueType<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem>( string fieldName )
    {
        if ( string.IsNullOrWhiteSpace( fieldName ) )
            return typeof( object );

        try
        {
            var expression = MemberExpressionCompiler.GetItemMemberExpression<TItem>( fieldName, out _ );

            return Nullable.GetUnderlyingType( expression.Type ) ?? expression.Type;
        }
        catch
        {
            return typeof( object );
        }
    }
}