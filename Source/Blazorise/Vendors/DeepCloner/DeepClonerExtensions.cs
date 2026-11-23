#region Using directives
using System;
using System.Diagnostics.CodeAnalysis;
using System.Security;
using Blazorise.DeepCloner.Helpers;
#endregion

namespace Blazorise.DeepCloner;

/// <summary>
/// Extensions for object cloning
/// <para>This is based on the original implementation of DeepCloner from https://github.com/force-net/DeepCloner</para>
/// </summary>
public static class DeepClonerExtensions
{
    /// <summary>
    /// Performs deep (full) copy of object and related graph
    /// </summary>
    [RequiresUnreferencedCode( "Cloning uses reflection over runtime types. Preserve the instance fields of every type in the cloned object graph, including derived types." )]
    public static T DeepClone<T>( this T obj )
    {
        return DeepClonerGenerator.CloneObject( obj );
    }

    /// <summary>
    /// Performs deep (full) copy of object and related graph to existing object
    /// </summary>
    /// <returns>existing filled object</returns>
    /// <remarks>Method is valid only for classes, classes should be descendants in reality, not in declaration</remarks>
    [RequiresUnreferencedCode( "Cloning uses reflection over runtime types. Preserve the instance fields of every type in the cloned object graph, including derived types." )]
    public static TTo DeepCloneTo<TFrom, TTo>( this TFrom objFrom, TTo objTo ) where TTo : class, TFrom
    {
        return (TTo)DeepClonerGenerator.CloneObjectTo( objFrom, objTo, true );
    }

    /// <summary>
    /// Performs shallow copy of object to existing object
    /// </summary>
    /// <returns>existing filled object</returns>
    /// <remarks>Method is valid only for classes, classes should be descendants in reality, not in declaration</remarks>
    [RequiresUnreferencedCode( "Cloning uses reflection over runtime types. Preserve the instance fields of every type in the cloned object graph, including derived types." )]
    public static TTo ShallowCloneTo<TFrom, TTo>( this TFrom objFrom, TTo objTo ) where TTo : class, TFrom
    {
        return (TTo)DeepClonerGenerator.CloneObjectTo( objFrom, objTo, false );
    }

    /// <summary>
    /// Performs shallow (only new object returned, without cloning of dependencies) copy of object
    /// </summary>
    public static T ShallowClone<T>( this T obj )
    {
        return ShallowClonerGenerator.CloneObject( obj );
    }

    static DeepClonerExtensions()
    {
        if ( !PermissionCheck() )
        {
            throw new SecurityException( "DeepCloner should have enough permissions to run. Grant FullTrust or Reflection permission." );
        }
    }

    private static bool PermissionCheck()
    {
        // best way to check required permission: execute something and receive exception
        // .net security policy is weird for normal usage
        try
        {
            new object().ShallowClone();
        }
        catch ( VerificationException )
        {
            return false;
        }
        catch ( MemberAccessException )
        {
            return false;
        }

        return true;
    }
}