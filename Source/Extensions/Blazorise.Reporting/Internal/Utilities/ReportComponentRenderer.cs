#region Using directives
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
#endregion

namespace Blazorise.Reporting.Internal;

internal static class ReportComponentRenderer
{
    internal static RenderFragment Render( [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] Type componentType, IDictionary<string, object> parameters )
        => builder =>
        {
            builder.OpenComponent( 0, componentType );

            foreach ( var parameter in parameters )
            {
                builder.AddComponentParameter( 1, parameter.Key, parameter.Value );
            }

            builder.CloseComponent();
        };
}