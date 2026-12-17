using AwardSpring.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

[JsonConverter(typeof(DonorV1Level.DonorV1LevelSerializer))]
[Serializable]
public readonly record struct DonorV1Level : IStringEnum
{
    public static readonly DonorV1Level Annual = new(Values.Annual);

    public static readonly DonorV1Level Mid = new(Values.Mid);

    public static readonly DonorV1Level Major = new(Values.Major);

    public static readonly DonorV1Level Principal = new(Values.Principal);

    public DonorV1Level(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static DonorV1Level FromCustom(string value)
    {
        return new DonorV1Level(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(DonorV1Level value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(DonorV1Level value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(DonorV1Level value) => value.Value;

    public static explicit operator DonorV1Level(string value) => new(value);

    internal class DonorV1LevelSerializer : JsonConverter<DonorV1Level>
    {
        public override DonorV1Level Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new DonorV1Level(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DonorV1Level value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DonorV1Level ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new DonorV1Level(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DonorV1Level value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Annual = "Annual";

        public const string Mid = "Mid";

        public const string Major = "Major";

        public const string Principal = "Principal";
    }
}
