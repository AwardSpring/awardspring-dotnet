using AwardSpring.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

[JsonConverter(typeof(DonorV1GivingStatus.DonorV1GivingStatusSerializer))]
[Serializable]
public readonly record struct DonorV1GivingStatus : IStringEnum
{
    public static readonly DonorV1GivingStatus Recurring = new(Values.Recurring);

    public static readonly DonorV1GivingStatus New = new(Values.New);

    public static readonly DonorV1GivingStatus Lapsed = new(Values.Lapsed);

    public DonorV1GivingStatus(string value)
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
    public static DonorV1GivingStatus FromCustom(string value)
    {
        return new DonorV1GivingStatus(value);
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

    public static bool operator ==(DonorV1GivingStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(DonorV1GivingStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(DonorV1GivingStatus value) => value.Value;

    public static explicit operator DonorV1GivingStatus(string value) => new(value);

    internal class DonorV1GivingStatusSerializer : JsonConverter<DonorV1GivingStatus>
    {
        public override DonorV1GivingStatus Read(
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
            return new DonorV1GivingStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DonorV1GivingStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DonorV1GivingStatus ReadAsPropertyName(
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
            return new DonorV1GivingStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DonorV1GivingStatus value,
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
        public const string Recurring = "Recurring";

        public const string New = "New";

        public const string Lapsed = "Lapsed";
    }
}
