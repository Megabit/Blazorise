#region Using directives
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
#endregion

namespace Blazorise.Gantt.Utilities;

/// <summary>
/// Utility class for compiling field access delegates.
/// </summary>
/// <remarks>
/// In trimmed apps, preserve each member named by a nested path and any interface that declares an inherited member.
/// </remarks>
public static class GanttFunctionCompiler
{
    /// <summary>
    /// Creates a default item constructor delegate.
    /// </summary>
    public static Func<TItem> CreateNewItem<[DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicParameterlessConstructor | DynamicallyAccessedMemberTypes.NonPublicConstructors )] TItem>()
    {
        return Expression.Lambda<Func<TItem>>( Expression.New( typeof( TItem ) ) ).Compile();
    }

    /// <summary>
    /// Creates a dynamic getter.
    /// </summary>
    public static Func<TItem, object> CreateValueGetter<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem>( string fieldName )
    {
        return GanttExpressionCompiler.CreateValueGetterExpression<TItem>( fieldName ).Compile();
    }

    /// <summary>
    /// Creates a typed getter.
    /// </summary>
    public static Func<TItem, TValue> CreateValueGetter<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem, TValue>( string fieldName )
    {
        return GanttExpressionCompiler.CreateValueGetterExpression<TItem, TValue>( fieldName ).Compile();
    }

    /// <summary>
    /// Creates a dynamic setter.
    /// </summary>
    public static Action<TItem, object> CreateValueSetter<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem>( string fieldName )
    {
        var value = Expression.Parameter( typeof( object ), "value" );

        var field = MemberExpressionCompiler.GetItemMemberExpression<TItem>( fieldName, out var item );

        return Expression.Lambda<Action<TItem, object>>( Expression.Assign( field, Expression.Convert( value, field.Type ) ), item, value ).Compile();
    }

    /// <summary>
    /// Creates a typed setter.
    /// </summary>
    public static Action<TItem, TValue> CreateValueSetter<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem, TValue>( string fieldName )
    {
        var value = Expression.Parameter( typeof( TValue ), "value" );

        var field = MemberExpressionCompiler.GetItemMemberExpression<TItem>( fieldName, out var item );

        return Expression.Lambda<Action<TItem, TValue>>( Expression.Assign( field, Expression.Convert( value, field.Type ) ), item, value ).Compile();
    }
}