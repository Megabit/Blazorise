#region Using directives
using System.Text.Json;
using System.Text.Json.Serialization;
using Blazorise.DataGrid;
using Blazorise.Shared.Models;
#endregion

namespace Blazorise.Demo.Pages.Tests.DataGrid;

[JsonSourceGenerationOptions( JsonSerializerDefaults.Web, GenerationMode = JsonSourceGenerationMode.Metadata )]
[JsonSerializable( typeof( DataGridState<Employee> ), TypeInfoPropertyName = "GridState" )]
[JsonSerializable( typeof( object[] ) )]
[JsonSerializable( typeof( JsonElement ) )]
internal partial class EmployeeGridStateJsonContext : JsonSerializerContext
{
}