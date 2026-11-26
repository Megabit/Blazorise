#region Using directives
using System.Text.Json.Serialization;
#endregion

namespace Blazorise.Demo.Pages.Apps.InvoiceBuilder;

[JsonSourceGenerationOptions( GenerationMode = JsonSourceGenerationMode.Serialization )]
[JsonSerializable( typeof( InvoiceBuilderPage.InvoiceDraft ) )]
internal partial class InvoiceJsonContext : JsonSerializerContext
{
}