#region Using directives
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Blazorise;
#endregion

namespace Blazorise.Reporting;

/// <summary>
/// Describes a named data source exposed to report fields.
/// </summary>
public sealed class ReportDataSourceDefinition
{
    /// <summary>
    /// Stable identifier used by persisted report definitions.
    /// </summary>
    public string Id { get; set; } = Guid.NewGuid().ToString( "N" );

    /// <summary>
    /// Data source name used by bands and field expressions.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Provider type used to resolve designer schema and runtime data.
    /// </summary>
    public string ProviderType { get; set; } = ObjectReportDataSourceProvider.ProviderType;

    /// <summary>
    /// Runtime source object or enumerable used when resolving report fields and data source paths. This value is not persisted.
    /// </summary>
    /// <remarks>
    /// In trimmed apps, preserve public fields and properties referenced by report paths on each model type,
    /// including nested types and inherited interfaces. Preserve collection interfaces used to discover child rows.
    /// </remarks>
    [JsonIgnore]
    public object Data { get; set; }

    /// <summary>
    /// Provider-specific settings stored with the report definition.
    /// </summary>
    public Dictionary<string, object> Settings { get; set; } = [];

    /// <summary>
    /// Field schema exposed by providers that cannot be reflected from a live object.
    /// </summary>
    public ReportDataSourceSchema Schema { get; set; }
}