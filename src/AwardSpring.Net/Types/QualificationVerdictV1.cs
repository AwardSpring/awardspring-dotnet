using AwardSpring.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

[JsonConverter(typeof(QualificationVerdictV1.QualificationVerdictV1Serializer))]
[Serializable]
public readonly record struct QualificationVerdictV1 : IStringEnum
{
    public static readonly QualificationVerdictV1 Qualified = new(Values.Qualified);

    public static readonly QualificationVerdictV1 NotQualified = new(Values.NotQualified);

    public static readonly QualificationVerdictV1 NotCheckedYet = new(Values.NotCheckedYet);

    public QualificationVerdictV1(string value)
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
    public static QualificationVerdictV1 FromCustom(string value)
    {
        return new QualificationVerdictV1(value);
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

    public static bool operator ==(QualificationVerdictV1 value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(QualificationVerdictV1 value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(QualificationVerdictV1 value) => value.Value;

    public static explicit operator QualificationVerdictV1(string value) => new(value);

    internal class QualificationVerdictV1Serializer : JsonConverter<QualificationVerdictV1>
    {
        public override QualificationVerdictV1 Read(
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
            return new QualificationVerdictV1(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            QualificationVerdictV1 value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override QualificationVerdictV1 ReadAsPropertyName(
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
            return new QualificationVerdictV1(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            QualificationVerdictV1 value,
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
        public const string Qualified = "qualified";

        public const string NotQualified = "not_qualified";

        public const string NotCheckedYet = "not_checked_yet";
    }
}
