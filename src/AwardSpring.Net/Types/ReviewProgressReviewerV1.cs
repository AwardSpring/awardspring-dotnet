using AwardSpring.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

/// <summary>
/// One reviewer's progress on one panel of a review group, as the Reviewer Assignment tab counts it.
/// </summary>
[Serializable]
public record ReviewProgressReviewerV1 : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The stored ID of the reviewer's user record.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("first_name")]
    public string? FirstName { get; set; }

    [JsonPropertyName("last_name")]
    public string? LastName { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    /// <summary>
    /// The panel the counts are for, `1` or `2`. Null on a review group with one panel.
    /// </summary>
    [JsonPropertyName("panel")]
    public int? Panel { get; set; }

    /// <summary>
    /// Reviews the reviewer has finished: the tab's Completed.
    /// </summary>
    [JsonPropertyName("reviews_completed")]
    public int? ReviewsCompleted { get; set; }

    /// <summary>
    /// Reviews given to the reviewer, finished or not: the tab's Assigned. 0 for a reviewer with nothing assigned.
    /// </summary>
    [JsonPropertyName("reviews_assigned")]
    public int? ReviewsAssigned { get; set; }

    /// <summary>
    /// True for a read-only reviewer, who is never given applicants to score.
    /// </summary>
    [JsonPropertyName("is_read_only")]
    public bool? IsReadOnly { get; set; }

    /// <summary>
    /// True when the reviewer account was archived after it joined the group.
    /// </summary>
    [JsonPropertyName("is_archived")]
    public bool? IsArchived { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
