#region Using directives
using System;
using System.Text.Json;
using System.Text.Json.Serialization;
#endregion

namespace Blazorise.LottieAnimation;

/// <summary>
/// JSON converter for <see cref="LoopConfiguration"/>. Used for JS interop.
/// </summary>
public class LoopConfigurationConverter : JsonConverter<LoopConfiguration>
{
    /// <inheritdoc />
    public override LoopConfiguration Read( ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options )
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc />
    public override void Write( Utf8JsonWriter writer, LoopConfiguration value, JsonSerializerOptions options )
    {
        if ( value.Iterations is int iterations )
        {
            writer.WriteNumberValue( iterations );
        }
        else if ( value.ShouldLoop is bool shouldLoop )
        {
            writer.WriteBooleanValue( shouldLoop );
        }
        else
        {
            writer.WriteNullValue();
        }
    }
}