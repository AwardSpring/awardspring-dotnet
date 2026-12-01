using AwardSpring.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

[JsonConverter(
    typeof(ListProgressReviewerAssignmentsRequestIncludeItem.ListProgressReviewerAssignmentsRequestIncludeItemSerializer)
)]
[Serializable]
public readonly record struct ListProgressReviewerAssignmentsRequestIncludeItem : IStringEnum
{
    public static readonly ListProgressReviewerAssignmentsRequestIncludeItem TotalCount = new(
        Values.TotalCount
    );

    public ListProgressReviewerAssignmentsRequestIncludeItem(string value)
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
    public static ListProgressReviewerAssignmentsRequestIncludeItem FromCustom(string value)
    {
        return new ListProgressReviewerAssignmentsRequestIncludeItem(value);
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
        ListProgressReviewerAssignmentsRequestIncludeItem value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        ListProgressReviewerAssignmentsRequestIncludeItem value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        ListProgressReviewerAssignmentsRequestIncludeItem value
    ) => value.Value;

    public static explicit operator ListProgressReviewerAssignmentsRequestIncludeItem(
        string value
    ) => new(value);

    internal class ListProgressReviewerAssignmentsRequestIncludeItemSerializer
        : JsonConverter<ListProgressReviewerAssignmentsRequestIncludeItem>
    {
        public override ListProgressReviewerAssignmentsRequestIncludeItem Read(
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
            return new ListProgressReviewerAssignmentsRequestIncludeItem(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ListProgressReviewerAssignmentsRequestIncludeItem value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ListProgressReviewerAssignmentsRequestIncludeItem ReadAsPropertyName(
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
            return new ListProgressReviewerAssignmentsRequestIncludeItem(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ListProgressReviewerAssignmentsRequestIncludeItem value,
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
