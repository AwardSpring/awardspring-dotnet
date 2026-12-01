using AwardSpring.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

[JsonConverter(
    typeof(ListProblemsStudentImportsRequestIncludeItem.ListProblemsStudentImportsRequestIncludeItemSerializer)
)]
[Serializable]
public readonly record struct ListProblemsStudentImportsRequestIncludeItem : IStringEnum
{
    public static readonly ListProblemsStudentImportsRequestIncludeItem TotalCount = new(
        Values.TotalCount
    );

    public ListProblemsStudentImportsRequestIncludeItem(string value)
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
    public static ListProblemsStudentImportsRequestIncludeItem FromCustom(string value)
    {
        return new ListProblemsStudentImportsRequestIncludeItem(value);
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
        ListProblemsStudentImportsRequestIncludeItem value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        ListProblemsStudentImportsRequestIncludeItem value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(ListProblemsStudentImportsRequestIncludeItem value) =>
        value.Value;

    public static explicit operator ListProblemsStudentImportsRequestIncludeItem(string value) =>
        new(value);

    internal class ListProblemsStudentImportsRequestIncludeItemSerializer
        : JsonConverter<ListProblemsStudentImportsRequestIncludeItem>
    {
        public override ListProblemsStudentImportsRequestIncludeItem Read(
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
            return new ListProblemsStudentImportsRequestIncludeItem(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ListProblemsStudentImportsRequestIncludeItem value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ListProblemsStudentImportsRequestIncludeItem ReadAsPropertyName(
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
            return new ListProblemsStudentImportsRequestIncludeItem(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ListProblemsStudentImportsRequestIncludeItem value,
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
