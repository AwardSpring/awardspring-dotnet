using AwardSpring.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

[JsonConverter(
    typeof(GetQualifiedStudentsScholarshipsRequestIncludeItem.GetQualifiedStudentsScholarshipsRequestIncludeItemSerializer)
)]
[Serializable]
public readonly record struct GetQualifiedStudentsScholarshipsRequestIncludeItem : IStringEnum
{
    public static readonly GetQualifiedStudentsScholarshipsRequestIncludeItem TotalCount = new(
        Values.TotalCount
    );

    public GetQualifiedStudentsScholarshipsRequestIncludeItem(string value)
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
    public static GetQualifiedStudentsScholarshipsRequestIncludeItem FromCustom(string value)
    {
        return new GetQualifiedStudentsScholarshipsRequestIncludeItem(value);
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

    public static bool operator ==(
        GetQualifiedStudentsScholarshipsRequestIncludeItem value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        GetQualifiedStudentsScholarshipsRequestIncludeItem value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        GetQualifiedStudentsScholarshipsRequestIncludeItem value
    ) => value.Value;

    public static explicit operator GetQualifiedStudentsScholarshipsRequestIncludeItem(
        string value
    ) => new(value);

    internal class GetQualifiedStudentsScholarshipsRequestIncludeItemSerializer
        : JsonConverter<GetQualifiedStudentsScholarshipsRequestIncludeItem>
    {
        public override GetQualifiedStudentsScholarshipsRequestIncludeItem Read(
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
            return new GetQualifiedStudentsScholarshipsRequestIncludeItem(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            GetQualifiedStudentsScholarshipsRequestIncludeItem value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GetQualifiedStudentsScholarshipsRequestIncludeItem ReadAsPropertyName(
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
            return new GetQualifiedStudentsScholarshipsRequestIncludeItem(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GetQualifiedStudentsScholarshipsRequestIncludeItem value,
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
        public const string TotalCount = "total_count";
    }
}
