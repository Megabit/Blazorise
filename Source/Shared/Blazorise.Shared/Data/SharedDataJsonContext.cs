#region Using directives
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Blazorise.Shared.Models;
#endregion

namespace Blazorise.Shared.Data;

[JsonSourceGenerationOptions( GenerationMode = JsonSourceGenerationMode.Metadata )]
[JsonSerializable( typeof( List<Employee> ) )]
[JsonSerializable( typeof( List<Country> ) )]
internal partial class SharedDataJsonContext : JsonSerializerContext
{
}