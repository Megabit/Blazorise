#region Using directives
using System.Text.Json.Serialization;
#endregion

namespace Blazorise.Localization;

/// <summary>
/// Provides JSON metadata for embedded localization resources without runtime reflection.
/// </summary>
[JsonSourceGenerationOptions( PropertyNameCaseInsensitive = true, GenerationMode = JsonSourceGenerationMode.Metadata )]
[JsonSerializable( typeof( TextLocalizationResource ) )]
internal partial class TextLocalizationJsonContext : JsonSerializerContext
{
}