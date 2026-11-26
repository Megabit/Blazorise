#region Using directives
using System.Collections.Generic;
using System.Text.Json.Serialization;
#endregion

namespace Blazorise;

/// <summary>
/// Provides JSON metadata for string values passed to the browser select element.
/// </summary>
[JsonSourceGenerationOptions( GenerationMode = JsonSourceGenerationMode.Metadata )]
[JsonSerializable( typeof( string ) )]
[JsonSerializable( typeof( IEnumerable<string> ), TypeInfoPropertyName = "StringValues" )]
internal partial class SelectJsonContext : JsonSerializerContext
{
}