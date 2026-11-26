#region Using directives
using System.Text.Json.Serialization;
#endregion

namespace Blazorise.Reporting.Internal;

/// <summary>
/// Provides JSON metadata for built-in report definitions without runtime reflection.
/// </summary>
[JsonSourceGenerationOptions( GenerationMode = JsonSourceGenerationMode.Metadata )]
[JsonSerializable( typeof( ReportDefinition ) )]
internal partial class ReportJsonContext : JsonSerializerContext
{
}