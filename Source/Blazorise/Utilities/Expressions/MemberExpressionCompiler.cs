#region Using directives
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Reflection;
#endregion

namespace Blazorise;

/// <summary>
/// Shared member-path expression implementation for data components.
/// </summary>
internal static class MemberExpressionCompiler
{
    internal const DynamicallyAccessedMemberTypes FieldPathMembers = DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields;

    internal const string TrimmingMessage = "Preserve the public properties and fields named by the path on every model type it traverses, including inherited interface members and the interfaces that declare them.";

    /// <summary>
    /// Creates an object getter expression.
    /// </summary>
    [UnconditionalSuppressMessage( "Trimming", "IL2026", Justification = "The generic row type preserves its public fields and properties. The caller must preserve additional members on nested types and inherited interfaces." )]
    internal static Expression<Func<TItem, object>> CreateValueGetterExpression<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem>( string fieldName )
    {
        var item = Expression.Parameter( typeof( TItem ), "item" );
        var property = GetSafePropertyOrFieldExpression( item, fieldName );

        return Expression.Lambda<Func<TItem, object>>( Expression.Convert( property, typeof( object ) ), item );
    }

    /// <summary>
    /// Creates a typed getter expression.
    /// </summary>
    [UnconditionalSuppressMessage( "Trimming", "IL2026", Justification = "The generic row type preserves its public fields and properties. The caller must preserve additional members on nested types and inherited interfaces." )]
    internal static Expression<Func<TItem, TValue>> CreateValueGetterExpression<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem, TValue>( string fieldName )
    {
        var item = Expression.Parameter( typeof( TItem ), "item" );
        var property = GetSafePropertyOrFieldExpression( item, fieldName );

        return Expression.Lambda<Func<TItem, TValue>>( Expression.Convert( property, typeof( TValue ) ), item );
    }

    /// <summary>
    /// Creates a null-safe member expression supporting nested paths.
    /// </summary>
    [RequiresUnreferencedCode( TrimmingMessage )]
    internal static Expression GetSafePropertyOrFieldExpression( Expression item, string propertyOrFieldName )
    {
        if ( string.IsNullOrEmpty( propertyOrFieldName ) )
        {
            throw new ArgumentException( $"{nameof( propertyOrFieldName )} is not specified." );
        }

        var parts = propertyOrFieldName.Split( new char[] { '.' }, 2 );

        Expression field = null;

        var memberInfo = GetSafeMember( item.Type, parts[0] );

        if ( memberInfo is PropertyInfo propertyInfo )
        {
            field = Expression.Property( item, propertyInfo );
        }
        else if ( memberInfo is FieldInfo fieldInfo )
        {
            field = Expression.Field( item, fieldInfo );
        }

        if ( field is null )
        {
            throw new ArgumentException( $"Cannot detect the member of {item.Type}", propertyOrFieldName );
        }

        field = Expression.Condition(
            Expression.Equal( item, Expression.Default( item.Type ) ),
            IsNullable( field.Type ) ? Expression.Constant( null, field.Type ) : Expression.Default( field.Type ),
            field );

        if ( parts.Length > 1 )
        {
            field = GetSafePropertyOrFieldExpression( field, parts[1] );
        }

        return field;
    }

    [UnconditionalSuppressMessage( "Trimming", "IL2026", Justification = "The generic row type preserves its public fields and properties. The caller must preserve additional members on nested types and inherited interfaces." )]
    internal static MemberExpression GetItemMemberExpression<[DynamicallyAccessedMembers( FieldPathMembers )] TItem>( string fieldName, out ParameterExpression item )
    {
        item = Expression.Parameter( typeof( TItem ), "item" );
        return GetPropertyOrFieldExpression( item, fieldName );
    }

    /// <summary>
    /// Creates a direct member expression supporting nested paths.
    /// </summary>
    [RequiresUnreferencedCode( TrimmingMessage )]
    internal static MemberExpression GetPropertyOrFieldExpression( Expression item, string propertyOrFieldName )
    {
        if ( string.IsNullOrEmpty( propertyOrFieldName ) )
        {
            throw new ArgumentException( $"{nameof( propertyOrFieldName )} is not specified." );
        }

        var parts = propertyOrFieldName.Split( new char[] { '.' }, 2 );

        MemberExpression field = null;

        var memberInfo = GetSafeMember( item.Type, parts[0] );

        if ( memberInfo is PropertyInfo propertyInfo )
        {
            field = Expression.Property( item, propertyInfo );
        }
        else if ( memberInfo is FieldInfo fieldInfo )
        {
            field = Expression.Field( item, fieldInfo );
        }

        if ( field is null )
        {
            throw new ArgumentException( $"Cannot detect the member of {item.Type}", propertyOrFieldName );
        }

        if ( parts.Length > 1 )
        {
            field = GetPropertyOrFieldExpression( field, parts[1] );
        }

        return field;
    }

    // Inspired by: https://stackoverflow.com/questions/2496256/expression-tree-with-property-inheritance-causes-an-argument-exception
    [RequiresUnreferencedCode( TrimmingMessage )]
    private static MemberInfo GetSafeMember( Type type, string fieldName )
    {
        var memberInfo = (MemberInfo)type.GetProperty( fieldName )
            ?? type.GetField( fieldName );

        if ( memberInfo is null )
        {
            var baseTypesAndInterfaces = new List<Type>();

            if ( type.BaseType is not null )
            {
                baseTypesAndInterfaces.Add( type.BaseType );
            }

            baseTypesAndInterfaces.AddRange( type.GetInterfaces() );

            foreach ( var baseType in baseTypesAndInterfaces )
            {
                memberInfo = GetSafeMember( baseType, fieldName );

                if ( memberInfo is not null )
                {
                    break;
                }
            }
        }

        return memberInfo;
    }

    private static bool IsNullable( Type type )
    {
        if ( type.IsClass )
        {
            return true;
        }

        return type.IsGenericType && type.GetGenericTypeDefinition() == typeof( Nullable<> );
    }
}