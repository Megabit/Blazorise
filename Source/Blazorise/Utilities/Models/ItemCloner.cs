#region Using directives
using System;
using System.Diagnostics.CodeAnalysis;
using Blazorise.DeepCloner;
#endregion

namespace Blazorise.Utilities;

internal static class ItemCloner
{
    [UnconditionalSuppressMessage( "Trimming", "IL2026", Justification = "CloneItemCreator documents that the default deep clone requires preserving instance fields throughout the cloned object graph." )]
    internal static TItem Clone<TItem>( TItem item, Func<TItem, TItem> cloneItemCreator )
        => cloneItemCreator is not null ? cloneItemCreator( item ) : item.DeepClone();
}