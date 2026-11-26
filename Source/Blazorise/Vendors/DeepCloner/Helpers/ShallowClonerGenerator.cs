#region Using directives
using System;
using System.Diagnostics.CodeAnalysis;
#endregion

namespace Blazorise.DeepCloner.Helpers;

internal static class ShallowClonerGenerator
{
    [UnconditionalSuppressMessage( "Trimming", "IL2026", Justification = "Value types return before CanReturnSameObject is called. For reference types that helper does not inspect instance fields, so shallow cloning needs no model metadata." )]
    public static T CloneObject<T>( T obj )
    {
        // this is faster than typeof(T).IsValueType
        if ( obj is ValueType )
        {
            if ( typeof( T ) == obj.GetType() )
                return obj;

            // we're here so, we clone value type obj as object type T
            // so, we need to copy it, bcs we have a reference, not real object.
            return (T)ShallowObjectCloner.CloneObject( obj );
        }

        if ( ReferenceEquals( obj, null ) )
            return (T)(object)null;

        if ( DeepClonerSafeTypes.CanReturnSameObject( obj.GetType() ) )
            return obj;

        return (T)ShallowObjectCloner.CloneObject( obj );
    }
}