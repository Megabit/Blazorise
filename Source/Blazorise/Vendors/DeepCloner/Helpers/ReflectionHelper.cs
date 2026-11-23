#region Using directives
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
#endregion

namespace Blazorise.DeepCloner.Helpers;

internal static class ReflectionHelper
{
    public static bool IsEnum( this Type t )
    {
        return t.GetTypeInfo().IsEnum;

    }

    public static bool IsValueType( this Type t )
    {
        return t.GetTypeInfo().IsValueType;

    }

    public static bool IsClass( this Type t )
    {
        return t.GetTypeInfo().IsClass;

    }

    public static Type BaseType( this Type t )
    {
        return t.GetTypeInfo().BaseType;

    }

    public static FieldInfo[] GetAllFields( [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicFields | DynamicallyAccessedMemberTypes.NonPublicFields )] this Type t )
    {
        return t.GetTypeInfo().DeclaredFields.Where( x => !x.IsStatic ).ToArray();

    }

    public static PropertyInfo[] GetPublicProperties( [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.NonPublicProperties )] this Type t )
    {
        return t.GetTypeInfo().DeclaredProperties.ToArray();

    }

    public static FieldInfo[] GetDeclaredFields( [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicFields | DynamicallyAccessedMemberTypes.NonPublicFields )] this Type t )
    {
        return t.GetTypeInfo().DeclaredFields.Where( x => !x.IsStatic ).ToArray();

    }

    public static ConstructorInfo[] GetPrivateConstructors( [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.NonPublicConstructors )] this Type t )
    {
        return t.GetTypeInfo().DeclaredConstructors.ToArray();

    }

    public static ConstructorInfo[] GetPublicConstructors( [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.NonPublicConstructors )] this Type t )
    {
        return t.GetTypeInfo().DeclaredConstructors.ToArray();

    }

    public static MethodInfo GetPrivateMethod( [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicMethods | DynamicallyAccessedMemberTypes.NonPublicMethods )] this Type t, string methodName )
    {
        return t.GetTypeInfo().GetDeclaredMethod( methodName );

    }

    public static MethodInfo GetMethod( [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicMethods | DynamicallyAccessedMemberTypes.NonPublicMethods )] this Type t, string methodName )
    {
        return t.GetTypeInfo().GetDeclaredMethod( methodName );

    }

    public static MethodInfo GetPrivateStaticMethod( [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicMethods | DynamicallyAccessedMemberTypes.NonPublicMethods )] this Type t, string methodName )
    {
        return t.GetTypeInfo().GetDeclaredMethod( methodName );

    }

    public static FieldInfo GetPrivateField( [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicFields | DynamicallyAccessedMemberTypes.NonPublicFields )] this Type t, string fieldName )
    {
        return t.GetTypeInfo().GetDeclaredField( fieldName );

    }

    public static FieldInfo GetPrivateStaticField( [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicFields | DynamicallyAccessedMemberTypes.NonPublicFields )] this Type t, string fieldName )
    {
        return t.GetTypeInfo().GetDeclaredField( fieldName );

    }

    public static bool IsSubclassOfTypeByName( this Type t, string typeName )
    {
        while ( t != null )
        {
            if ( t.Name == typeName )
                return true;
            t = t.BaseType();
        }

        return false;
    }

    public static bool IsAssignableFrom( this Type from, Type to )
    {
        return from.GetTypeInfo().IsAssignableFrom( to.GetTypeInfo() );
    }

    public static bool IsInstanceOfType( this Type from, object to )
    {
        return from.IsAssignableFrom( to.GetType() );
    }

    public static Type[] GenericArguments( this Type t )
    {
        return t.GetTypeInfo().GenericTypeArguments;

    }
}