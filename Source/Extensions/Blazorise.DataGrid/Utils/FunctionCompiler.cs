#region Using directives
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.AspNetCore.Components.Forms;
#endregion

namespace Blazorise.DataGrid.Utils;

/// <summary>
/// Supports function compiler behavior in DataGrid components.
/// </summary>
/// <remarks>
/// In trimmed apps, preserve each member named by a nested field path, including any interface that declares an inherited member.
/// </remarks>
public static class FunctionCompiler
{
    /// <summary>
    /// Compiles a function delegate for the requested signature.
    /// </summary>
    public static Func<TItem> CreateNewItem<[DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicParameterlessConstructor | DynamicallyAccessedMemberTypes.NonPublicConstructors )] TItem>()
    {
        return Expression.Lambda<Func<TItem>>( Expression.New( typeof( TItem ) ) ).Compile();
    }

    /// <summary>
    /// Creates the lambda expression that is suitable for usage with Blazor <see cref="FieldIdentifier"/>.
    /// </summary>
    /// <typeparam name="TItem">Type of model that contains the data-annotations.</typeparam>
    /// <typeparam name="TValue">Return type of validation field.</typeparam>
    /// <param name="item">An actual instance of the validation model.</param>
    /// <param name="fieldName">Field name to validate.</param>
    /// <returns>Expression compatible with <see cref="FieldIdentifier"/> parser.</returns>
    public static Expression<Func<TValue>> CreateValidationExpressionGetter<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem, TValue>( TItem item, string fieldName )
    {
        return ExpressionCompiler.CreateValidationGetterExpression<TItem, TValue>( item, fieldName );
    }

    /// <summary>
    /// Compiles a function delegate for the requested signature.
    /// </summary>
    public static Func<TItem, object> CreateValueGetter<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem>( string fieldName )
    {
        return ExpressionCompiler.CreateValueGetterExpression<TItem>( fieldName ).Compile();
    }

    /// <summary>
    /// Compiles a function delegate for the requested signature.
    /// </summary>
    public static Func<TItem, Type> CreateValueTypeGetter<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem>( string fieldName )
    {
        var property = MemberExpressionCompiler.GetItemMemberExpression<TItem>( fieldName, out var item );
        return Expression.Lambda<Func<TItem, Type>>( Expression.Constant( property.Type ), item ).Compile();
    }

    /// <summary>
    /// Compiles a function delegate for the requested signature.
    /// </summary>
    public static Func<object> CreateDefaultValueByType<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem>( string fieldName )
    {
        var property = MemberExpressionCompiler.GetItemMemberExpression<TItem>( fieldName, out _ );
        return Expression.Lambda<Func<object>>( Expression.Convert( Expression.Default( property.Type ), typeof( object ) ) ).Compile();
    }

    /// <summary>
    /// Compiles an action delegate for the requested signature.
    /// </summary>
    public static Action<TItem, object> CreateValueSetter<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem>( string fieldName )
    {
        var value = Expression.Parameter( typeof( object ), "value" );

        // There's ne safe field setter because that should be a developer responsibility
        // to don't allow for null nested fields.
        var field = MemberExpressionCompiler.GetItemMemberExpression<TItem>( fieldName, out var item );
        return Expression.Lambda<Action<TItem, object>>( Expression.Assign( field, Expression.Convert( value, field.Type ) ), item, value ).Compile();
    }
}