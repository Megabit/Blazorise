#region Using directives
using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
#endregion

namespace Blazorise.Charts.Annotation;

/// <summary>
/// Serializes polymorphic annotation options using their runtime shape.
/// </summary>
/// <remarks>
/// In trimmed apps using reflection, preserve the serializable members of custom annotation types and their values.
/// When reflection is disabled, register JSON metadata for those types with the calling serializer.
/// </remarks>
public class ChartAnnotationOptionsConverter : JsonConverter<ChartAnnotationOptions>
{
    /// <inheritdoc />
    public override ChartAnnotationOptions Read( ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options )
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc />
    [UnconditionalSuppressMessage( "Trimming", "IL2026", Justification = "Only the reflection-enabled branch uses the default options for compatibility. The chart module roots built-in annotation types, and custom types require the preservation documented on this converter." )]
    public override void Write( Utf8JsonWriter writer, ChartAnnotationOptions value, JsonSerializerOptions options )
    {
        // Historically annotations use the default JSON options. In a metadata-only app,
        // resolve the concrete annotation through the serializer that invoked this converter.
        var annotationOptions = JsonSerializer.IsReflectionEnabledByDefault ? JsonSerializerOptions.Default : options;
        JsonSerializer.Serialize( writer, value, annotationOptions.GetTypeInfo( value.GetType() ) );
    }
}