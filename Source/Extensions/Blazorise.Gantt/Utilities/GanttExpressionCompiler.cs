#region Using directives
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
#endregion

namespace Blazorise.Gantt.Utilities;

/// <summary>
/// Utility class for generating safe member access expressions.
/// </summary>
/// <remarks>
/// In trimmed apps, preserve each member named by a nested path and any interface that declares an inherited member.
/// </remarks>
public static class GanttExpressionCompiler
{
    /// <summary>
    /// Creates an object getter expression.
    /// </summary>
    public static Expression<Func<TItem, object>> CreateValueGetterExpression<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem>( string fieldName )
        => MemberExpressionCompiler.CreateValueGetterExpression<TItem>( fieldName );

    /// <summary>
    /// Creates a typed getter expression.
    /// </summary>
    public static Expression<Func<TItem, TValue>> CreateValueGetterExpression<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem, TValue>( string fieldName )
        => MemberExpressionCompiler.CreateValueGetterExpression<TItem, TValue>( fieldName );

    /// <summary>
    /// Creates a null-safe member expression supporting nested paths.
    /// </summary>
    [RequiresUnreferencedCode( MemberExpressionCompiler.TrimmingMessage )]
    public static Expression GetSafePropertyOrFieldExpression( Expression item, string propertyOrFieldName )
        => MemberExpressionCompiler.GetSafePropertyOrFieldExpression( item, propertyOrFieldName );

    /// <summary>
    /// Creates a direct member expression supporting nested paths.
    /// </summary>
    [RequiresUnreferencedCode( MemberExpressionCompiler.TrimmingMessage )]
    public static MemberExpression GetPropertyOrFieldExpression( Expression item, string propertyOrFieldName )
        => MemberExpressionCompiler.GetPropertyOrFieldExpression( item, propertyOrFieldName );
}