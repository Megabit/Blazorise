#region Using directives
using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
#endregion

namespace Blazorise.DataGrid.Utils;

/// <summary>
/// Supports recursive object activator behavior in DataGrid components.
/// </summary>
public static class RecursiveObjectActivator
{
    #region Methods

    /// <summary>
    /// Sets the maximum Depth permitted to recursively traverse the object graph.
    /// </summary>
    private readonly static int maxDepth = 64;

    /// <summary>
    /// Sets the maximum Circular Reference permitted, once it has been detected by the algorithm.
    /// </summary>
    private readonly static int maxCircularReferenceLevel = 1;

    /// <summary>
    /// Creates an instance of a complex object and it's public instance properties.
    /// Ignores lists, valuetypes and strings
    /// </summary>
    /// <typeparam name="TItem">The type to create.</typeparam>
    /// <returns>A reference to the newly created object.</returns>
    [RequiresUnreferencedCode( "Recursive activation requires the public properties of every type in the object graph to be preserved, including nested property types." )]
    public static TItem CreateInstance<TItem>()
    {
        var objType = typeof( TItem );
        var obj = (TItem)Instantiate( objType );
        var properties = objType.GetProperties( BindingFlags.Public | BindingFlags.Instance );
        CreateInstanceRecursive( obj, properties, (null, objType) );

        return obj;
    }

    [RequiresUnreferencedCode( "Recursive activation requires the public properties and constructors of nested runtime types to be preserved." )]
    private static void CreateInstanceRecursive( object currObjInstance, PropertyInfo[] properties, (Type previousParentType, Type parentType) typeTracker, int depthLevel = 0, int circularReferenceLevel = 0 )
    {
        //Possible object cycle detected
        if ( depthLevel == maxDepth )
            return;

        foreach ( var property in properties )
        {
            var currType = property.PropertyType;

            //Circular reference detected for this traversal
            if ( circularReferenceLevel == maxCircularReferenceLevel && ( typeTracker.parentType == currType || typeTracker.previousParentType == currType ) )
                continue;

            if ( !currType.IsValueType && currType != typeof( string ) && !currType.IsCollection() && property.CanWrite )
            {
                //Do not mutate circularReferenceLevel value
                int propertyCircularReferenceLevel = circularReferenceLevel;
                var instanced = property.GetValue( currObjInstance );
                if ( instanced is null )
                {
                    instanced = Instantiate( currType );
                    property.SetValue( currObjInstance, instanced );
                }
                if ( typeTracker.parentType == currType || typeTracker.previousParentType == currType )
                    propertyCircularReferenceLevel++;

                CreateInstanceRecursive( instanced, currType.GetProperties( BindingFlags.Public | BindingFlags.Instance ), (typeTracker.parentType, currType), ++depthLevel, propertyCircularReferenceLevel );
            }
        }
    }

    private static object Instantiate( [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.NonPublicConstructors )] Type type )
    {
        return System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject( type );
    }

    #endregion
}