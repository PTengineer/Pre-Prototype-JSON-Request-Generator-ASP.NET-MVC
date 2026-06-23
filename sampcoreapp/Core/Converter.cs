using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AppTools.Core

// Converter to return empty for null string or a modified datetime format
{
    internal sealed class JsonConverterDateTime : JsonConverter<DateTime>
    {
        public override DateTime Read(ref 
            Utf8JsonReader reader, 
            Type typeToConvert, 
            JsonSerializerOptions options) =>
                DateTime.ParseExact(reader.GetString()!,
                    "yyyy-MM-dd", CultureInfo.InvariantCulture);

        public override void Write(
            Utf8JsonWriter writer,
            DateTime value,
            JsonSerializerOptions options) =>
                writer.WriteStringValue(value.ToString(
                    "yyyy-MM-dd", CultureInfo.InvariantCulture));
    }

    internal sealed class JsonConverterString : JsonConverter<string?>
    {
        public override bool HandleNull => true;
        public override string? Read(ref 
            Utf8JsonReader reader, 
            Type typeToConvert, 
            JsonSerializerOptions options)
                {
                    return reader.GetString();
                }

        public override void Write(
            Utf8JsonWriter writer, string? value, 
            JsonSerializerOptions options)
                {
                    if(value == null)
                        writer.WriteStringValue("");
                    else
                        writer.WriteStringValue(value);
                }
    }    

}